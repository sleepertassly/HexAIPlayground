using Avalonia;
using Avalonia.Collections;
using ReactiveUI;

namespace HexAIPlayground.ViewModels
{
    /// <summary>
    /// Represents one side of the Hex board, including its player ownership and the
    /// canvas coordinates used for rendering the side in the UI.
    /// Implements <see cref="ICanvasPosition"/> for positioning on the canvas.
    /// </summary>
    public class BoardSideViewModel : ReactiveObject, ICanvasPosition
    {
        /// <summary>
        /// Gets or sets the X coordinate of the cell on the canvas.
        /// Used for rendering the side visually.
        /// </summary>
        public required double CanvasX { get; set; }

        /// <summary>
        /// Gets or sets the Y coordinate of the cell on the canvas.
        /// Used for rendering the side visually.
        /// </summary>
        public required double CanvasY { get; set; }

        /// <summary>
        /// Gets or sets the collection of points that define the polygon or shape
        /// of the board side for rendering purposes.
        /// </summary>
        public required AvaloniaList<Point> Points { get; set; }

        /// <summary>
        /// Gets or sets the player side (owner) associated with this board side.
        /// </summary>
        public required BoardSide Side { get; set; }
    }
}

