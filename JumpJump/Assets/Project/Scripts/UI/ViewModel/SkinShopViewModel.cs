using System;
using Scripts.Core.Data;
using UnityEngine;

public class SkinShopViewModel : ViewModelBase
{
    public static Action PurchasedAdRemove;
        
    public override void Initialize() {}

    public void CheckPurchasedAd()
    {
        if (DB.IAP.AdRemove) PurchasedAdRemove?.Invoke();
    }

    public override void CleanUp() { }
}
