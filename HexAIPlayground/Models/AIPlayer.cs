using System;
using System.Diagnostics;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HexAIPlayground.Models;

/// <summary>
/// Represents an AI player in the hex game.
/// </summary>
public class AIPlayer : Player
{
    /// <summary>
    /// Path to the AI executable.
    /// </summary>
    public required string Path { get; set; }

    /// <summary>
    /// Executes the AI logic asynchronously and returns the AI's chosen move as a string.
    /// </summary>
    public async Task<string?> ComputeMoveAsync(
    Board hexBoard,
    int timeout = 30000,
    CancellationToken cancellationToken = default)
    {
        var processStartInfo = new ProcessStartInfo(Path, "HexAI")
        {
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden,
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        using var process = new Process { StartInfo = processStartInfo };

        try
        {
            process.Start();

            // Serialize and send the board
            var serializedHexBoard = JsonSerializer.Serialize(hexBoard);
            await process.StandardInput.WriteLineAsync(serializedHexBoard);
            process.StandardInput.Close();

            // Start timeout counting only after sending the board
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(timeout);

            // Read stdout and stderr asynchronously with timeout
            var outputTask = process.StandardOutput.ReadLineAsync(timeoutCts.Token);
            var errorTask = process.StandardError.ReadToEndAsync(timeoutCts.Token);

            var move = await outputTask;

            var error = await errorTask;
            if (!string.IsNullOrWhiteSpace(error))
                throw new InvalidOperationException("AI process error: " + error);

            return move;
        }
        catch (OperationCanceledException)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                throw; // external cancellation
            }
            else
            {
                throw new TimeoutException("AI computation timed out."); // timeout 
            }
        }
        finally
        {
            if (!process.HasExited)
            {
                try { process.Kill(); } catch { /* ignore */ }
            }
        }
    }

    protected override Player CreateClone()
    {
        return new AIPlayer()
        {
            Name = Name,
            Side = Side,
            Path = Path
        };
    }
}
