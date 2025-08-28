using ReactiveUI;

namespace HexAIPlayground.ViewModels;

/// <summary>
/// View model representing a label for a board edge.
/// </summary>
public class BoardEdgeLabelViewModel : ReactiveObject, ICanvasPosition
{
    /// <summary>
    /// Gets the font size used for rendering board edge labels.
    /// </summary>
    public static double FontSize => 32;

    /// <summary>
    /// Gets the X coordinate of the label on the canvas.
    /// </summary>
    public required double CanvasX { get; init; }

    /// <summary>
    /// Gets the Y coordinate of the label on the canvas.
    /// </summary>
    public required double CanvasY { get; init; }

    /// <summary>
    /// Gets the text displayed in the label.
    /// </summary>
    public required string Text { get; init; }
}

