using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectCore.Monetize;
using UnityEngine;
using UserInterface.UIModule.Components;

/// <summary>
/// UI 내비게이션 시스템을 관리하는 클래스입니다.
/// UI의 표시, 숨김, 스택 관리 등 UI 화면 간의 전환을 담당합니다.
/// </summary>
public partial class UINavigation : MonoBehaviour, IUINavigation
{
    [Tooltip("UI 배경 딤(어두운 배경) 컴포넌트")]
    [SerializeField] private BlockDim blockDim;
    
    /// <summary>
    /// 배경 딤 컴포넌트에 대한 참조를 제공합니다.
    /// </summary>
    public BlockDim Dim => blockDim;
    
    /// <summary>
    /// 싱글톤 인스턴스에 대한 접근자입니다.
    /// </summary>
    public static UINavigation Instance { get; private set; }
    
    /// <summary>
    /// 모든 등록된 UI View를 저장하는 딕셔너리입니다.
    /// </summary>
    private readonly Dictionary<Type, UIView> _views = new();
    
    /// <summary>
    /// 현재 활성화된 UI View를 저장하는 딕셔너리입니다.
    /// </summary>
    private readonly Dictionary<Type, UIView> _activeViews = new();
    
    /// <summary>
    /// UI 스택을 관리하는 컬렉션입니다.
    /// </summary>
    private readonly Stack<UIView> _viewStack = new();

    /// <summary>
    /// 이전에 표시된 Single 모드 UI 히스토리를 저장하는 스택입니다.
    /// </summary>
    private readonly Stack<UIView> _singleViewHistory = new();
    
    /// <summary>
    /// 현재 표시 중인 Single 모드 UI에 대한 참조입니다.
    /// </summary>
    private UIView _currentSingleView;
    
    /// <summary>
    /// UI 프리팹 캐시를 저장하는 딕셔너리입니다.
    /// </summary>
    private readonly Dictionary<Type, GameObject> _uiPrefabCache = new();

    /// <summary>
    /// 컴포넌트 초기화 시 호출됩니다.
    /// </summary>
    private void Awake()
    {
        Instance = this;
        UIView[] views = GetComponentsInChildren<UIView>(true);
        foreach (UIView view in views)
        {
            Type viewType = view.GetType();
            _views[viewType] = view;
        }
        blockDim.gameObject.SetActive(false);
        blockDim.GetComponent<RectTransform>().SetSiblingIndex(0);
    }
    /// <summary>
    /// Single 모드에서 View가 닫힐 때 이전 View 복원
    /// CloseBtn에서 Single 모드 View를 닫을 때 호출
    /// </summary>
    public async UniTask HandleSingleViewClosed(UIView closedView)
    {
        CloseViewInternal(closedView.GetType(), closedView.CloseMode);
        await closedView.CloseAsync();
        if (_currentSingleView == closedView) _currentSingleView = null;
        if (_singleViewHistory.Count > 0)
        {
            UIView previousView = _singleViewHistory.Pop();
            if (previousView != null)
            {
                Type previousType = previousView.GetType();
                _activeViews.TryAdd(previousType, previousView);
                _currentSingleView = previousView;
                if (!_viewStack.Contains(previousView)) _viewStack.Push(previousView);
                await previousView.ShowAsync();
            }
        }
    }
    
