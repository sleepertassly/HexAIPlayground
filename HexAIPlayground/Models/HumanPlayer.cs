namespace HexAIPlayground.Models;

/// <summary>
/// Represents a human player in the hex game.
/// </summary>
public class HumanPlayer : Player
{
    protected override Player CreateClone()
    {
        return new HumanPlayer()
        {
            Name = Name,
            Side = Side
        };
    }
}
