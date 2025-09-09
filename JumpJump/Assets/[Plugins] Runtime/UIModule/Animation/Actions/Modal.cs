using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UserInterface.UIModule.Animation.Actions;

/// <summary>
/// 모달 애니메이션 (스케일 + 약간의 회전)
/// </summary>
public class Modal : BaseTween
{
    private const float AnimationDuration = 0.5f;

    public override async UniTask TweenSetAsync(RectTransform transform, CancellationToken cancellationToken = default)
    {
        await base.TweenSetAsync(transform, cancellationToken);
        
        if (Rect == null)  return;
        
        try
        {
            await UniTask.SwitchToMainThread(cancellationToken);
            if (!Rect.gameObject.activeInHierarchy) return;
            Rect.localRotation = Quaternion.Euler(0, 0, -5f);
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

            ActiveSequence.Append(Rect.DOScale(1.05f, AnimationDuration * 0.4f).SetEase(Ease.OutBack, 1.2f));
            ActiveSequence.Append(Rect.DOScale(0.98f, AnimationDuration * 0.2f).SetEase(Ease.InOutQuad));
            ActiveSequence.Append(Rect.DOScale(1f, AnimationDuration * 0.2f).SetEase(Ease.InOutQuad));
            ActiveSequence.Insert(0, Rect.DOLocalRotate(Vector3.zero, AnimationDuration * 0.4f).SetEase(Ease.OutQuad));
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
            
            ActiveSequence.Append(Rect.DOScale(1.05f, AnimationDuration * 0.2f).SetEase(Ease.OutQuad));
            ActiveSequence.Append(Rect.DOScale(Vector3.zero, AnimationDuration * 0.4f).SetEase(Ease.InBack, 1.2f));
            ActiveSequence.Insert(AnimationDuration * 0.2f, Rect.DOLocalRotate(new Vector3(0, 0, 5f), AnimationDuration * 0.4f).SetEase(Ease.InQuad));
            ActiveSequence.Insert(AnimationDuration * 0.2f, CanvasGroup.DOFade(0f, AnimationDuration * 0.3f).SetEase(Ease.InQuad));
            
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