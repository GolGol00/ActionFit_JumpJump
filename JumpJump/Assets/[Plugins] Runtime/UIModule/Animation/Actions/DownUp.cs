using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UserInterface.UIModule.Animation.Actions;

/// <summary>
/// 아래에서 위로 이동 애니메이션
/// </summary>
public class DownUp : BaseTween
{
    private const float AnimationDuration = 0.4f;

    public override async UniTask TweenSetAsync(RectTransform transform, CancellationToken cancellationToken = default)
    {
        await base.TweenSetAsync(transform, cancellationToken);
        
        if (Rect == null)  return;
        
        try
        {
            await UniTask.SwitchToMainThread(cancellationToken);
            if (!Rect.gameObject.activeInHierarchy) return;
            Rect.localScale = Vector3.one;
            float height = Rect.rect.height;
            if (height <= 0) height = Screen.height;
            Rect.localPosition = new Vector3(0f, -height, 0f);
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
            ActiveSequence.Append(Rect.DOLocalMove(Vector3.zero, AnimationDuration).SetEase(Ease.OutQuad));
            ActiveSequence.Insert(0, CanvasGroup.DOFade(1f, AnimationDuration * 0.7f).SetEase(Ease.OutQuad));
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
            float height = Rect.rect.height;
            if (height <= 0) height = Screen.height;
            Vector3 targetPosition = new Vector3(0f, -height, 0f);
            ActiveSequence.Append(Rect.DOLocalMove(targetPosition, AnimationDuration).SetEase(Ease.InQuad));
            ActiveSequence.Insert(0, CanvasGroup.DOFade(0f, AnimationDuration * 0.7f).SetEase(Ease.InQuad));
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