using System;
using TMPro;
using UnityEngine;

public class ADBreakView : UI<ADBreakViewModel>
{
    [SerializeField] private TextMeshProUGUI adBreakCountDown;

    protected override void BindViewModel()
    {
        OnViewShown += ViewModel.AdBreakCountDownAction;
        ViewModel.OnClose += Close;
        ViewModel.OnCountDown += CountDown;
        CountDown();
    }
        
    private void CountDown()
    {
        adBreakCountDown.text = ViewModel.AdBreakCountDown;
    }
        
    private async void Close()
    {
        try
        {
            OnViewShown -= ViewModel.AdBreakCountDownAction;
            ViewModel.OnClose -= Close;
            ViewModel.OnCountDown -= CountDown;
            ViewModel.CleanUp();
        }
        catch (Exception e)
        {
            Debug.LogException(e);
        }
        finally
        {
            await CloseAsync();
        }
    }
}
