using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UserInterface.UIModule.Animation.Actions;

/// <summary>
/// 애니메이션 없는 기본 트윈 액션
/// </summary>
public class None : BaseTween
{
    public override async UniTask TweenSetAsync(RectTransform transform, CancellationToken cancellationToken = default)
    {
        await base.TweenSetAsync(transform, cancellationToken);
        
        if (Rect == null)  return;
        
        try
        {
            await UniTask.SwitchToMainThread(cancellationToken);
            if (!Rect.gameObject.activeInHierarchy) return;
            Rect.localScale = Vector3.one;
            Rect.gameObject.SetActive(true);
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
            CanvasGroup.alpha = 1;
            Rect.localScale = Vector3.one;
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
            CanvasGroup.alpha = 0;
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