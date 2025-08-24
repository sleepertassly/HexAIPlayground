using System;

namespace HexAIPlayground.Models;

/// <summary>
/// Represents a player in the hex game.
/// Provides cloning functionality and stores the player's name.
/// </summary>
public abstract class Player : ICloneable
{
    /// <summary>
    /// Gets or sets the name of the player.
    /// This property is required and must be set when creating a player.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Side of the board the player is on.
    /// </summary>
    public required PlayerSide Side { get; set; }

    /// <summary>
    /// Gets a value indicating whether this player makes the first move.
    /// In Hex, the Red player (left side) always starts the game.
    /// </summary>
    public bool StartsGame => Side == PlayerSide.Red;

    /// <summary>
    /// Creates a clone of the current player.
    /// Concrete subclasses must implement this to return a copy of themselves.
    /// </summary>
    /// <returns>A new Player instance that is a copy of the current instance.</returns>
    protected abstract Player CreateClone();

    /// <summary>
    /// Creates a clone of the current player.
    /// Implements <see cref="ICloneable.Clone"/>.
    /// </summary>
    /// <returns>A new Player instance that is a copy of the current instance.</returns>
    public object Clone()
    {
        return CreateClone();
    }
}
