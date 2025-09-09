using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Core
{
    public class TimeController : MonoBehaviour
    {
#region Fields

        private readonly CancellationTokenSource _cancellationTokenSource = new();
        private readonly float _updateAsyncDeltaTime = 1f;
        private float _secondTimer;
        private float _tenSecondTimer;
        private static bool _isRunning = true;
        
        public float GetTime() { return _secondTimer; }
        public static bool IsRunning => _isRunning;
        
        private static readonly Dictionary<string, CustomSecondEvent> CustomSecondDict = new();
        private readonly List<CustomSecondEvent> _tempTimersList = new();

        private class CustomSecondEvent
        {
            public float CustomInterval;
            public float CustomSeconds;
            public Action OnTick;
        }

#endregion

#region Tick Events

        public static event Action<float> OnUpdate = delegate { };
        public static event Action OnSecondUpdate = delegate { };
        public static event Action OnTenSecondUpdate = delegate { };
        public static event Action<float> OnUpdateAsync = delegate { };
        public static event Action OnSecondUpdateAsync = delegate { };

#endregion

#region Events

public static event Action OnResume;
public static event Action OnPause;

#endregion

#region Unity Methods

        private void Start()
        {
            StartAsyncUpdate();
        }

        private void Update()
        {
            if (!_isRunning) return;

            float deltaTime = Time.deltaTime;
            OnUpdate?.Invoke(deltaTime);

            UpdateTimers(deltaTime);
        }
        
        private void UpdateTimers(float deltaTime)
        {
            // 1초 타이머
            _secondTimer += deltaTime;
            if (_secondTimer >= 1f)
            {
                OnSecondUpdate?.Invoke();
                JJGameManager.Instance.AddPlayTime(1);
                _secondTimer -= 1f;
                UpdateCustomTimers(1f);
            }

            // 10초 타이머
            _tenSecondTimer += deltaTime;
            if (!(_tenSecondTimer >= 10f)) return;
            OnTenSecondUpdate?.Invoke();
            _tenSecondTimer -= 10f;
        }

        private void OnDestroy()
        {
            ClearAllCustomIntervals();
            StopAsyncUpdate();
        }

#endregion

#region Async Methods

        private async void StartAsyncUpdate()
        {
            while (!_cancellationTokenSource.Token.IsCancellationRequested)
            {
                OnUpdateAsync?.Invoke(_updateAsyncDeltaTime);
                await Task.Delay(TimeSpan.FromSeconds(_updateAsyncDeltaTime));
            }
        }

        private async void StartAsyncSecondUpdate()
        {
            while (!_cancellationTokenSource.Token.IsCancellationRequested)
            {
                OnSecondUpdateAsync?.Invoke();
                await Task.Delay(TimeSpan.FromSeconds(1));
            }
        }

        private void StopAsyncUpdate()
        {
            _cancellationTokenSource.Cancel();
            _isRunning = false;
        }

#endregion

#region Public Methods

        #region Custom Interval
        
        public static void SetCustomInterval(string timeName, float interval, Action onTick = null)
        {
            if (CustomSecondDict.TryGetValue(timeName, out _)) return;
    
            CustomSecondEvent newInterval = new CustomSecondEvent
            {
                CustomInterval = Mathf.Max(1f, interval),
                CustomSeconds = 0,
                OnTick = onTick
            };
            CustomSecondDict.Add(timeName, newInterval);
        }
        
        private void UpdateCustomTimers(float seconds)
        {
            if (CustomSecondDict.Count <= 0) return;
            _tempTimersList.Clear();
            _tempTimersList.AddRange(CustomSecondDict.Values);
            foreach (var timer in _tempTimersList)
            {
                timer.CustomSeconds += seconds;
                if (!(timer.CustomSeconds >= timer.CustomInterval)) continue;
                timer.OnTick?.Invoke();
                timer.CustomSeconds -= timer.CustomInterval;
            }
        }
        
        public static void RemoveCustomInterval(string timeName) => CustomSecondDict.Remove(timeName);
        public static void ClearAllCustomIntervals() => CustomSecondDict.Clear();

        #endregion

        #region Pause && Resume
        
        // UI에서 호출하는 일시 정지
        public static void PauseAllUpdates()
        { 
            _isRunning = false;
            OnPause?.Invoke();
            Debug.Log("PAUSE");
        }

        // UI에서 호출하는 재개
        public static void ResumeAllUpdates()
        {
            _isRunning = true;
            OnResume?.Invoke();
            Debug.Log("RESUME");
        }

        #endregion
        
#endregion
    }
}