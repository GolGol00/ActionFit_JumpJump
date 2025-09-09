using ProjectCore.Monetize;
using UnityEngine;

[CreateAssetMenu(menuName = "SDK/InterstitialCondition")]
public class InterstitialCondition : CustomAdsConditionSO
{
    [SerializeReference] private int interval = 10;
    public static float RemainTime;
    public override bool IsMatched()
    {
        if (RemainTime <= 0) return true;
        return Time.time - RemainTime >= interval;
    }
}