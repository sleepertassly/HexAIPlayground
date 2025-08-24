using System;

namespace HexAIPlayground.ViewModels;

/// <summary>
/// Provides geometry calculations for positioning cells on a rhombus-shaped hexagonal board.
/// The board is defined by its size, which is the number of cells along one axis of the rhombus
/// (e.g., a board size of 9 represents a 9×9 matrix of hexagonal cells).
/// This helper calculates hex cell dimensions, spacing, and board extents
/// for rendering the board within a display area.
/// </summary>
public class BoardLayout
{
    /// <summary>
    /// Square root of 3, used for hexagonal geometry.
    /// </summary>
    private const double Sqrt3 = 1.732; //1.732050807568877

    /// <summary>
    /// Side length of a single hexagon (edge length).
    /// </summary>
    public const double HexSideLength = 100;

    /// <summary>
    /// Full width of a hexagon (point-to-point).
    /// </summary>
    public const double HexWidth = 2 * HexSideLength;

    /// <summary>
    /// Full height of a hexagon (flat-to-flat).
    /// </summary>
    public const double HexHeight = Sqrt3 * HexSideLength;

    /// <summary>
    /// Horizontal step between adjacent hex centers.
    /// </summary>
    public const double HexHorizontalStep = 1.5 * HexSideLength;

    /// <summary>
    /// Vertical step between adjacent hex centers.
    /// </summary>
    public const double HexVerticalStep = Sqrt3 / 2 * HexSideLength;

    private const double SideLabelOffset = 50;

    private int _boardSize;

    /// <summary>
    /// Gets or sets the size of the board (number of hex cells along one axis of the rhombus).
    /// Must be ≥ 1.
    /// </summary>
    public int BoardSize
    {
        get => _boardSize;
        set
        {
            if (value < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Board size cannot be less than 1.");
            }

            _boardSize = value;
        }
    }

    /// <summary>
    /// Gets the total width of the board (including label offset).
    /// </summary>
    public double BoardWidth => (3 * BoardSize - 1) * HexSideLength + SideLabelOffset;  //  2640;

    /// <summary>
    /// Gets the total height of the board (including label offset).
    /// </summary>
    public double BoardHeight => BoardSize * HexHeight + SideLabelOffset;

    /// <summary>
    /// Gets the six corner points of a hexagon, relative to its top-left bounding box.
    /// </summary>
    public static (double X, double Y)[] HexPoints => 
    [
        (HexSideLength / 2, 0),                // (50, 0)
        (1.5 * HexSideLength, 0),              // (150, 0)
        (2 * HexSideLength, HexHeight / 2),    // (200, 86.6025)
        (1.5 * HexSideLength, HexHeight),      // (150, 173.205)
        (HexSideLength / 2, HexHeight),        // (50, 173.205)
        (0, HexHeight / 2)                     // (0, 86.6025)
    ];
}
