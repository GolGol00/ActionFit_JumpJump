using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace UserInterface.UIModule.Animation.Actions
{
    public abstract class BaseTween : ITweenAction
    {
        protected RectTransform Rect { get; private set; }
        protected CanvasGroup CanvasGroup { get; private set; }
        protected const float AlphaDuration = 0.2f;
        protected Sequence ActiveSequence;
        protected string TweenId;
        private CancellationTokenSource _cts;

        public virtual async UniTask TweenSetAsync(RectTransform transform, CancellationToken cancellationToken = default)
        {
            if (transform == null)
            {
                Debug.LogWarning($"[{GetType().Name}] TweenSetAsync received null transform");
                return;
            }
            
            try
            {
                if (_cts != null)
                {
                    _cts.Cancel();
                    _cts.Dispose();
                }
                _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                await UniTask.SwitchToMainThread(_cts.Token);
                SetRectTransform(transform);
                SetCanvasGroup(transform);
            }
            catch (OperationCanceledException)
            {
                Debug.Log($"[{GetType().Name}] TweenSetAsync was cancelled");
            }
            catch (Exception e)
            {
                Debug.LogError($"[{GetType().Name}] Error in TweenSetAsync: {e.Message}\n{e.StackTrace}");
            }
        }

        private void SetRectTransform(RectTransform transform)
        {
            Rect = transform;
            if (Rect == null || !Rect.gameObject.activeInHierarchy) return;
            Rect.localPosition = Vector3.zero;
            Rect.localScale = Vector3.zero;
            Rect.localRotation = Quaternion.identity;
        }

        private async void SetCanvasGroup(RectTransform transform)
        {
            CanvasGroup = Rect.gameObject.GetComponent<CanvasGroup>();
            if (CanvasGroup == null)
            {
                await UniTask.NextFrame(_cts.Token);
                CanvasGroup = Rect.gameObject.AddComponent<CanvasGroup>();
                if (CanvasGroup == null) return;
            }
                
            CanvasGroup.alpha = 0f;
            TweenId = $"{GetType().Name}_{transform.GetInstanceID()}";
        }

        public virtual async UniTask<bool> PlayTweenAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await KillActiveTweensAsync(cancellationToken);
                return IsValid();
            }
            catch (Exception e)
            {
                Debug.LogError($"[{GetType().Name}] Error in PlayTweenAsync: {e.Message}\n{e.StackTrace}");
                return false;
            }
        }

        public virtual async UniTask<bool> CloseTweenAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await KillActiveTweensAsync(cancellationToken);
                return IsValid();
            }
            catch (Exception e)
            {
                Debug.LogError($"[{GetType().Name}] Error in CloseTweenAsync: {e.Message}\n{e.StackTrace}");
                return false;
            }
        }

        private async UniTask KillActiveTweensAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await UniTask.SwitchToMainThread(cancellationToken);
                
                if (ActiveSequence != null && ActiveSequence.IsActive())
                {
                    ActiveSequence.Kill(true);
                    ActiveSequence = null;
                }
                
                if (!string.IsNullOrEmpty(TweenId)) DOTween.Kill(TweenId);
                await UniTask.NextFrame(cancellationToken);
            }
            catch (OperationCanceledException) { }
            catch (Exception e)
            {
                Debug.LogError($"[{GetType().Name}] Error in KillActiveTweensAsync: {e.Message}\n{e.StackTrace}");
            }
        }
        

        private bool IsValid()
        {
            if (Rect == null)
            {
                return false;
            }
            
            if (!Rect.gameObject.activeInHierarchy)
            {
                Debug.LogWarning($"[{GetType().Name}] GameObject is not active");
                return false;
            }

            if (CanvasGroup != null) return true;
            
            Debug.LogWarning($"[{GetType().Name}] CanvasGroup is null");
            return false;
        }
    }
}