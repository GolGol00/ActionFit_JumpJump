using ProjectCore.Monetize;
using Scripts.Core.Data;
using UnityEngine;

[CreateAssetMenu(menuName = "SDK/AppOpenCondition")]
public class AppOpenCondition : CustomAdsConditionSO
{
    public override bool IsMatched()
    {
        return !DB.IAP.AdRemove || DB.Play.IsAppStarted(1);
    }
}