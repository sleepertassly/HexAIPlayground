using Avalonia;
using Avalonia.Collections;
using HexAIPlayground.Models;
using ReactiveUI;
using System.Collections.ObjectModel;

namespace HexAIPlayground.ViewModels;

/// <summary>
/// View model for the Hex board UI.
/// Manages the canvas positions of cells, edges, and labels for rendering.
/// </summary>
public class BoardViewModel : ReactiveObject
{
    private readonly Board _board = new();
    private const double SideLabelOffset = 64;

    /// <summary>
    /// Gets or sets the board size (number of hex cells along one axis).
    /// Updates dependent properties when changed.
    /// </summary>
    public int BoardSize
    {
        get => _board.BoardSize;
        set
        {
            if (_board.BoardSize != value)
            {
                _board.BoardSize = value; // keep model in sync
                this.RaisePropertyChanged(nameof(BoardSize));
                this.RaisePropertyChanged(nameof(BoardWidth));
                this.RaisePropertyChanged(nameof(BoardHeight));
                OrganizeElements();
            }
        }
    }

    /// <summary>
    /// Gets the total width of the board including label offsets.
    /// </summary>
    public double BoardWidth => (3 * _board.BoardSize - 1) * BoardGeometry.HexSideLength + SideLabelOffset;

    /// <summary>
    /// Gets the total height of the board including label offsets.
    /// </summary>
    public double BoardHeight => _board.BoardSize *  BoardGeometry.HexHeight + SideLabelOffset;

    private ObservableCollection<ICanvasPosition> boardElements = [];
    /// <summary>
    /// Collection of all elements to render on the board canvas, including cells, edges, and labels.
    /// </summary>
    public ObservableCollection<ICanvasPosition> BoardElements
    {
        get => boardElements;
        set => this.RaiseAndSetIfChanged(ref boardElements, value);
    }

    public BoardViewModel()
    {
        OrganizeElements(); 
    }

