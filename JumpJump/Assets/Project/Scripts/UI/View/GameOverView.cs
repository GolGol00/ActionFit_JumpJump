using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GooglePlayGames;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.U2D;
using UnityEngine.UI;

public class GameOverView : UI<GameOverViewModel>
{
    [SerializeField] private TMP_Text currentValue;
    [SerializeField] private SpriteAtlas avatarSprites; 
    [SerializeField] private GameObject _toggleResumeBtn;
    [SerializeField] private TMP_Text highestScore;

    [SerializeField] private GameObject leaderBoardObject;
    [SerializeField] private GameObject NonleaderBoardObject;
    private LeaderBoard leaderBoard;
    private bool _activeOneTime = true;

    public override UniTask<bool> Initialize()
    {
        ViewModel.UserAtlas = avatarSprites;
        leaderBoard = leaderBoardObject.GetComponent<LeaderBoard>();
        return base.Initialize();
    }

    protected override void BindViewModel()
    {
        currentValue.text = ViewModel.Current;
        highestScore.text = ViewModel.HighestScore;
        MyRankUpdate(ViewModel.LoadMyRank());
        UpdateLeaderboard(ViewModel.LoadLeaderBoard());
    }

    private void MyRankUpdate(LeaderBoardData obj)
    {
        leaderBoard.UpdateMyRank(obj);
        ForceUpdateLayout().Forget();
    }

    private void UpdateLeaderboard(List<LeaderBoardData> dataList)
    {
        leaderBoardObject.SetActive(true);
        leaderBoard.UpdateTop10(dataList);
        ForceUpdateLayout().Forget();
    }
    
    private async UniTask ForceUpdateLayout()
    {
        await UniTask.WaitForEndOfFrame();
        LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
        await UniTask.WaitForEndOfFrame();
        Canvas.ForceUpdateCanvases();
        await UniTask.WaitForEndOfFrame();
        LayoutRebuilder.ForceRebuildLayoutImmediate(transform as RectTransform);
    }

    public async void Restart(bool force = false)
    {
        JJGameManager.Instance._curRestartType = GameRestartType.Restart;
        if (_toggleResumeBtn.activeSelf == false)
        {
            ToggleResumeBtn();
        }
        await CloseAsync();
        await ViewModel.RestartAsync(forceAd: force);
    }

    public async void Resume()
    {
        SendResumeEvent();
        ToggleResumeBtn(false);
        await CloseAsync();
        await ViewModel.ResumeByRewardAsync(async () => { await UniTask.Yield(); });
    }
    public async void GoLobby()
    {
        await CloseAsync();
        var lobbyView =  await UINavigation.Instance.SafeGetView<LobbyView>();
        await lobbyView.ShowAsync();
    }

    public void ToggleResumeBtn(bool NoneUse = true)
    {
        _toggleResumeBtn.SetActive(NoneUse);
    }
    
    public async void ShareAsync()
    { 
        var socreview = await UINavigation.Instance.GetView<ScoreView>();
        int score = socreview.ViewModel.GetScore();
        await ShareService.ShareScoreTextAsync(score);
        string deepLink = "https://example.com/mygame"; 
        // 만약 이미지 공유가 필요하면:
        // var path = await ShareService.CaptureScreenshotAsync();
        // await ShareService.ShareImageAsync(path);
    }

    private void SendResumeEvent()
    {
#if SDK_INSTALLED_SINGULAR
        //Analysis.LogEvent(SingularSendEventNaming.RewardButtonjj, null, AnalysisType.Singular);
        Singular.SingularSDK.Event(SingularSendEventNaming.RewardButtonjj);
        Debug.Log($"[Singular] SendResume: {SingularSendEventNaming.RewardButtonjj}");
#endif
    }

    protected override void OnDisable()
    {
        base.OnDisable();
    }
}
