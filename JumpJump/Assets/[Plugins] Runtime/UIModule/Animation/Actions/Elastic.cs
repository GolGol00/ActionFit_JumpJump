using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UserInterface.UIModule.Animation.Actions;

public class Elastic : BaseTween
{
    private const float AnimationDuration = 0.7f;
    private readonly Vector3 _changeScale = new(0.1f, 0.1f, 1f);

    public override async UniTask TweenSetAsync(RectTransform transform, CancellationToken cancellationToken = default)
    {
        await base.TweenSetAsync(transform, cancellationToken);
        
        if (Rect == null)  return;
        
        try
        {
            await UniTask.SwitchToMainThread(cancellationToken);
            if (!Rect.gameObject.activeInHierarchy) return;
            Rect.localScale = _changeScale;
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
            ActiveSequence.Append(Rect.DOScaleX(1.5f, AnimationDuration * 0.25f).SetEase(Ease.OutQuad));
            ActiveSequence.Join(Rect.DOScaleY(0.7f, AnimationDuration * 0.25f).SetEase(Ease.OutQuad));
            ActiveSequence.Append(Rect.DOScaleX(0.7f, AnimationDuration * 0.25f).SetEase(Ease.OutQuad));
            ActiveSequence.Join(Rect.DOScaleY(1.3f, AnimationDuration * 0.25f).SetEase(Ease.OutQuad));
            ActiveSequence.Append(Rect.DOScale(1f, AnimationDuration * 0.2f).SetEase(Ease.OutElastic, 0.5f, 0.3f));
            ActiveSequence.Insert(0, CanvasGroup.DOFade(1f, AlphaDuration).SetEase(Ease.OutQuad));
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
            ActiveSequence.Append(Rect.DOScale(1.1f, AnimationDuration * 0.2f).SetEase(Ease.OutQuad));
            ActiveSequence.Append(Rect.DOScaleY(0.5f, AnimationDuration * 0.2f).SetEase(Ease.InQuad));
            ActiveSequence.Join(Rect.DOScaleX(1.5f, AnimationDuration * 0.2f).SetEase(Ease.InQuad));
            ActiveSequence.Append(Rect.DOScale(_changeScale, AnimationDuration * 0.3f).SetEase(Ease.InBack));
            ActiveSequence.Insert(AnimationDuration * 0.4f, CanvasGroup.DOFade(0f, AnimationDuration * 0.3f).SetEase(Ease.InQuad));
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