using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public abstract partial class UIView
{
    [Header("Animation Settings")]
    [SerializeField] private bool useAnimation = true;
    [SerializeField] private UITweenType tweenType = UITweenType.None;
    [SerializeField] private float showDelay;
    [SerializeField] private float hideDelay;
    
    private Sequence _currentShowSequence;
    private Sequence _currentHideSequence;
    private CancellationTokenSource _animationCts;
    
    /// <summary>
    /// 비동기 UI 표시 애니메이션
    /// </summary>
    private async UniTask ShowAnimationAsync(CancellationToken cancellationToken = default)
    {
        CancelRunningAnimation();
        try
        {
            _animationCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            CancellationToken token = _animationCts.Token;
            await UniTask.SwitchToMainThread(token);
            BeforeShow();
            if (useAnimation)
            {
                if (showDelay > 0)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(showDelay), DelayType.DeltaTime, PlayerLoopTiming.Update, token);
                }
                
                if (_rect != null && gameObject.activeInHierarchy)
                {
                    await _rect.PlayOpenAnimationAsync(tweenType, token);
                }
            }
            AfterShow();
        }
        catch (OperationCanceledException)
        {
            Debug.Log($"[{GetType().Name}] ShowAnimationAsync was cancelled");
        }
        catch (Exception e)
        {
            Debug.LogError($"[{GetType().Name}] Error in ShowAnimationAsync: {e.Message}\n{e.StackTrace}");
            AfterShow();
        }
        finally
        {
            DisposeCts();
        }
    }

    /// <summary>
    /// 비동기 UI 숨김 애니메이션
    /// </summary>
    private async UniTask CloseAnimationAsync(CancellationToken cancellationToken = default)
    {
        CancelRunningAnimation();
        try
        {
            _animationCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            CancellationToken token = _animationCts.Token;
            await UniTask.SwitchToMainThread(token);
            BeforeClose();
            
            if (useAnimation)
            {
                if (hideDelay > 0) await UniTask.Delay(TimeSpan.FromSeconds(hideDelay), DelayType.DeltaTime, PlayerLoopTiming.Update, token);
                
                if (_rect != null && gameObject.activeInHierarchy)
                {
                    if (await _rect.PlayCloseAnimationAsync(tweenType, token))
                    {
                        UITweenSystem.CleanupAnimation(_rect);
                    }
                }
            }
            AfterClose();
        }
        catch (OperationCanceledException)
        {
            
        }
        catch
        {
            AfterClose();
        }
        finally
        {
            DisposeCts();
        }
    }

    /// <summary>
    /// 실행 중인 애니메이션 취소
    /// </summary>
    private void CancelRunningAnimation()
    {
        if (_animationCts is { IsCancellationRequested: false }) _animationCts.Cancel();
    }
    
    /// <summary>
    /// 취소 토큰 정리
    /// </summary>
    private void DisposeCts()
    {
        if (_animationCts == null) return;
        
        try
        {
            _animationCts.Dispose();
            _animationCts = null;
        }
        catch (Exception e)
        {
            Debug.LogError($"[{GetType().Name}] Error disposing CTS: {e.Message}");
        }
    }

    /// <summary>
    /// 리소스 정리 (OnDestroy 또는 OnDisable에서 호출)
    /// </summary>
    private void CleanupAnimations()
    {
        
        _currentShowSequence.SafeKill();
        _currentHideSequence.SafeKill();
        CancelRunningAnimation();
        DisposeCts();
    }
}