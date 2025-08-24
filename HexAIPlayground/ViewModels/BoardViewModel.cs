using Avalonia;
using Avalonia.Collections;
using HexAIPlayground.Models;
using ReactiveUI;
using System.Collections.ObjectModel;

namespace HexAIPlayground.ViewModels;

public class BoardViewModel : ReactiveObject
{
    private readonly Board _board = new();
    private const double SideLabelOffset = 64;

    public int BoardSize
    {
        get => _board.BoardSize;
        set
        {
            _board.BoardSize = value; // keep model in sync
            this.RaisePropertyChanged(nameof(BoardSize));
            this.RaisePropertyChanged(nameof(BoardWidth));
            this.RaisePropertyChanged(nameof(BoardHeight));
        }
    }

    public double BoardWidth => (3 * _board.BoardSize - 1) * BoardLayout.HexSideLength + SideLabelOffset;
    public double BoardHeight => _board.BoardSize *  BoardLayout.HexHeight + SideLabelOffset;

    private ObservableCollection<ICanvasPosition> boardElements = [];
    public ObservableCollection<ICanvasPosition> BoardElements
    {
        get => boardElements;
        set => this.RaiseAndSetIfChanged(ref boardElements, value);
    }

    public BoardViewModel()
    {
        OrganizeElements(); 
    }

