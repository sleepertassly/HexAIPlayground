using System.Collections.Generic;

namespace HexAIPlayground.Models;

/// <summary>
/// Represents the coordinates of a single cell on a hexagonal game board.
/// The position is immutable and identified by its column letter (<see cref="X"/>)
/// and row number (<see cref="Y"/>).
/// </summary>
/// <param name="X">
/// The column coordinate of the cell as an uppercase letter (e.g., "A", "B", "C").
/// </param>
/// <param name="Y">
/// The row coordinate of the cell as a zero-based integer index.
/// </param>
public record Position(string X, int Y)
{
    /// <summary>
    /// Returns a string representation of this position in the format "ColumnRow",
    /// where the row number is converted to a one-based index for display purposes.
    /// Example: If X = "B" and Y = 0, the result will be "B1".
    /// </summary>
    /// <returns>
    /// A human-readable string containing the column letter followed by the one-based row number.
    /// </returns>
    public override string ToString() => $"{X}{Y + 1}";

    public static readonly string[] Abc = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P" };
    public static readonly Dictionary<string, int> ReverseAbc = new Dictionary<string, int>()
        {
            {"A", 0 },
            {"B", 1 }, {"C", 2 }, {"D", 3 }, {"E", 4 }, {"F", 5 },
            {"G", 6 }, {"H", 7 }, {"I", 8 }, {"J", 9 }, {"K", 10},
            {"L", 11}, {"M", 12}, {"N", 13}, {"O", 14}, {"P", 15}
        };
}

