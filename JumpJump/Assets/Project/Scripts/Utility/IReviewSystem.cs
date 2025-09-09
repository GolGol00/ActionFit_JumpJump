using System;
using UnityEngine;

public interface IReviewSystem
{
    bool IsReviewAvailable { get; }
    event Action OnSucceeded;
    event Action OnFlowNormally;
    void RequestReview();
}
