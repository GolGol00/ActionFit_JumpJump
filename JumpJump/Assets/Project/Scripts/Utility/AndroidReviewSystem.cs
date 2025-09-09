#if UNITY_ANDROID
using System;
using Cysharp.Threading.Tasks;
using Google.Play.Common;
using Google.Play.Review;
using UnityEngine;

public class AndroidReviewSystem : IReviewSystem
{
    #region Fields

#if UNITY_ANDROID
    private readonly ReviewManager _reviewManager;
    private PlayReviewInfo _playReviewInfo;
#endif


    public bool IsReviewAvailable =>
#if UNITY_ANDROID
        _playReviewInfo != null;
#else
        false;
#endif
        
    
    public event Action OnSucceeded;
    public event Action OnFlowNormally;

    #endregion

    #region Constructor

    public AndroidReviewSystem()
    {
#if UNITY_ANDROID
        _reviewManager = new ReviewManager();
        InitializeInternal();
#endif
    }
    
    private async void InitializeInternal()
    {
        try
        {
            PlayAsyncOperation<PlayReviewInfo, ReviewErrorCode> requestFlowOperation = _reviewManager.RequestReviewFlow();
            await requestFlowOperation;

            if (requestFlowOperation.Error != ReviewErrorCode.NoError)
            {
                Debug.LogError($"Review initialization failed: {requestFlowOperation.Error.ToString()}");
                return;
            }

            _playReviewInfo = requestFlowOperation.GetResult();
        }
        catch (Exception exception)
        {
            Debug.LogError($"Review initialization failed: {exception.Message}");
        }
    }

    #endregion

    #region Request

    public async void RequestReview()
    {
#if UNITY_ANDROID
        if (!IsReviewAvailable)
        {
            Debug.LogError("Review not available");
            return;
        }
        
        try
        {
            PlayAsyncOperation<VoidResult, ReviewErrorCode> launchFlowOperation = _reviewManager.LaunchReviewFlow(_playReviewInfo);
            await launchFlowOperation;
            if (launchFlowOperation.Error != ReviewErrorCode.NoError) return;
        }
        finally
        {
            OnSucceeded?.Invoke();
            _playReviewInfo = null;
        }
        
        OnFlowNormally?.Invoke();
#endif
    }

    #endregion
}
#endif