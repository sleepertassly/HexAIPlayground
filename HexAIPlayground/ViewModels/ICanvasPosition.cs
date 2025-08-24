namespace HexAIPlayground.ViewModels;

/// <summary>
/// Defines a contract for view models that can be positioned
/// on a <see cref="Canvas"/> using absolute coordinates.
/// </summary>
/// <remarks>
/// Any element displayed on the board (cells, edges, labels, etc.)
/// implements this interface so that <c>Canvas.Left</c> and <c>Canvas.Top</c>
/// can be bound directly in XAML.
/// </remarks>
public interface ICanvasPosition
{
    /// <summary>
    /// Gets the horizontal offset from the left edge of the canvas.
    /// </summary>
    double CanvasX { get; }

    /// <summary>
    /// Gets the vertical offset from the top edge of the canvas.
    /// </summary>
    double CanvasY { get; }
}
