using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Cysharp.Threading.Tasks;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using Project.Scripts.LeaderBoard;
using ProjectCore.Monetize;
using Scripts.Core.Data;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.U2D;
using Random = UnityEngine.Random;

public class GameOverViewModel : ViewModelBase
{
    public string Current { get; private set; }
    private ILeaderBoard _leaderBoard;

    private bool _busy;
    public string HighestScore { get; private set; }

    public SpriteAtlas UserAtlas { get; set; }

    public override void Initialize()
    {
        Coworkflow.LeaderBoardService.SubmitScoreIfHigher();
        SetScore();
    }

    public List<LeaderBoardData> LoadLeaderBoard()
    {
        LeaderBoardService service = Coworkflow.LeaderBoardService;
        List<LeaderBoardData> d = service.CurrentLeaderBoardTop10Data;
        return d;
    }

    public LeaderBoardData LoadMyRank()
    {
        LeaderBoardService service = Coworkflow.LeaderBoardService;
        return service.CurrentLeaderBoardMyData;
    }

    private async void SetScore()
    {
        var socreview = await UINavigation.Instance.GetView<ScoreView>();
        Current =  socreview.ViewModel.GetScore().ToString();
    }

    /// <summary>
    /// 전면 광고 후 재시작
    /// </summary>
    public async UniTask RestartAsync(bool forceAd)
    {
        if (_busy) return;
        _busy = true;
        TimeController.PauseAllUpdates();

        try
        {
            if (!(Monetization.IsActivate && ADS.IsInitialize) || DB.IAP.AdRemove)
            {
                JJGameManager.Instance.ReStartGame();
                return;
            }

            await ShowInterstitialAsync(ignoreCondition: forceAd);
            JJGameManager.Instance.ReStartGame();
        }
        catch (Exception e)
        {
           
            Debug.LogError($"RestartAsync 예외 발생: {e}");
        }
        finally
        {
            _busy = false;
        }
    }

    /// 보상형 광고 시청 후 보상 지급 + 게임 재개
    public async UniTask ResumeByRewardAsync(Func<UniTask> onRewardGranted = null)
    {
        if (_busy) return;
        _busy = true;
        try
        {
            if (!(Monetization.IsActivate && ADS.IsInitialize) || DB.IAP.AdRemove)
            {
                if (onRewardGranted != null) await onRewardGranted();
                JJGameManager.Instance.ResumeGame();
                return;
            }

            bool rewarded = await ShowRewardVideoAsync();
            if (rewarded)
            {
                if (onRewardGranted != null) await onRewardGranted();
                JJGameManager.Instance.ResumeGame();
            }
        }
        finally { _busy = false; }
    }
    public async UniTask TryShowAdBreakAsync()
    {
        bool ok = await ShowInterstitialAsync(ignoreCondition: false);
        Debug.Log(ok ? "AdBreak 광고 노출 성공" : "AdBreak 조건 미달로 광고 미노출");
    }

    public override void CleanUp()
    {
        
    }
}
