using System.Threading;
using Cysharp.Threading.Tasks;

public interface IUIView
{
    /// <summary>
    /// View 초기화 (최초 1회)
    /// </summary>
    UniTask<bool> Initialize();

    //void Show();
    UniTask ShowAsync(CancellationToken cancellationToken = default);
    //void Close();
    UniTask CloseAsync(CancellationToken cancellationToken = default);
}