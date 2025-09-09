using System;
using System.Threading;
using Cysharp.Threading.Tasks;

public interface IUINavigation
{
    /// <summary>
    /// UI를 가져오거나 생성하고 지정된 모드로 표시합니다.
    /// </summary>
    /// <param name="openMode">UI를 여는 방식 (Single, Stack, Preserve)</param>
    /// <typeparam name="T">UIView 타입</typeparam>
    /// <returns>생성된 또는 존재하는 UIView 인스턴스</returns>
    UniTask<T> GetView<T>() where T : UIView;

    /// <summary>
    /// UI를 제거합니다.
    /// </summary>
    void CloseView(Type viewType, UIDestroyPolicy policy = UIDestroyPolicy.Deactivate);

    /// <summary>
    /// 모든 UI를 제거합니다.
    /// </summary>
    UniTask<bool> CloseAll(CancellationToken token = default);

    /// <summary>
    /// UI가 등록되어 있는지 확인합니다.
    /// </summary>
    bool IsRegistered<T>() where T : UIView;

    /// <summary>
    /// 스택의 최상위 UI를 반환합니다.
    /// </summary>
    UIView GetTopView();
        
    /// <summary>
    /// 특정 UI까지 스택을 닫습니다.
    /// </summary>
    void CloseToViewRootStack<T>() where T : UIView;
        
    /// <summary>
    /// 이전 UI로 돌아갈 수 있는지 확인합니다.
    /// </summary>
    bool CanGoBack();
        
    /// <summary>
    /// 이전 UI로 돌아갑니다.
    /// </summary>
    void GoBack();
        
    /// <summary>
    /// UI 히스토리를 초기화합니다.
    /// </summary>
    void ClearHistory();

    /// <summary>
    /// 루트 UI까지 모든 스택을 닫습니다.
    /// </summary>
    void GoToRoot();
}