    public void OrganizeElements()
    {
        var newElements = new ObservableCollection<ICanvasPosition>();

        var canvasXOffset = SideLabelOffset / 2;
        var canvasYOffset = (BoardHeight - BoardLayout.HexHeight) / 2;
        var halfSideLength = BoardLayout.HexSideLength / 2;
        var halfHexHeight = BoardLayout.HexHeight / 2;
        var boardWidth = (3 * _board.BoardSize - 1) * BoardLayout.HexSideLength;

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

                    CanvasY = canvasYOffset + j * BoardLayout.HexVerticalStep - i * BoardLayout.HexVerticalStep,
                    CanvasX = canvasXOffset + i * BoardLayout.HexHorizontalStep + j * BoardLayout.HexHorizontalStep
                });
            }
        }

        var topLeftPoints = new AvaloniaList<Point>() { new(0, 0) };
        for (int i = 1; i <= _board.BoardSize; i++)
        {
            topLeftPoints.Add(new(i * BoardLayout.HexHorizontalStep - BoardLayout.HexSideLength, -i * halfHexHeight));
            if (i == _board.BoardSize)
            {
                topLeftPoints.Add(new(i * BoardLayout.HexHorizontalStep - 0.75 * BoardLayout.HexSideLength, -i * halfHexHeight));
            }
            else
            {
                topLeftPoints.Add(new(i * BoardLayout.HexHorizontalStep, -i * halfHexHeight));
            }
        }

        var topLeftSide = new BoardSideViewModel()
        {
            Side = BoardSide.Red,
            Points = topLeftPoints,
            CanvasX = canvasXOffset,
            CanvasY = canvasYOffset + halfHexHeight,
        };

        var bottomLeftPoints = new AvaloniaList<Point>() { new(0, 0) };
        for (int i = 1; i <= _board.BoardSize; i++)
        {
            bottomLeftPoints.Add(new(i * BoardLayout.HexHorizontalStep - BoardLayout.HexSideLength, i * halfHexHeight));
            if (i == _board.BoardSize)
            {
                bottomLeftPoints.Add(new(i * BoardLayout.HexHorizontalStep - 0.75 * BoardLayout.HexSideLength, i * halfHexHeight));
            }
            else
            {
                bottomLeftPoints.Add(new(i * BoardLayout.HexHorizontalStep, i * halfHexHeight));
            }
        }

        var bottomLeftSide = new BoardSideViewModel()
        {
            Side = BoardSide.Blue,
            Points = bottomLeftPoints,
            CanvasX = canvasXOffset,
            CanvasY = canvasYOffset + halfHexHeight,
        };

        var topRightPoints = new AvaloniaList<Point>() { new(0, 0) };
        for (int i = 1; i <= _board.BoardSize; i++)
        {
            topRightPoints.Add(new(BoardLayout.HexSideLength - i * BoardLayout.HexHorizontalStep, -i * halfHexHeight));
            if (i == _board.BoardSize)
            {
                topRightPoints.Add(new(0.75 * BoardLayout.HexSideLength - i * BoardLayout.HexHorizontalStep, -i * halfHexHeight));
            }
            else
            {
                topRightPoints.Add(new(-i * BoardLayout.HexHorizontalStep, -i * halfHexHeight));
            }
        }

        var topRightSide = new BoardSideViewModel()
        {
            Side = BoardSide.Blue,
            Points = topRightPoints,
            CanvasX = canvasXOffset + boardWidth,
            CanvasY = canvasYOffset + halfHexHeight,
        };

        var bottomRightPoints = new AvaloniaList<Point>() { new(0, 0) };
        for (int i = 1; i <= _board.BoardSize; i++)
        {
            bottomRightPoints.Add(new(BoardLayout.HexSideLength - i * BoardLayout.HexHorizontalStep, i * halfHexHeight));
            if (i == _board.BoardSize)
            {
                bottomRightPoints.Add(new(0.75 * BoardLayout.HexSideLength - i * BoardLayout.HexHorizontalStep, i * halfHexHeight));
            }
            else
            {
                bottomRightPoints.Add(new(-i * BoardLayout.HexHorizontalStep, i * halfHexHeight));
            }
        }

        var bottomRightSide = new BoardSideViewModel()
        {
            Side = BoardSide.Red,
            Points = bottomRightPoints,
            CanvasX = canvasXOffset + boardWidth,
            CanvasY = canvasYOffset + halfHexHeight,
        };

        var topFlatSide = new BoardSideViewModel()
        {
            Side = BoardSide.RedAndBlueFlat,
            CanvasX = canvasXOffset + _board.BoardSize * BoardLayout.HexHorizontalStep - halfSideLength,
            CanvasY = canvasYOffset - (_board.BoardSize - 1) * halfHexHeight,
            Points = [new (-halfSideLength, 0), new (halfSideLength, 0)]
        };

        var bottomFlatSide = new BoardSideViewModel()
        {
            Side = BoardSide.BlueAndRedFlat,
            CanvasX = canvasXOffset + _board.BoardSize * BoardLayout.HexHorizontalStep - halfSideLength,
            CanvasY = canvasYOffset + (_board.BoardSize + 1) * halfHexHeight,
            Points = [new(-halfSideLength, 0), new(halfSideLength, 0)]
        };

        var leftPointSide = new BoardSideViewModel()
        {
            Side = BoardSide.RedAndBluePoint,
            CanvasX = canvasXOffset,
            CanvasY = canvasYOffset + halfHexHeight,
            Points = [
                new (halfSideLength, -halfHexHeight),
                new (0, 0),
                new (halfSideLength, halfHexHeight)]
        };

        var rightPointSide = new BoardSideViewModel()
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

        for (int i = 0; i < _board.BoardSize; i++)
        {
            newElements.Add(new CellHeaderViewModel()
            {
                Text = Position.Abc[i],
                CanvasY = canvasYOffset - i * BoardLayout.HexVerticalStep + 3,
                CanvasX = canvasXOffset + i * BoardLayout.HexHorizontalStep - 0.35 * BoardLayout.HexSideLength
            });

            newElements.Add(new CellHeaderViewModel()
            {
                Text = i.ToString(),
                CanvasY = canvasYOffset + i * BoardLayout.HexVerticalStep + 0.75 * BoardLayout.HexHeight - 0.5 * CellHeaderViewModel.FontSize + 1,
                CanvasX = canvasXOffset + i * BoardLayout.HexHorizontalStep - 0.35 * BoardLayout.HexSideLength
            });
        }

        BoardElements = newElements;
    }
}
