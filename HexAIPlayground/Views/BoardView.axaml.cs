using Avalonia.Controls;
using Avalonia.Input;
using HexAIPlayground.ViewModels;

namespace HexAIPlayground.Views;

public partial class BoardView : UserControl
{
    public BoardView()
    {
        InitializeComponent();
    }

    private void Polygon_PointerPressed(object sender, PointerPressedEventArgs e)
    {
        if (DataContext is CellViewModel cell && 
            cell.CanBePlayed && 
            cell.Status == CellStatus.Empty)
        {
            cell.OnCellPlayed(new CellPlayedEventArgs() { Cell = cell });
            //VisualStateManager.GoToState(this, "Played", true);
        }
    }

    private void Polygon_PointerEntered(object sender, PointerEventArgs e)
    {
        if (DataContext is CellViewModel cell && 
            cell.CanBePlayed && 
            cell.Status == CellStatus.Empty)
        {
            //VisualStateManager.GoToState(this, "Marked", true);
        }
    }

    private void Polygon_PointerExited(object sender, PointerEventArgs e)
    {
        if (DataContext is CellViewModel cell && 
            cell.CanBePlayed && 
            cell.Status == CellStatus.Empty)
        {
            //VisualStateManager.GoToState(this, "Empty", true);
        }
    }
}