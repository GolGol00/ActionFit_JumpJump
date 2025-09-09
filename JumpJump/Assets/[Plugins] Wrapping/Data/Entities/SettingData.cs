using System;
using ProjectCore.Preference;
using Scripts.Core.Data.Define;
using UnityEngine;

namespace Scripts.Core.Data.Entities
{
    [Serializable]
    public class SettingData : PreferenceObjectBase
    {
        public SettingData() : base(GameData.SettingData) { }
        [SerializeField] private bool isMusicMute;
        [SerializeField] private bool isSoundMute;
        [SerializeField] private bool isHapticMute;
        
        public bool IsMusicMute
        {
            get => isMusicMute;
            set
            {
                isMusicMute = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }

        public bool IsSoundMute
        {
            get => isSoundMute;
            set
            {
                isSoundMute = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }
        public bool IsHapticMute
        {
            get => isHapticMute;
            set
            {
                isHapticMute = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }
        
        [SerializeField] private int localizeIndex = -1;

        public int LocalizeIndex
        {
            get
            {
                if (localizeIndex == -1)
                {
                    localizeIndex = UnityEngine.Device.Application.systemLanguage switch
                    {
                        SystemLanguage.English => 0,
                        SystemLanguage.Japanese => 1,
                        SystemLanguage.Korean => 2,
                        _ => 0
                    };
                }
                
                return localizeIndex;
            }
            set
            {
                localizeIndex = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }
    }
}