    /// <summary>
    /// Calculates and organizes all board elements, positioning them for rendering.
    /// </summary>
    public void OrganizeElements()
    {
        var newElements = new ObservableCollection<ICanvasPosition>();

        var canvasXOffset = SideLabelOffset / 2;
        var canvasYOffset = (BoardHeight - BoardGeometry.HexHeight) / 2;
        var halfSideLength = BoardGeometry.HexSideLength / 2;
        var halfHexHeight = BoardGeometry.HexHeight / 2;
        var boardWidth = (3 * _board.BoardSize - 1) * BoardGeometry.HexSideLength;

        for (int i = 0; i < _board.BoardSize; i++)
        {
            for (int j = 0; j < _board.BoardSize; j++)
            {
                newElements.Add(new CellViewModel
                {
                    Status = _board.Cells[i, j] switch
                    {
                        1 => CellStatus.RedPlayer,
                        -1 => CellStatus.BluePlayer,
                        _ => CellStatus.Empty
                    },

                    CanvasY = canvasYOffset + j * BoardGeometry.HexVerticalStep - i * BoardGeometry.HexVerticalStep,
                    CanvasX = canvasXOffset + i * BoardGeometry.HexHorizontalStep + j * BoardGeometry.HexHorizontalStep
                });
            }
        }

        var topLeftPoints = new AvaloniaList<Point>() { new(0, 0) };
        for (int i = 1; i <= _board.BoardSize; i++)
        {
            topLeftPoints.Add(new(i * BoardGeometry.HexHorizontalStep - BoardGeometry.HexSideLength, -i * halfHexHeight));
            if (i == _board.BoardSize)
            {
                topLeftPoints.Add(new(i * BoardGeometry.HexHorizontalStep - 0.5 * BoardGeometry.HexSideLength, -i * halfHexHeight));
            }
            else
            {
                topLeftPoints.Add(new(i * BoardGeometry.HexHorizontalStep, -i * halfHexHeight));
            }
        }

        var topLeftSide = new BoardEdgeViewModel()
        {
            Side = BoardSide.Red,
            Points = topLeftPoints,
            CanvasX = canvasXOffset,
            CanvasY = canvasYOffset + halfHexHeight,
        };

        var bottomLeftPoints = new AvaloniaList<Point>() { new(0, 0) };
        for (int i = 1; i <= _board.BoardSize; i++)
        {
            bottomLeftPoints.Add(new(i * BoardGeometry.HexHorizontalStep - BoardGeometry.HexSideLength, i * halfHexHeight));
            if (i == _board.BoardSize)
            {
                bottomLeftPoints.Add(new(i * BoardGeometry.HexHorizontalStep - 0.5 * BoardGeometry.HexSideLength, i * halfHexHeight));
            }
            else
            {
                bottomLeftPoints.Add(new(i * BoardGeometry.HexHorizontalStep, i * halfHexHeight));
            }
        }

        var bottomLeftSide = new BoardEdgeViewModel()
        {
            Side = BoardSide.Blue,
            Points = bottomLeftPoints,
            CanvasX = canvasXOffset,
            CanvasY = canvasYOffset + halfHexHeight,
        };

        var topRightPoints = new AvaloniaList<Point>() { new(0, 0) };
        for (int i = 1; i <= _board.BoardSize; i++)
        {
            topRightPoints.Add(new(BoardGeometry.HexSideLength - i * BoardGeometry.HexHorizontalStep, -i * halfHexHeight));
            if (i == _board.BoardSize)
            {
                topRightPoints.Add(new(0.5 * BoardGeometry.HexSideLength - i * BoardGeometry.HexHorizontalStep, -i * halfHexHeight));
            }
            else
            {
                topRightPoints.Add(new(-i * BoardGeometry.HexHorizontalStep, -i * halfHexHeight));
            }
        }

        var topRightSide = new BoardEdgeViewModel()
        {
            Side = BoardSide.Blue,
            Points = topRightPoints,
            CanvasX = canvasXOffset + boardWidth,
            CanvasY = canvasYOffset + halfHexHeight,
        };

        var bottomRightPoints = new AvaloniaList<Point>() { new(0, 0) };
        for (int i = 1; i <= _board.BoardSize; i++)
        {
            bottomRightPoints.Add(new(BoardGeometry.HexSideLength - i * BoardGeometry.HexHorizontalStep, i * halfHexHeight));
            if (i == _board.BoardSize)
            {
                bottomRightPoints.Add(new(0.5 * BoardGeometry.HexSideLength - i * BoardGeometry.HexHorizontalStep, i * halfHexHeight));
            }
            else
            {
                bottomRightPoints.Add(new(-i * BoardGeometry.HexHorizontalStep, i * halfHexHeight));
            }
        }

        var bottomRightSide = new BoardEdgeViewModel()
        {
            Side = BoardSide.Red,
            Points = bottomRightPoints,
            CanvasX = canvasXOffset + boardWidth,
            CanvasY = canvasYOffset + halfHexHeight,
        };

        var topFlatSide = new BoardEdgeViewModel()
        {
            Side = BoardSide.RedAndBlueFlat,
            CanvasX = canvasXOffset + _board.BoardSize * BoardGeometry.HexHorizontalStep - halfSideLength,
            CanvasY = canvasYOffset - (_board.BoardSize - 1) * halfHexHeight,
            Points = [new (-halfSideLength, 0), new (halfSideLength, 0)]
        };

        var bottomFlatSide = new BoardEdgeViewModel()
        {
            Side = BoardSide.BlueAndRedFlat,
            CanvasX = canvasXOffset + _board.BoardSize * BoardGeometry.HexHorizontalStep - halfSideLength,
            CanvasY = canvasYOffset + (_board.BoardSize + 1) * halfHexHeight,
            Points = [new(-halfSideLength, 0), new(halfSideLength, 0)]
        };

        var leftPointSide = new BoardEdgeViewModel()
        {
            Side = BoardSide.RedAndBluePoint,
            CanvasX = canvasXOffset,
            CanvasY = canvasYOffset + halfHexHeight,
            Points = [
                new (halfSideLength, -halfHexHeight),
                new (0, 0),
                new (halfSideLength, halfHexHeight)]
        };

        var rightPointSide = new BoardEdgeViewModel()
        {
            Side = BoardSide.BlueAndRedPoint,
            CanvasX = canvasXOffset + boardWidth,
            CanvasY = canvasYOffset + halfHexHeight,
            Points = [
                new (-halfSideLength, halfHexHeight),
                new (0, 0),
                new (-halfSideLength, - halfHexHeight)]
        };

        newElements.Add(topLeftSide);
        newElements.Add(bottomLeftSide);
        newElements.Add(topRightSide);
        newElements.Add(bottomRightSide);
        newElements.Add(topFlatSide);
        newElements.Add(bottomFlatSide);
        newElements.Add(leftPointSide);
        newElements.Add(rightPointSide);


        // Cell header label positioning margins
        double HeaderHorizontalMargin = 0.47 * BoardEdgeLabelViewModel.FontSize;                 // left/right spacing
        double HeaderVerticalTopMargin = 0.23 * BoardEdgeLabelViewModel.FontSize;                // top-side letters
        double HeaderVerticalBottomMargin = 3.81 * BoardEdgeLabelViewModel.FontSize;             // bottom-side numbers
        for (int i = 0; i < _board.BoardSize; i++)
        {
            newElements.Add(new BoardEdgeLabelViewModel()
            {
                Text = Position.Abc[i],
                CanvasY = canvasYOffset - i * BoardGeometry.HexVerticalStep + HeaderVerticalTopMargin,
                CanvasX = canvasXOffset + i * BoardGeometry.HexHorizontalStep - HeaderHorizontalMargin
            });

            newElements.Add(new BoardEdgeLabelViewModel()
            {
                Text = i.ToString(),
                CanvasY = canvasYOffset + i * BoardGeometry.HexVerticalStep + HeaderVerticalBottomMargin,
                CanvasX = canvasXOffset + i * BoardGeometry.HexHorizontalStep - HeaderHorizontalMargin
            });
        }

        BoardElements = newElements;
    }
}
