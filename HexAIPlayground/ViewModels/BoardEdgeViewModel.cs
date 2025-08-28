using Avalonia;
using Avalonia.Collections;
using ReactiveUI;

namespace HexAIPlayground.ViewModels
{
    /// <summary>
    /// Represents one edge of the Hex board.
    /// </summary>
    public class BoardEdgeViewModel : ReactiveObject, ICanvasPosition
    {
        /// <summary>
        /// Gets the X coordinate of the edge on the canvas.
        /// </summary>
        public required double CanvasX { get; init; }

        /// <summary>
        /// Gets the Y coordinate of the edge on the canvas.
        /// </summary>
        public required double CanvasY { get; init; }

        /// <summary>
        /// Gets the collection of points that define the polygon or shape
        /// of the board edge for rendering.
        /// </summary>
        public required AvaloniaList<Point> Points { get; init; }

        /// <summary>
        /// Gets the ownership of this board edge, indicating which player(s) it belongs to.
        /// </summary>
        public required BoardSide Side { get; init; }
    }
}
