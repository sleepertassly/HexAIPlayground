namespace HexAIPlayground.Models;

/// <summary>
/// Represents the side of the Hex board a player occupies.
/// In the standard board layout:
/// - Red is the left-to-right connecting side.
/// - Blue is the top-to-bottom connecting side.
/// </summary>
public enum PlayerSide
{
    /// <summary>
    /// The player occupying the red side of the board (left-to-right connection).
    /// </summary>
    Red,

    /// <summary>
    /// The player occupying the blue side of the board (top-to-bottom connection).
    /// </summary>
    Blue
}

