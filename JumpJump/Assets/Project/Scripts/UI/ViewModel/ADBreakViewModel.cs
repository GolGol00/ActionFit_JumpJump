using System;
using Cysharp.Threading.Tasks;
using ProjectCore.Monetize;
using UnityEngine;

public class ADBreakViewModel :  ViewModelBase
{
    private const int DefaultAdBreakCountDown = 3;
    public string AdBreakCountDown { get; private set; }

    public event Action OnCountDown;
    public event Action OnClose;
    public override void Initialize()
    {
        AdBreakCountDown = DefaultAdBreakCountDown.ToString();
    }

    public async void AdBreakCountDownAction()
    {
        try
        {
            int countDown = DefaultAdBreakCountDown;
            while (countDown > 0)
            {
                await UniTask.Delay(1000);
                countDown--;
                AdBreakCountDown = countDown.ToString();
                OnCountDown?.Invoke();
            }
            await ShowInterstitialAsync(true);
            OnClose?.Invoke();
        }
        catch
        {
            OnClose?.Invoke();
        }
    }

    public override void CleanUp()
    {
            
    }
}
