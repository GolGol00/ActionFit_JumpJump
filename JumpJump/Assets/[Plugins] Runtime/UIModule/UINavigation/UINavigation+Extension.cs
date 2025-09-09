using System;
using UnityEngine;

public partial class UINavigation
{
    /// <summary>
    /// 뒤로 갈 수 있는 스텍이 있는지 확인
    /// </summary>
    /// <returns></returns>
    public bool CanGoBack() => _singleViewHistory.Count > 0;
        
    /// <summary>
    /// UI 등록 여부 확인
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>해당 UI의 등록 여부</returns>
    public bool IsRegistered<T>() where T : UIView => _activeViews.ContainsKey(typeof(T));
        
    /// <summary>
    /// UI Stack의 Top 반환
    /// </summary>
    /// <returns></returns>
    public UIView GetTopView() => _viewStack.Count > 0 ? _viewStack.Peek() : null;
        
    /// <summary>
    /// 히스토리 초기화가 필요한 경우
    /// </summary>
    public void ClearHistory() => _singleViewHistory.Clear();
    
    /// <summary>
    ///  동적 UI 등록이 필요한 경우
    /// </summary>
    /// <param name="view"></param>
    public static void DynamicViewRegister(UIView view)
    {
        Type viewType = view.GetType();
        Instance._views[viewType] = view;
    }

    /// <summary>
    ///  동적 UI를 View List 에서 제거
    /// </summary>
    /// <param name="view"></param>
    public static void DynamicViewUnRegister(UIView view)
    {
        Type viewType = view.GetType();
        Instance._views.Remove(viewType);
    }
    
    /// <summary>
    /// UI 뷰가 열릴 때와 닫힐 때 발생하는 이벤트
    /// </summary>
    public static Action<UIView> OnViewOpened;
    public static event Action<UIView> OnViewClosed;
}