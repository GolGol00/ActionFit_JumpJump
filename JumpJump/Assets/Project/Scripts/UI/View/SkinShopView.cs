using Cysharp.Threading.Tasks;
using UnityEngine;

public class SkinShopView : UI<SkinShopViewModel>
{
    [SerializeField] private SkinChangeBtn[] skinChangeBtns;
        
    protected override void BindViewModel()
    {
        
        // SkinShopViewModel.PurchasedAdRemove += AdRemovePackage;
        // ViewModel.CheckPurchasedAd();
        
    }
    public void UpdateSelectedSkin(SkinChangeBtn selectedBtn)
    {
        foreach (var btn in skinChangeBtns)
        {
            btn.SetSelect(btn == selectedBtn);
            btn.ActivePanel().Forget();
        }
    }
}
