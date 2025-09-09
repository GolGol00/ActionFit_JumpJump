using System;
using Core;
using Cysharp.Threading.Tasks;
using Scripts.Core.Data;
using UnityEngine;

public class ADBreakTimer : MonoBehaviour
{
    [SerializeField] private int _adIntervalSeconds = 120;
    private float _lastBreakTime;
    private bool _alreadyShown = false;

    private JJPlayerController _player;
    private bool _pendingAd = false;
    private bool _runningAd = false;

    public static Action OnStartAdBreak;

    private void Start()
    {
        _player = JJGameManager.Instance.GetPlayer().GetComponent<JJPlayerController>();
        _lastBreakTime = Time.realtimeSinceStartup;

        MonitorAdBreakTimer().Forget();
    }

    private void OnEnable()
    {
        OnStartAdBreak += TriggerAdBreakManually;
    }

    private void OnDisable()
    {
        OnStartAdBreak -= TriggerAdBreakManually;
    }

    private async UniTaskVoid MonitorAdBreakTimer()
    {
        while (true)
        {
            await UniTask.Delay(1000); 

            if (DB.IAP.AdRemove || _runningAd) continue;

            float now = Time.realtimeSinceStartup;
            float interval = _alreadyShown ? _adIntervalSeconds * 0.5f : _adIntervalSeconds;

            if (now - _lastBreakTime >= interval)
            {
                _lastBreakTime = now;
                OnAdBreakDue();
            }
        }
    }

    private void TriggerAdBreakManually()
    {
        _lastBreakTime = Time.realtimeSinceStartup;
        OnAdBreakDue();
    }

    private void OnAdBreakDue()
    {
        if (DB.IAP.AdRemove || _runningAd) return;

        _player?.SetInputLock(true);

        if (_player != null && (_player.IsCharging || _player.IsJumping))
        {
            if (_pendingAd) return;
            _pendingAd = true;

            void WaitAndStart()
            {
                _player.OnLanded -= WaitAndStart;
                _pendingAd = false;
                StartAdBreakAsync().Forget();
            }

            _player.OnLanded += WaitAndStart;
        }
        else
        {
            StartAdBreakAsync().Forget();
        }
    }

    private async UniTask StartAdBreakAsync()
    {
        if (_runningAd) return;
        _runningAd = true;

        try
        {
            var view = await UINavigation.Instance.SafeGetView<ADBreakView>();
            await view.ShowAsync();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            CleanupAfterAd();
        }
    }

    private void CleanupAfterAd()
    {
        _runningAd = false;
        _player?.SetInputLock(false);
        _lastBreakTime = Time.realtimeSinceStartup;
        Debug.Log("[ADBreakTimer] 광고 종료, 입력 재개");
    }

    private void OnDestroy()
    {
        _player?.SetInputLock(false);
    }
}
