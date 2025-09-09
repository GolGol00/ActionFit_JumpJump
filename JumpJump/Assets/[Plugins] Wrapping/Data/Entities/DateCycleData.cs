using System;
using ProjectCore.Preference;
using Scripts.Core.Data.Define;

namespace Scripts.Core.Data.Entities
{
    [Serializable]
    public class DateCycleData : PreferenceObjectBase
    {
        public DateCycleData() : base(GameData.LifeCycleData)
        {
        }
    }
}