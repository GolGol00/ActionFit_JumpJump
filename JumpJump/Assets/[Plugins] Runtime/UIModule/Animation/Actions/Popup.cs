using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Scripts.Core.Resolution;
using UnityEngine;
using UserInterface.UIModule.Animation.Actions;

public class Popup : BaseTween, ITweenAction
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
            Rect.localScale = Vector3.one;
            Rect.localPosition = new Vector3(0f, Rect.rect.height * 0.7f, 0f);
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

            ActiveSequence.Append(Rect.DOLocalMove(Vector3.zero, AnimationDuration * 0.5f).SetEase(Ease.OutQuad));
            ActiveSequence.Append(Rect.DOLocalMoveY(15f, AnimationDuration * 0.15f).SetEase(Ease.OutQuad));
            ActiveSequence.Append(Rect.DOLocalMoveY(-10f, AnimationDuration * 0.15f).SetEase(Ease.InOutQuad));
            ActiveSequence.Append(Rect.DOLocalMoveY(5f, AnimationDuration * 0.1f).SetEase(Ease.InOutQuad));
            ActiveSequence.Append(Rect.DOLocalMoveY(0f, AnimationDuration * 0.1f).SetEase(Ease.InOutQuad));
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
            
            ActiveSequence.Append(Rect.DOLocalMoveY(20f, 0.2f).SetEase(Ease.OutQuad));
            ActiveSequence.Append(Rect.DOLocalMoveY(-CameraResolution.Instance.GetCurrentCameraHeight(), 0.3f).SetEase(Ease.InQuad));
            ActiveSequence.Insert(0.1f, CanvasGroup.DOFade(0f, 0.3f).SetEase(Ease.InQuad));
            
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