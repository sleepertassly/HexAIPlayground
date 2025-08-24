using System;
using System.Collections.Generic;

namespace HexAIPlayground.Models;

/// <summary>
/// Represents the state of a Hex game board.
/// The board is a square grid with a fixed size of <see cref="BoardSize"/>.
/// Cell values are represented as integers: 1 for red (left-side player), -1 for blue (right-side player), and 0 for empty.
/// </summary>
public class Board
{
    /// <summary>
    /// The size of the board (number of rows and columns).
    /// </summary>
    public int BoardSize 
    { 
        get => Cells.GetLength(0); 
        set
        {
            if (value < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Board size cannot be less than 1.");
            }

            Cells = new int[value, value];
        }
    }

    /// <summary>
    /// The player controlling the red pieces (left side).
    /// </summary>
    public Player? RedPlayer { get; set; }

    /// <summary>
    /// The player controlling the blue pieces (right side).
    /// </summary>
    public Player? BluePlayer { get; set; }

    /// <summary>
    /// The cells of the board. 
    /// Each value represents a piece: 1 for red, -1 for blue, 0 for empty.
    /// Indexed as [row, column].
    /// </summary>
    public int[,] Cells { get; private set; } = new int[9, 9];
}

