using ProjectCore.Preference;
using Scripts.Core.Data.Define;
using Scripts.Core.Data.Entities;

namespace Scripts.Core.Data
{
    public static class DB
    {
        public static CurrencyData Currency => Prefs.Get<CurrencyData>(GameData.SaveDataName, GameData.CurrencyData);
        public static PlayData Play => Prefs.Get<PlayData>(GameData.SaveDataName, GameData.PlayData);
        public static SettingData Setting => Prefs.Get<SettingData>(GameData.SaveDataName, GameData.SettingData);
        public static InAppPurchaseData IAP => Prefs.Get<InAppPurchaseData>(GameData.SaveDataName, GameData.IAPData);
        public static DateCycleData Date => Prefs.Get<DateCycleData>(GameData.SaveDataName, GameData.LifeCycleData);
    }
}