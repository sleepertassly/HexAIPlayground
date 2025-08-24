using Avalonia.Data.Converters;
using HexAIPlayground.ViewModels;
using System;
using System.Globalization;

namespace HexAIPlayground.Views
{
    /// <summary>
    /// Converts a <see cref="BoardSide"/> to a boolean based on a parameter.
    /// Returns true if the BoardSide matches the parameter.
    /// </summary>
    public class BoardSideToBoolConverter : IValueConverter
    {
        /// <summary>
        /// Converts a BoardSide to a boolean based on a parameter.
        /// </summary>
        /// <param name="value">The BoardSide value to convert.</param>
        /// <param name="targetType">The target type (expected to be bool).</param>
        /// <param name="parameter">The side to check against (BoardSide enum as string).</param>
        /// <param name="culture">The culture info.</param>
        /// <returns>True if the BoardSide matches the parameter, false otherwise.</returns>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not BoardSide side)
                throw new InvalidCastException($"Value must be of type BoardSide, but was {value?.GetType().Name ?? "null"}.");

            if (parameter is not string paramString || !Enum.TryParse<BoardSide>(paramString, out var paramSide))
                throw new ArgumentException($"Parameter must be a valid BoardSide string, got '{parameter}'");

            return side == paramSide;
        }

        /// <summary>
        /// ConvertBack is not implemented.
        /// </summary>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException("ConvertBack is not supported.");
        }
    }
}
