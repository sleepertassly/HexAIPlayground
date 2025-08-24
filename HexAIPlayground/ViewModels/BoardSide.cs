namespace HexAIPlayground.ViewModels;

/// <summary>
/// Represents which player(s) a side of the Hex board belongs to
/// and the color gradient direction when it belongs to both.
/// </summary>
public enum BoardSide
{
    /// <summary>
    /// The side belongs only to the red player.
    /// </summary>
    Red,

    /// <summary>
    /// The side belongs only to the blue player.
    /// </summary>
    Blue,

    /// <summary>
    /// The side where red and blue meet along a flat edge of the board.
    /// The gradient flows from red to blue. This one-cell-long side belongs to both players.
    /// </summary>
    RedAndBlueFlat,

    /// <summary>
    /// The side where red and blue meet at a pointed edge of the board.
    /// The gradient flows from red to blue. This one-cell-long side belongs to both players.
    /// </summary>
    RedAndBluePoint,

    /// <summary>
    /// The side where red and blue meet along a flat edge of the board.
    /// The gradient flows from blue to red. This one-cell-long side belongs to both players.
    /// </summary>
    BlueAndRedFlat,

    /// <summary>
    /// The side where red and blue meet at a pointed edge of the board.
    /// The gradient flows from blue to red. This one-cell-long side belongs to both players.
    /// </summary>
    BlueAndRedPoint
}

