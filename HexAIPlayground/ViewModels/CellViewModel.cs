using Avalonia;
using Avalonia.Collections;
using Avalonia.Media;
using ReactiveUI;
using System;
using System.Linq;

namespace HexAIPlayground.ViewModels;

/// <summary>
/// Represents the state of a hex cell on the board.
/// </summary>
public enum CellStatus
{
    /// <summary>
    /// The cell is empty and has not been played.
    /// </summary>
    Empty,

    /// <summary>
    /// The cell is occupied by the first player (Red).
    /// </summary>
    RedPlayer,

    /// <summary>
    /// The cell is occupied by the second player (Blue).
    /// </summary>
    BluePlayer
}

/// <summary>
/// ViewModel representing a single hex cell on the board.
/// Provides reactive properties for binding with the view and tracks cell state.
/// </summary>
public class CellViewModel : ReactiveObject, ICanvasPosition
{
    private CellStatus status;
    private IBrush? playerBrush;
    private IBrush cellInteriorBrush = new SolidColorBrush(Colors.White);

    public const int FontSize = 36;

    public AvaloniaList<Point> CellPoints { get; } = [.. BoardGeometry.HexPoints.Select(static p => new Point(p.X, p.Y))];
    public AvaloniaList<Point> InnerCellPoints { get; } = [.. BoardGeometry.HexPoints.Select(static p => {
        double scale = 0.75;
        double centerX = BoardGeometry.HexSideLength;
        double centerY = BoardGeometry.HexHeight / 2;
        return new Point((p.X - centerX) * scale + centerX, (p.Y - centerY) * scale + centerY); 
    })];

    /// <summary>
    /// Gets or sets the current status of the cell: Empty, occupied by the Red player, or occupied by the Blue player.
    /// </summary>
    public CellStatus Status
    {
        get => status;
        set
        {
            this.RaiseAndSetIfChanged(ref status, value);
            this.RaisePropertyChanged(nameof(CanBePlayed));
        }
    }

    /// <summary>
    /// Gets or sets the X coordinate of the cell for rendering on the canvas.
    /// </summary>
    public required double CanvasX { get; set; }

    /// <summary>
    /// Gets or sets the Y coordinate of the cell for rendering on the canvas.
    /// </summary>
    public required double CanvasY { get; set; }

    /// <summary>
    /// Gets or sets the brush used to display the occupying player's color.
    /// </summary>
    public IBrush? PlayerBrush
    {
        get => playerBrush;
        set => this.RaiseAndSetIfChanged(ref playerBrush, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the cell can currently be played.
    /// </summary>
    public bool CanBePlayed => status == CellStatus.Empty;

    /// <summary>
    /// Gets or sets the brush used for the interior of the hex cell.
    /// </summary>
    public IBrush CellInteriorBrush
    {
        get => cellInteriorBrush;
        set => this.RaiseAndSetIfChanged(ref cellInteriorBrush, value);
    }

    /// <summary>
    /// Event triggered when the cell is played by a player.
    /// </summary>
    public event EventHandler<CellPlayedEventArgs>? CellPlayed;

    /// <summary>
    /// Invokes the <see cref="CellPlayed"/> event.
    /// </summary>
    /// <param name="e">Event arguments containing the played cell.</param>
    public void OnCellPlayed(CellPlayedEventArgs e)
    {
        CellPlayed?.Invoke(this, e);
    }
}

/// <summary>
/// Event arguments for when a <see cref="CellViewModel"/> is played.
/// Contains a reference to the played cell.
/// </summary>
public class CellPlayedEventArgs : EventArgs
{
    /// <summary>
    /// Gets or sets the cell that was played.
    /// </summary>
    public required CellViewModel Cell { get; set; }
}