    /// <summary>
    /// Stack 모드에서 View가 닫힐 때 이전 View 표시
    /// CloseBtn에서 Stack 모드 View를 닫을 때 호출
    /// </summary>
    public async UniTask HandleStackViewClosed(UIView closedView)
    {
        Stack<UIView> tempStack = new Stack<UIView>();
        bool found = false;
        
        while (_viewStack.Count > 0)
        {
            UIView current = _viewStack.Pop();
            if (current == closedView)
            {
                found = true;
                break;
            }
            tempStack.Push(current);
        }
        
        while (tempStack.Count > 0) _viewStack.Push(tempStack.Pop());
        
        if (found && _viewStack.Count > 0)
        {
            UIView previousView = _viewStack.Peek();
            if (previousView != null && !previousView.gameObject.activeInHierarchy)  await previousView.ShowAsync();
        }
    }
    /// <summary>
    /// UINavigation 내부 상태만 정리하는 메서드 (_currentSingleView를 null로 만들지 않음)
    /// </summary>
    public void CloseViewInternal(Type viewType, UIDestroyPolicy policy)
    {
        if (!_activeViews.TryGetValue(viewType, out UIView view)) return;
        Stack<UIView> tempStack = new Stack<UIView>();
        while (_viewStack.Count > 0)
        {
            UIView current = _viewStack.Pop();
            if (current != view) tempStack.Push(current);
        }
        while (tempStack.Count > 0) _viewStack.Push(tempStack.Pop());
        _activeViews.Remove(viewType);
        OnViewClosed?.Invoke(view);
        AsyncUtility.CancelAndCleanup(view);
        if (policy == UIDestroyPolicy.Destroy) Destroy(view.gameObject);
    }

    /// <summary>
    /// UI 프리팹을 미리 로드하여 캐시에 저장합니다.
    /// 자주 사용되는 UI의 로딩 시간을 단축시키기 위해 사용됩니다.
    /// </summary>
    /// <typeparam name="T">UI View 타입</typeparam>
    /// <param name="prefabPath">프리팹 리소스 경로</param>
    public void PreloadUI<T>(string prefabPath) where T : UIView
    {
        Type viewType = typeof(T);
        if (_uiPrefabCache.ContainsKey(viewType)) return;
        GameObject prefab = Resources.Load<GameObject>(prefabPath);
        if (prefab != null) _uiPrefabCache[viewType] = prefab;
    }

    /// <summary>
    /// UI를 가져오거나 생성하고 지정된 모드로 표시합니다.
    /// </summary>
    /// <param name="openMode">UI를 여는 방식 (Single 또는 Stack)</param>
    /// <typeparam name="T">UI View 타입</typeparam>
    /// <returns>생성된 또는 존재하는 UI View 인스턴스</returns>
    public async UniTask<T> GetView<T>() where T : UIView
    {
        Type viewType = typeof(T);
        if (!_activeViews.TryGetValue(viewType, out var existingView))
        {
            T newView = _views[viewType] as T;
            if (newView == null) return null;
            _activeViews[viewType] = newView;
            if (await newView.Initialize()) existingView = newView;
        }
       
        T view = (T)existingView;
        try
        {
            HandlingUIView(existingView);
        }
        catch
        {
            return null;
        }

        return view;
    }

    public T GetExistView<T>() where T : UIView
    {
        Type viewType = typeof(T);
        if (_activeViews.TryGetValue(viewType, out var existingView)) return (T)existingView;
        return null;
    }

    /// <summary>
    /// Type을 기반으로 UI를 가져오거나 생성하고 지정된 모드로 표시합니다.
    /// </summary>
    /// <param name="viewType">UI View 타입</param>
    /// <param name="openMode">UI를 여는 방식 (Single 또는 Stack)</param>
    /// <returns>생성된 또는 존재하는 UI View 인스턴스</returns>
    public async UniTask<UIView> GetView(Type viewType)
    {
        if (!viewType.IsSubclassOf(typeof(UIView))) return null;
        if (!_activeViews.TryGetValue(viewType, out UIView existingView))
        {
            UIView newView = _views[viewType];
            if (newView == null) return null;
            _activeViews[viewType] = newView;
            if (await newView.Initialize())
            {
                existingView = newView;
            }
        }
        try
        {
            HandlingUIView(existingView);
        }
        catch
        {
            return null;
        }

        return existingView;
    }

    public bool IsActive(Type viewType) => viewType.IsSubclassOf(typeof(UIView)) && _activeViews.ContainsKey(viewType);
    
