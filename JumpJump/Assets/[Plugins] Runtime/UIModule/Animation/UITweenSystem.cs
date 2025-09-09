using UnityEngine;
using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UserInterface.UIModule.Animation.Actions;

/// <summary>
/// UI 애니메이션 시스템을 관리하는 클래스입니다.
/// 다양한 UI 열기/닫기 애니메이션을 제공합니다.
/// </summary>
public static class UITweenSystem
{
    /// <summary>
    /// 지원되는 모든 트윈 액션을 저장하는 딕셔너리입니다.
    /// </summary>
    private static readonly Dictionary<UITweenType, ITweenAction> TweenActions = new()
    {
        [UITweenType.None] = new None(),
        [UITweenType.Scale] = new Scale(),
        [UITweenType.Fade] = new Fade(),
        [UITweenType.UpDown] = new UpDown(),
        [UITweenType.DownUp] = new DownUp(),
        [UITweenType.LeftRight] = new LeftRight(),
        [UITweenType.RightLeft] = new RightLeft(),
        [UITweenType.Bounce] = new Bounce(),
        [UITweenType.Modal] = new Modal(),
        [UITweenType.Popup] = new Popup(),
        [UITweenType.Rotation] = new Rotation(),
        [UITweenType.Elastic] = new Elastic(),
    };

    /// <summary>
    /// 액티브 애니메이션 추적을 위한 딕셔너리
    /// </summary>
    private static readonly Dictionary<int, CancellationTokenSource> ActiveAnimations = new();

    /// <summary>
    /// 지정된 트윈 타입에 대한 액션을 가져옵니다.
    /// 정의되지 않은 타입인 경우 None 타입을 반환합니다.
    /// </summary>
    /// <param name="type">트윈 타입</param>
    /// <returns>트윈 액션 인스턴스</returns>
    private static ITweenAction GetTweenAction(UITweenType type)
    {
        if (TweenActions.TryGetValue(type, out ITweenAction action)) return action;
        Debug.LogWarning($"[UITweenSystem] 정의되지 않은 Tween 타입입니다: {type}. None으로 대체합니다.");
        return TweenActions[UITweenType.None];
    }

    /// <summary>
    /// 기존 애니메이션 취소 및 새 CancellationTokenSource 생성
    /// </summary>
    private static CancellationTokenSource CreateCancellationToken(RectTransform viewRect)
    {
        int instanceId = viewRect.GetInstanceID();
        if (ActiveAnimations.TryGetValue(instanceId, out CancellationTokenSource oldCts))
        {
            if (!oldCts.IsCancellationRequested) oldCts.Cancel();
            oldCts.Dispose();
        }
        CancellationTokenSource cts = new CancellationTokenSource();
        ActiveAnimations[instanceId] = cts;
        return cts;
    }

    /// <summary>
    /// UI 열기 애니메이션을 비동기로 실행합니다.
    /// </summary>
    public static async UniTask<bool> PlayOpenAnimationAsync(this RectTransform viewRect, UITweenType type, CancellationToken cancellationToken = default)
    {
        if (viewRect == null)
        {
            Debug.LogError("[UITweenSystem] PlayOpenAnimationAsync: viewRect is null");
            return false;
        }
        
        try
        {
            viewRect.DOKill();
            CancellationTokenSource linkedCts = CreateCancellationToken(viewRect);
            using CancellationTokenSource combinedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, linkedCts.Token);
            ITweenAction action = GetTweenAction(type);
            await action.TweenSetAsync(viewRect, combinedCts.Token);
            return await action.PlayTweenAsync(combinedCts.Token);
        }
        catch (OperationCanceledException)
        {
            Debug.Log($"[UITweenSystem] PlayOpenAnimationAsync was cancelled for {viewRect.name}");
            return false;
        }
        catch (Exception e)
        {
            Debug.LogError($"[UITweenSystem] Error in PlayOpenAnimationAsync: {e.Message}\n{e.StackTrace}");
            return false;
        }
    }

    /// <summary>
    /// UI 닫기 애니메이션을 비동기로 실행합니다.
    /// </summary>
    public static async UniTask<bool> PlayCloseAnimationAsync(this RectTransform viewRect, UITweenType type, CancellationToken cancellationToken = default)
    {
        if (viewRect == null)
        {
            Debug.LogError("[UITweenSystem] PlayCloseAnimationAsync: viewRect is null");
            return false;
        }
        
        try
        {
            viewRect.DOKill();
            CancellationTokenSource linkedCts = CreateCancellationToken(viewRect);
            using CancellationTokenSource combinedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, linkedCts.Token);
            ITweenAction action = GetTweenAction(type);
            return await action.CloseTweenAsync(combinedCts.Token);
        }
        catch (OperationCanceledException)
        {
            Debug.Log($"[UITweenSystem] PlayCloseAnimationAsync was cancelled for {viewRect.name}");
            return false;
        }
        catch (Exception e)
        {
            Debug.LogError($"[UITweenSystem] Error in PlayCloseAnimationAsync: {e.Message}\n{e.StackTrace}");
            return false;
        }
    }
    
    /// <summary>
    /// 더 이상 필요하지 않은 리소스를 정리합니다.
    /// </summary>
    public static void CleanupAnimation(RectTransform viewRect)
    {
        if (viewRect == null) return;
        int instanceId = viewRect.GetInstanceID();
        if (!ActiveAnimations.TryGetValue(instanceId, out CancellationTokenSource cts)) return;
        if (!cts.IsCancellationRequested) cts.Cancel();
        cts.Dispose();
        ActiveAnimations.Remove(instanceId);
    }
}