using System;

using JSAM;
using ProjectCore.Module;
using ProjectCore.Monetize;
using Scripts.Core.Data;
using UnityEngine;

public  class OptionViewModel : ViewModelBase
{
    public enum Options { Sound = 0, Music = 1, Haptic = 2 }
        
    public static event Action OnOptionChanged;
        
    public override void Initialize()
    {
            
    }

    public override void CleanUp()
    {
            
    }

    public void Toggle(int optionNumber)
    {
        Options option = (Options)optionNumber;
        switch (option)
        {
            case Options.Sound:
                DB.Setting.IsSoundMute = !DB.Setting.IsSoundMute;
                AudioManager.SoundMuted = DB.Setting.IsSoundMute;
                break;
            case Options.Music:
                DB.Setting.IsMusicMute = !DB.Setting.IsMusicMute;
                AudioManager.MusicMuted = DB.Setting.IsMusicMute;
                break;
            case Options.Haptic:
                DB.Setting.IsHapticMute = !DB.Setting.IsHapticMute;
                Haptic.Using  = DB.Setting.IsHapticMute;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(option), option, null);
        }
        OnOptionChanged?.Invoke();
    }
        
    public void Restart()
    {
        if (ADS.IsInitialize && !DB.IAP.AdRemove)
        {
            ADS.ShowInterstitial(RestartResult);
        }
    }

    private void RestartResult(bool result)
    {
        JJGameManager.Instance.ReStartGame();
    }
}
