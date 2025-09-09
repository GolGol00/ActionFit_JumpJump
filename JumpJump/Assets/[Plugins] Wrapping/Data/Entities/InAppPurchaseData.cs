using System;
using ProjectCore.Preference;
using Scripts.Core.Data.Define;
using UnityEngine;

// using UnityEngine.Purchasing.Security;

namespace Scripts.Core.Data.Entities
{
    [Serializable]
    public class InAppPurchaseData : PreferenceObjectBase
    {
        public InAppPurchaseData() : base(GameData.IAPData) { }
        
        #region AD Remove
        [SerializeField] private bool adRemove;
        public bool AdRemove
        {
            get
            {
                return adRemove;
#if UNITY_EDITOR
#endif
                
                // return !ProjectCore.Monetize.IAP.IsInitialized
                //     ? adRemove
                //     : ProjectCore.Monetize.IAP.ValidateReceipt(IAP.ProductType.AD_Remove.ToString(),
                //         GooglePlayTangle.Data(), AppleTangle.Data());
            }
            set
            {
                adRemove = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }

        #endregion
    }
}