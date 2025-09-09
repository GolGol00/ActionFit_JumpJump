using System.Threading;
using Core;
using Cysharp.Threading.Tasks;
using Scripts.UIModule.Provider;
using UnityEngine;
using UserInterface.UIModule.Components;

/// <summary>
/// UI View의 기본 클래스입니다.
/// MVVM 패턴에서 View 역할을 담당하며, UI 요소의 표시와 숨김, 애니메이션을 관리합니다.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(CanvasGroup))]
public abstract partial class UIView : MonoBehaviour, IUIView
{
    [Header("Open Settings")]
    [Tooltip("UI 열기 모드 - Single: 기존 UI를 모두 닫고 새로운 UI만 표시, Stack: 기존 UI 위에 새로운 UI 추가")]
    [SerializeField] private UIOpenPolicy openMode = UIOpenPolicy.Single;
    public UIOpenPolicy OpenMode => openMode;

    [Tooltip("UI 닫기 모드 - Deactivate: UI를 비활성화, Destroy: UI를 파괴")]
    [SerializeField] protected UIDestroyPolicy closeMode = UIDestroyPolicy.Deactivate;
    public UIDestroyPolicy CloseMode => closeMode;
    
    [Header("Time Control Settings")]
    [SerializeField] private bool useOpenPause = true;

    [Header("USE Provider View")] 
    [SerializeField] private bool useProvideOverSorting;
    
    /// <summary>
    /// View에 바인딩된 ViewModel 인스턴스입니다.
    /// </summary>
    private bool _hasTimeControlled;
    private RectTransform _rect;
    private bool _isOpening;
    private bool _isClosing;
    private bool _isBeingReplaced;
    
    /// <summary>
    /// View를 초기화합니다. 최초 1회 호출됩니다.
    /// </summary>
    public virtual async UniTask<bool> Initialize()
    {
        _rect = GetComponent<RectTransform>();
        _rect.SetAsLastSibling();
        OnInitialize?.Invoke();
        await UniTask.NextFrame();
        return true;
    }
        
    /// <summary>
    /// UI 표시 (외부 호출용 - 비동기)
    /// </summary>
    public virtual async UniTask ShowAsync(CancellationToken cancellationToken = default)
    {
        if (_isOpening) return;
        _isOpening = true;
        SetUpBlockDim();
        await ShowAnimationAsync(cancellationToken);
    }
    
    /// <summary>
    /// 다른 UI로 대체될 때 호출 (Single 모드에서)
    /// </summary>
    public void MarkAsBeingReplaced(bool isReplaced)
    {
        _isBeingReplaced = isReplaced;
    }
    
    /// <summary>
    /// View가 활성화될 때 호출 (Scale 애니메이션 시작 전)
    /// </summary>
    private void BeforeShow()
    {
        if (useOpenPause)
        {
            TimeController.PauseAllUpdates();
            _hasTimeControlled = true;
        }
        else _hasTimeControlled = false;
        gameObject.SetActive(true);
        OnBeforeShow?.Invoke();
    }
    
    /// <summary>
    /// View가 완전히 열렸을 때 호출 (Scale 1 도달 시)
    /// </summary>
    private void AfterShow()
    {
        UINavigation.OnViewOpened?.Invoke(this);
        OnViewShown?.Invoke();
        EventBtn.UnlockAllBtn();
        if (useProvideOverSorting) ItemProvider.OverridingSortAction?.Invoke(true);
        _isOpening = false;
    }
    
        
    /// <summary>
    /// UI 숨김 (외부 호출용 - 비동기)
    /// </summary>
    public async UniTask CloseAsync(CancellationToken cancellationToken = default)
    {
        if (_isClosing) return;
        _isClosing = true;
        await CloseAnimationAsync(cancellationToken);
    }

    
    /// <summary>
    /// View 닫기 시작할 때 호출 (Scale 감소 시작 전)
    /// </summary>
    private void BeforeClose()
    {
        OnBeforeHidden?.Invoke();
    }
    
    /// <summary>
    /// View가 완전히 닫혔을 때 호출 (Scale 0 도달 시)
    /// </summary>
    private void AfterClose()
    {
        OnViewHidden?.Invoke();
        _isClosing = false;
        if (useProvideOverSorting) ItemProvider.OverridingSortAction?.Invoke(false);
        gameObject.SetActive(false);
        if (useDim) UINavigation.Instance.Dim.HandleUIClose(this);
        UINavigation.Instance.CloseView(GetType(), closeMode);
        if (!_hasTimeControlled || _isBeingReplaced) return;
        TimeController.ResumeAllUpdates();
        _hasTimeControlled = false;
        _isBeingReplaced = false;
    }
    
    /// <summary>
    /// View가 파괴될 때 호출됩니다.
    /// ViewModel의 리소스를 정리합니다.
    /// </summary>
    protected virtual void OnDisable()
    {
        CleanupAnimations();
    }
}