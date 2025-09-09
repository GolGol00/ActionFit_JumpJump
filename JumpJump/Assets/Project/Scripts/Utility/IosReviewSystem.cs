#if UNITY_IOS
using System;
using UnityEngine.iOS;
public class iOSReviewSystem : IReviewSystem
{
    #region Fields
    public bool IsReviewAvailable => true;
    public event Action OnSucceeded;
    public event Action OnFlowNormally;
    #endregion

    public void RequestReview()
    {
        bool reviewShown = Device.RequestStoreReview();
        if (reviewShown) OnSucceeded?.Invoke();
        OnFlowNormally?.Invoke();
    }
}
#endif