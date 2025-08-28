namespace HexAIPlayground.ViewModels;

/// <summary>
/// Represents the ownership of a side on the Hex board
/// and the color gradient direction if it belongs to both players.
/// </summary>
public enum BoardSide
{
    /// <summary>
    /// The side belongs exclusively to the red player.
    /// </summary>
    Red,

    /// <summary>
    /// The side belongs exclusively to the blue player.
    /// </summary>
    Blue,

    /// <summary>
    /// The side belongs to both players along a flat edge.
    /// The color gradient flows from red to blue.
    /// </summary>
    RedAndBlueFlat,

    /// <summary>
    /// The side belongs to both players at a pointed edge.
    /// The color gradient flows from red to blue.
    /// </summary>
    RedAndBluePoint,

    /// <summary>
    /// The side belongs to both players along a flat edge.
    /// The color gradient flows from blue to red.
    /// </summary>
    BlueAndRedFlat,

    /// <summary>
    /// The side belongs to both players at a pointed edge.
    /// The color gradient flows from blue to red.
    /// </summary>
    BlueAndRedPoint
}
