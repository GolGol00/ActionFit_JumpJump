using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UserInterface.UIModule.Animation.Actions;

/// <summary>
/// 회전 애니메이션 (캐주얼 게임 스타일)
/// </summary>
public class Rotation : BaseTween, ITweenAction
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
            Rect.localRotation = Quaternion.Euler(0, 0, -180f);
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

            ActiveSequence.Append(Rect.DOLocalRotateQuaternion(Quaternion.Euler(0f,0f,0f), AnimationDuration).SetEase(Ease.OutBack));
            ActiveSequence.Insert(0, Rect.DOScale(1f, AnimationDuration).SetEase(Ease.OutBack));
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
            
            ActiveSequence.Append(Rect.DOLocalRotate(new Vector3(0, 0, 180f), AnimationDuration).SetEase(Ease.InBack));
            ActiveSequence.Insert(0, Rect.DOScale(Vector3.zero, AnimationDuration).SetEase(Ease.InBack));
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