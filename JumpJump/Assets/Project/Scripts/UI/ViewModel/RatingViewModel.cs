using System;
using Scripts.Core.Data;
using UnityEngine;

public class RatingViewModel : ViewModelBase
{  
    
    private int _currentRating = 5;
        public int CurrentRating
        {
            get => _currentRating;
            private set
            {
                if (_currentRating.Equals(value)) return;
                _currentRating = value;
            }
        }

        public event Action OnChangeRating;

        private readonly string[] _feedBackTitle =
        {
            "Wasn’t fun enough? Tell us how we can improve! \ud83c\udfae",
            "「思ったより楽しくなかった？ご意見を聞かせてください！」",
            "재미없었나요? 더 나아질 수 있게 도와주세요!"
        };
        
        #region Star

        public RatingStar[] Stars { get; set; }
        
        public override void Initialize()
        {
            InitReviewSystem();
            InitStars();
        }

        public override void CleanUp()
        {
            foreach (var star in Stars) star.OnStarSelected -= OnStarSelected;
        }
        
        private async void InitStars()
        {
            for (int i = 0; i < Stars.Length; i++)
            {
                Stars[i].SetStarIndex(i);
                Stars[i].OnStarSelected += OnStarSelected;
            }
             
            await Cysharp.Threading.Tasks.UniTask.NextFrame();
            SetRating(5);
        }

        private void OnStarSelected(int index) => SetRating(index + 1);

        private void SetRating(int rating)
        {
            CurrentRating = Mathf.Clamp(rating, 0, Stars.Length);
            UpdateStarsDisplay(CurrentRating);
            UpdateBtnText();
            OnChangeRating?.Invoke();
        }

        private void UpdateStarsDisplay(int rating)
        {
            for (int i = 0; i < Stars.Length; i++)
            {
                if (i < rating) Stars[i].SelectStar();
                else Stars[i].UnSelectStar();
            }
        }

        public string UpdateBtnText() => _feedbackSystem.GetResponse(CurrentRating >= 5);
        
        #endregion

        #region Feedback

        private IReviewSystem _reviewSystem;
        private FeedbackSystem _feedbackSystem;

        private void InitReviewSystem()
        {
#if UNITY_ANDROID
            _reviewSystem = new AndroidReviewSystem();
#elif UNITY_IOS
    _reviewSystem = new iOSReviewSystem();
#else
    Debug.Log("[Rating] Running in Editor: ReviewSystem is a dummy.");
#endif

            _feedbackSystem = new FeedbackSystem(_feedBackTitle);

            _reviewSystem.OnSucceeded += () => Debug.Log("[Rating] Review succeeded event fired.");
            _reviewSystem.OnFlowNormally += () => Debug.Log("[Rating] Review flow completed.");
            _feedbackSystem.OnSucceeded += () => Debug.Log("[Rating] Feedback succeeded event fired.");
        }

        public event Action OnConfirm;
        
        private void OnSuccessReviewConfirm() => DB.Play.IsVoteRating = true;
        private void OnFlowNormallyConfirm() => OnConfirm?.Invoke();
        private void OnSucceedIntegrated()
        {
            OnSuccessReviewConfirm();
            OnFlowNormallyConfirm();
        }

        public void ConfirmReview()
        {
#if UNITY_EDITOR
            Debug.Log($"[Rating] ConfirmReview called. CurrentRating = {CurrentRating}");
#endif

            if (CurrentRating == Stars.Length)
            {
                Debug.Log("[Rating] Requesting review flow...");
                _reviewSystem.RequestReview();
            }
            else
            {
                Debug.Log($"[Rating] Sending feedback with rating = {CurrentRating}");
                _feedbackSystem.SendFeedback(CurrentRating);
            }
            
            DB.Play.IsVoteRating = true;
            OnConfirm?.Invoke();
            
        }
        
        #endregion
}

