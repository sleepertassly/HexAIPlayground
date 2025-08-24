using System;
using System.Collections.Generic;

namespace HexAIPlayground.Models;

/// <summary>
/// Provides methods to check if a player has won on a hex board.
/// Uses a downward BFS algorithm to verify connectivity from the top edge
/// to the bottom edge for a given player.
/// </summary>
public static class Winner
{
    // Hex neighbors for downward BFS
    private static readonly (int dx, int dy)[] deltas =
    [
        (0, 1),   // top-right
        (1, 0),   // bottom-right
        (1, -1),  // bottom
        (0, -1)   // bottom-left
    ];

    /// <summary>
    /// Checks if the player has connected their top edge to the bottom edge.
    /// Explores only player-owned cells (1) using BFS.
    /// </summary>
    /// <param name="board">The hex board represented as a 2D array.
    /// 1 = player cell, -1 = opponent cell, 0 = empty cell.</param>
    /// <param name="boardSize">The size of the board (number of cells in one dimension).</param>
    /// <returns>True if the player has won, otherwise false.</returns>
    public static bool CheckWinner(int[,] board, int boardSize)
    {
        if (board.GetLength(0) != boardSize || board.GetLength(1) != boardSize)
            throw new ArgumentException("Board dimensions must match boardSize.");

        var queue = new Queue<(int x, int y)>();
        var visited = new bool[boardSize, boardSize];

        // Find starting edge cells (first row)
        for (int y = 0; y < boardSize; y++)
        {
            if (board[0, y] == 1) // Player cell on starting edge
            {
                queue.Enqueue((0, y));
                visited[0, y] = true;
            }
        }

        while (queue.Count > 0)
        {
            var (x, y) = queue.Dequeue();

            // Reached the last row -> player wins
            if (x == boardSize - 1)
                return true;

            foreach (var (nx, ny) in GetDownwardNeighbors(x, y, boardSize))
            {
                if (board[nx, ny] == 1 && !visited[nx, ny])
                {
                    queue.Enqueue((nx, ny));
                    visited[nx, ny] = true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Returns the valid neighbors of a cell on a hex board for BFS (downward exploration only).
    /// Only considers the cells in the same row or below the current cell.
    /// </summary>
    private static IEnumerable<(int nx, int ny)> GetDownwardNeighbors(int x, int y, int boardSize)
    {
        foreach (var (dx, dy) in deltas)
        {
            int nx = x + dx;
            int ny = y + dy;
            if (nx >= 0 && nx < boardSize && ny >= 0 && ny < boardSize)
                yield return (nx, ny);
        }
    }
}
