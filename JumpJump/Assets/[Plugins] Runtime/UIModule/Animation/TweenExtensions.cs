using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// DOTween 애니메이션 안전한 사용을 위한 확장 메서드 모음
/// </summary>
public static class TweenExtensions
{
    /// <summary>
    /// 기존 트윈 안전하게 중단 후 새 트윈 생성
    /// </summary>
    public static Sequence CreateSafeSequence(this MonoBehaviour context, Sequence oldSequence)
    {
        try
        {
            if (oldSequence != null && oldSequence.IsActive()) oldSequence.Kill();
            Sequence newSequence = DOTween.Sequence();
            if (context != null) newSequence.SetLink(context.gameObject);
            return newSequence;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error in CreateSafeSequence: {e.Message}");
            return DOTween.Sequence();
        }
    }
    
    /// <summary>
    /// RectTransform 애니메이션을 안전하게 실행
    /// </summary>
    public static Sequence AnimateSafely(this RectTransform rect, Action<Sequence> setupAnimation, Action onComplete = null)
    {
        if (rect == null || !rect.gameObject.activeInHierarchy)
        {
            onComplete?.Invoke();
            return null;
        }
        
        try
        {
            rect.DOKill();
            Sequence sequence = DOTween.Sequence();
            sequence.SetLink(rect.gameObject);
            setupAnimation?.Invoke(sequence);
            
            sequence.OnComplete(() => 
            {
                try
                {
                    onComplete?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error in AnimateSafely callback: {e.Message}");
                    onComplete?.Invoke();
                }
            });
            
            return sequence;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error in AnimateSafely: {e.Message}");
            onComplete?.Invoke();
            return null;
        }
    }
    
    /// <summary>
    /// RectTransform 애니메이션을 비동기로 안전하게 실행
    /// </summary>
    public static async UniTask<bool> AnimateSafelyAsync(this RectTransform rect, Action<Sequence> setupAnimation, CancellationToken cancellationToken = default)
    {
        if (rect == null || !rect.gameObject.activeInHierarchy) return false;
        
        try
        {
            await UniTask.SwitchToMainThread(cancellationToken);
            rect.DOKill();
            UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
            Sequence sequence = DOTween.Sequence();
            sequence.SetLink(rect.gameObject);
            setupAnimation?.Invoke(sequence);
            sequence.OnComplete(() => tcs.TrySetResult(true));
            await using (cancellationToken.Register(() => 
                         {
                             if (sequence.IsActive()) sequence.Kill();
                             tcs.TrySetCanceled();
                         })) return await tcs.Task;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error in AnimateSafelyAsync: {e.Message}");
            return false;
        }
    }
    
    /// <summary>
    /// 안전하게 트윈 종료
    /// </summary>
    public static void SafeKill(this Tween tween, bool complete = false)
    {
        if (tween == null) return;
        
        try
        {
            if (!tween.IsActive()) return;
            if (complete) tween.Complete();
            else tween.Kill();
        }
        catch (Exception e)
        {
            Debug.LogError($"Error in SafeKill: {e.Message}");
        }
    }
    
    /// <summary>
    /// 비동기로 트윈 실행 및 완료 대기
    /// </summary>
    public static async UniTask<bool> ExecuteAndWaitAsync(this Tween tween, CancellationToken cancellationToken = default)
    {
        if (tween == null) return false;
        
        try
        {
            UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
            tween.OnComplete(() => tcs.TrySetResult(true));
            await using (cancellationToken.Register(() =>
                         {
                             if (tween.IsActive()) tween.Kill(); 
                             tcs.TrySetCanceled(); 
                             
                         })) return await tcs.Task;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error in ExecuteAndWaitAsync: {e.Message}");
            return false;
        }
    }
    
    /// <summary>
    /// DOTween 초기화 설정 - 앱 시작 시 한 번만 호출
    /// </summary>
    public static void SetupDoTween()
    {
        try
        {
            DOTween.SetTweensCapacity(500, 50);
            DOTween.logBehaviour = LogBehaviour.ErrorsOnly;
            DOTween.defaultAutoPlay = AutoPlay.All;
            DOTween.useSafeMode = true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error in SetupDOTween: {e.Message}");
        }
    }
}