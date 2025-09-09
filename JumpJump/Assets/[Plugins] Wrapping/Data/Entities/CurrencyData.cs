using System;
using ProjectCore.Preference;
using Scripts.Core.Data.Define;
using Scripts.UIModule.Provider;
using UnityEngine;

namespace Scripts.Core.Data.Entities
{
    public enum CurrencyType { None, Gold, Hammer, Shaker }

    [Serializable]
    public class CurrencyData : PreferenceObjectBase
    {
        public CurrencyData() : base(GameData.CurrencyData) { }

        [SerializeField] private long gold;

        public long Gold
        {
            get => gold;
            set
            {
                gold = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }

        [SerializeField] private long hammer;

        public long Hammer
        {
            get => hammer;
            set
            {
                hammer = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }

        [SerializeField] private long shaker;

        public long Shaker
        {
            get => shaker;
            set
            {
                shaker = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }

        public void AddCurrency(CurrencyType type, long amount)
        {
            switch (type)
            {
                case CurrencyType.Gold: Gold += amount; return;
                case CurrencyType.Hammer: Hammer += amount; return;
                case CurrencyType.Shaker: Shaker += amount; return;
                case CurrencyType.None:
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        public long GetValue(CurrencyType type)
        {
            switch (type)
            {
                case CurrencyType.Gold: return Gold;
                case CurrencyType.Hammer: return Hammer;
                case CurrencyType.Shaker: return Shaker;
                case CurrencyType.None:
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }
    }
}