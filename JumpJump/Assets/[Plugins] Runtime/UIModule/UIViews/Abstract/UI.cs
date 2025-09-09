using Cysharp.Threading.Tasks;

public abstract class UI<TViewModel> : UIView where TViewModel : IViewModel, new()
{
    public TViewModel ViewModel { get; private set; } = new();
    public override async UniTask<bool> Initialize()
    {
        ViewModel.Initialize();
        BindViewModel();
        return await base.Initialize();
    }
    protected abstract void BindViewModel();

    protected override void OnDisable()
    {
        ViewModel?.CleanUp();
        base.OnDisable();
    }
}