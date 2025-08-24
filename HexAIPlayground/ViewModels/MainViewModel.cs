namespace HexAIPlayground.ViewModels;

public class MainViewModel : ViewModelBase
{
    public BoardViewModel Board { get; } = new();
}
