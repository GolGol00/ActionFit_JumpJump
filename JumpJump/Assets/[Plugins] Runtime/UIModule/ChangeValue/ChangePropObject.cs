using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectCore.Preference;
using TMPro;
using UnityEngine;

namespace Scripts.UIModule.ChangeValue
{
    public abstract class ChangePropObject : MonoBehaviour
    {
        [SerializeField] private float tweenDuration = 1.0f;
        [SerializeField] private int tweenSteps = 30;
        private TMP_Text _currentValueText;
        private long _currentDisplayValue;
        private CancellationTokenSource _tweenCts;
        
        private void Awake()
        {
            _currentValueText = GetComponent<TMP_Text>();
        }
        
        public void UpdateValue(long value)
        {
            UpdateValueAsync(value).Forget();
        }
        
        private void CancelTween()
        {
            if (_tweenCts == null) return;
            if (!_tweenCts.IsCancellationRequested) _tweenCts.Cancel();
            _tweenCts.Dispose();
            _tweenCts = null;
        }
        
        private async UniTaskVoid UpdateValueAsync(long score)
        {
            if (!Prefs.Initialized) return;
            CancelTween();
            _tweenCts = new CancellationTokenSource();
            
            try
            {
                if (_currentDisplayValue == 0 || score == _currentDisplayValue)
                {
                    _currentDisplayValue = score;
                    _currentValueText.text = $"{score}";
                    return;
                }
                await TweenValueAsync(_currentDisplayValue, score, _tweenCts.Token);
            }
            catch (OperationCanceledException)
            {
               
            }
            catch (Exception ex)
            {
                Debug.LogError($"Tween error: {ex.Message}");
                _currentDisplayValue = score;
                _currentValueText.text = $"{score}";
            }
        }
        
        private async UniTask TweenValueAsync(long startValue, long endValue, CancellationToken cancellationToken)
        {
            float elapsedTime = 0;
            long difference = endValue - startValue;
            long actualSteps = (long)Mathf.Min(tweenSteps, Mathf.Abs(difference));
            if (actualSteps <= 1)
            {
                _currentDisplayValue = endValue;
                _currentValueText.text = $"{endValue}";
                return;
            }
            var startTime = Time.time;
            
            while (elapsedTime < tweenDuration)
            {
                cancellationToken.ThrowIfCancellationRequested();
                elapsedTime = Time.time - startTime;
                float normalizedTime = Mathf.Clamp01(elapsedTime / tweenDuration);
                float easedTime = EaseOutCubic(normalizedTime);
                long newValue = startValue + Mathf.RoundToInt(difference * easedTime);
                if (newValue != _currentDisplayValue)
                {
                    _currentDisplayValue = newValue;
                    _currentValueText.text = $"{newValue}";
                }
                await UniTask.NextFrame(PlayerLoopTiming.Update, cancellationToken);
            }
            _currentDisplayValue = endValue;
            _currentValueText.text = $"{endValue}";
        }
        
        private float EaseOutCubic(float t) => 1 - Mathf.Pow(1 - t, 3);
    }
}