    /// <summary>
    /// 뒤로가기 버튼 사용 시 이전 UI로 돌아갑니다.
    /// </summary>
    public async void GoBack()
    {
        if (!CanGoBack())
        {
            if (_currentSingleView == null) return;
            _currentSingleView.MarkAsBeingReplaced(false);
            await _currentSingleView.CloseAsync();
            return;
        }
        
        if (_isProcessingViewTransition) return;
        _isProcessingViewTransition = true;
        
        try
        {
            if (_currentSingleView != null) await _currentSingleView.CloseAsync();
            UIView previousView = _singleViewHistory.Pop();
            if (previousView == null) return;
            Type previousType = previousView.GetType();
            _activeViews.TryAdd(previousType, previousView);
            _currentSingleView = previousView;
            if (!_viewStack.Contains(previousView)) _viewStack.Push(previousView);
            await previousView.ShowAsync();
        }
        finally
        {
            _isProcessingViewTransition = false;
        }
    }

    /// <summary>
    /// UI를 제거하고 선택적으로 파괴합니다.
    /// </summary>
    /// <param name="viewType">제거할 UI View 타입</param>
    /// <param name="policy">UI 닫기 정책 (Deactivate 또는 Destroy)</param>
    public void CloseView(Type viewType, UIDestroyPolicy policy = UIDestroyPolicy.Deactivate)
    {
        if (!_activeViews.TryGetValue(viewType, out UIView view)) return;
        Stack<UIView> tempStack = new Stack<UIView>();
        
        while (_viewStack.Count > 0)
        {
            UIView current = _viewStack.Pop();
            if (current != view) tempStack.Push(current);
        }
        
        while (tempStack.Count > 0) _viewStack.Push(tempStack.Pop());
        if (_currentSingleView == view) _currentSingleView = null;
        _activeViews.Remove(viewType);
        OnViewClosed?.Invoke(view);
        AsyncUtility.CancelAndCleanup(view);
        if (policy == UIDestroyPolicy.Destroy) Destroy(view.gameObject);
    }
    
    /// <summary>
    /// 스택 내의 특정 UI까지 모든 UI를 닫습니다.
    /// </summary>
    /// <typeparam name="T">대상 UI View 타입</typeparam>
    public async void CloseToViewRootStack<T>() where T : UIView
    {
        Type targetType = typeof(T);
        while (_viewStack.Count > 0)
        {
            UIView current = _viewStack.Peek();
            if (current.GetType() == targetType) break;
            UIView removed = _viewStack.Pop();
            await removed.CloseAsync();
            if (_currentSingleView == removed) _currentSingleView = null;
        }
    }
    
    /// <summary>
    /// 모든 UI를 닫습니다.
    /// </summary>
    public async UniTask<bool> CloseAll(CancellationToken token = default)
    {
        UIView[] viewsCopy = _activeViews.Values.ToArray();
        foreach (UIView view in viewsCopy) await view.CloseAsync(token);
        _activeViews.Clear();
        _viewStack.Clear();
        _singleViewHistory.Clear();
        _currentSingleView = null;
        return true;
    }
    
    /// <summary>
    /// 루트 UI만 남기고 모든 스택을 닫습니다.
    /// </summary>
    public async void GoToRoot()
    {
        if (_viewStack.Count <= 1) return;
    
        UIView root = null;
        foreach (var view in _viewStack.ToList())
        {
            if (_viewStack.Count == 1)
            {
                root = view;
                break;
            }
        
            UIView removed = _viewStack.Pop();
            if (removed == null) continue;
            await removed.CloseAsync();
        }

        if (root == null) return;
        _viewStack.Clear();
        _viewStack.Push(root);
        _currentSingleView = root;
        await root.ShowAsync();
    }
    public async UniTask CloseAllViewsWithoutClearing()
    {
        foreach (var view in _activeViews.Values)
        {
            await view.CloseAsync();
        }

        _viewStack.Clear();
        _singleViewHistory.Clear();
        _currentSingleView = null;
    }
    public async UniTask<T> SafeGetView<T>() where T : UIView
    {
        var view = GetExistView<T>();
        if (view != null) return view;
        
        return await GetView<T>();
    }
}