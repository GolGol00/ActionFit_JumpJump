using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UserInterface.UIModule.Animation.Actions;

/// <summary>
/// 페이드 애니메이션
/// </summary>
public class Fade : BaseTween
{
    private const float AnimationDuration = 0.25f;
    
    public override async UniTask TweenSetAsync(RectTransform transform, CancellationToken cancellationToken = default)
    {
        await base.TweenSetAsync(transform, cancellationToken);
        
        if (Rect == null)  return;
        
        try
        {
            await UniTask.SwitchToMainThread(cancellationToken);
            if (!Rect.gameObject.activeInHierarchy) return;
            Rect.localScale = Vector3.one;
        }
        catch (OperationCanceledException) {}
        catch (Exception e)
        {
            Debug.LogError($"[DownUp] Error in TweenSetAsync: {e.Message}\n{e.StackTrace}");
        }
    }

    public override async UniTask<bool> PlayTweenAsync(CancellationToken cancellationToken = default)
    {
        bool result = await base.PlayTweenAsync(cancellationToken);
        if (!result) return false;
        try
        {
            UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
            await UniTask.SwitchToMainThread(cancellationToken);
            if (Rect == null || CanvasGroup == null) return false;
            ActiveSequence = DOTween.Sequence();
            ActiveSequence.SetId(TweenId);
            ActiveSequence.SetLink(Rect.gameObject);
            ActiveSequence.Append(CanvasGroup.DOFade(1f, AnimationDuration).SetEase(Ease.OutQuad));
            ActiveSequence.OnComplete(() => tcs.TrySetResult(true));
            await using (cancellationToken.Register(() => tcs.TrySetCanceled()))  return await tcs.Task;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch
        {
            return false;
        }
    }

    public override async UniTask<bool> CloseTweenAsync(CancellationToken cancellationToken = default)
    {
        if (!await base.CloseTweenAsync(cancellationToken)) return false;
        
        try
        {
            UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
            await UniTask.SwitchToMainThread(cancellationToken);
            if (Rect == null || CanvasGroup == null) return false;
            ActiveSequence = DOTween.Sequence();
            ActiveSequence.SetId(TweenId);
            ActiveSequence.SetLink(Rect.gameObject);
            ActiveSequence.Append(CanvasGroup.DOFade(0f, AnimationDuration).SetEase(Ease.InQuad));
            ActiveSequence.OnComplete(() => tcs.TrySetResult(true));
            await using (cancellationToken.Register(() => tcs.TrySetCanceled())) return await tcs.Task;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch
        {
            return false;
        }
    }
}