using System;
using UnityEngine;

public partial class UINavigation
{
    private bool _isProcessingViewTransition;
    
    private void HandlingUIView(UIView existingView)
    {
        if (_isProcessingViewTransition) return;
        _isProcessingViewTransition = true;
        try
        {
            switch (existingView.OpenMode)
            {
                case UIOpenPolicy.Single:
                    HandleSingleMode(existingView);
                    break;
                case UIOpenPolicy.Stack:
                    HandleStackMode(existingView);
                    break;
                case UIOpenPolicy.Ignore:
                    break;
                default:
                    HandleSingleMode(existingView);
                    Debug.LogError($"[UIManager] Unknown UI open mode: {existingView.OpenMode}");
                    break;
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            _isProcessingViewTransition = false;
        }
    }
    
    /// <summary>
    /// 현재 표시 중인 Single 모드 UI가 있다면 히스토리에 저장하고 닫기
    /// </summary>
    private async void HandleSingleMode(UIView newView)
    {
        if (_currentSingleView == newView)
        {
            if (!_viewStack.Contains(newView)) _viewStack.Push(newView);
            return;
        }
        
        if (_currentSingleView != null)
        {
            if (!_singleViewHistory.Contains(_currentSingleView)) _singleViewHistory.Push(_currentSingleView);
            _currentSingleView.MarkAsBeingReplaced(true);
            await _currentSingleView.CloseAsync();
        }
        
        UIView[] stackCopy = new UIView[_viewStack.Count];
        _viewStack.CopyTo(stackCopy, 0);
        _viewStack.Clear();
        foreach (UIView view in stackCopy)
        {
            if (view == newView || view == _currentSingleView) continue;
            view.MarkAsBeingReplaced(true);
            await view.CloseAsync();
        }
        _currentSingleView = newView;
        _viewStack.Push(newView);
    }
    
    /// <summary>
    /// 스택에 추가하고 표시
    /// </summary>
    private void HandleStackMode(UIView newView)
    {
        if (!_viewStack.Contains(newView)) _viewStack.Push(newView);
    }
}