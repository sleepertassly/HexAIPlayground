using ReactiveUI;

namespace HexAIPlayground.ViewModels;

public class MainViewModel : ReactiveObject
{
    public BoardViewModel Board { get; } = new();
}
