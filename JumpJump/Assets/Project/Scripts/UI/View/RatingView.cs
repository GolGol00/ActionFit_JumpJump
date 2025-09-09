using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ProjectCore.Monetize;
using ProjectCore.Preference;
using Scripts.Core.Data;
using Scripts.Core.Data.Define;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class RatingView : UI<RatingViewModel>
{
    [SerializeField] private TextMeshProUGUI changeStarTextValue;
    
    [SerializeField] private RatingStar[] stars;
    public override UniTask<bool> Initialize()
    {
        OnViewHidden += ShowOverView;
        ViewModel.Stars = stars;
        return base.Initialize();
    }

    protected override void BindViewModel()
    {
        ViewModel.OnConfirm += ShowOverView;
        ViewModel.OnChangeRating += UpdateBtn;
        UpdateBtn();
    }

    
    private void UpdateBtn()
    {
        changeStarTextValue.text = ViewModel.UpdateBtnText();
    }
    
    public void NotRateExitBtn()
    {
        OnCloseWithoutVote();
        Close();
    }

    private async void ShowOverView()
    {
        GameOverView view = await UINavigation.Instance.GetView<GameOverView>();
        await view.ShowAsync();
    }

    private async void Close() => await CloseAsync();

    public void OnVote()
    {
        Debug.Log("[Rating] Vote button clicked!");
        ViewModel.ConfirmReview();
    }

    protected override void OnDisable()
    {
        ViewModel.OnConfirm -= ShowOverView;
        ViewModel.OnChangeRating -= UpdateBtn;
        OnViewHidden -= ShowOverView;
        base.OnDisable();
    }
    
    public void OnCloseWithoutVote()
    {
        DB.Play.LastRatingCloseDate = DateTime.UtcNow.Date;
        DB.Play.NextRatingPromptDate = DateTime.UtcNow.Date.AddDays(2);
        Prefs.MarkForSave(GameData.SaveDataName);
    }
}