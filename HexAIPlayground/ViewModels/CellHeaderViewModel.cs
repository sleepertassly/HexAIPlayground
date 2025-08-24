using ReactiveUI;

namespace HexAIPlayground.ViewModels;

/// <summary>
/// View model representing a header label for a board cell.
/// Stores its position on the canvas and the text to display.
/// </summary>
public class CellHeaderViewModel : ReactiveObject, ICanvasPosition
{
    /// <summary>
    /// The font size used for rendering cell headers.
    /// </summary>
    public static double FontSize { get; } = BoardLayout.HexSideLength / 2;

    /// <summary>
    /// Gets or sets the X coordinate of the cell for rendering on the canvas.
    /// </summary>
    public required double CanvasX { get; set; }

    /// <summary>
    /// Gets or sets the Y coordinate of the cell for rendering on the canvas.
    /// </summary>
    public required double CanvasY { get; set; }

    /// <summary>
    /// Gets the header text to render at this canvas position.
    /// </summary>
    public required string Text { get; init; }
}
