using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using Scripts.Core.Data;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.U2D;
using Random = UnityEngine.Random;

namespace Project.Scripts.LeaderBoard
{
    public class LeaderBoardService
    {
        private event Action<List<LeaderBoardData>> OnLeaderboardLoaded;
        private event Action<LeaderBoardData> OnMyRankUpdate;
        private const string LeaderboardId = "CgkIoPWGtLkCEAIQAQ";
        private readonly SpriteAtlas _userAtlas;
        
        public List<LeaderBoardData> CurrentLeaderBoardTop10Data { get; private set; }
        public LeaderBoardData CurrentLeaderBoardMyData { get; private set; }
        
        public LeaderBoardService(SpriteAtlas userAtlas)
        {
            _userAtlas = userAtlas;
            OnLeaderboardLoaded += SetTop10Data;
            OnMyRankUpdate += SetMyData;
        }

        private void SetTop10Data(List<LeaderBoardData> obj) => CurrentLeaderBoardTop10Data = obj;
        private void SetMyData(LeaderBoardData obj) => CurrentLeaderBoardMyData = obj;
        public void SubmitScoreIfHigher()
        {
            long serverBestScore = 0;
            int localBestScore = 1;
            if (!string.IsNullOrEmpty(DB.Play.LoginID))  serverBestScore = DB.Play.GetRecord(DB.Play.LoginID);
            if (JJGameManager.Instance != null) localBestScore = JJGameManager.Instance.GetScore();
            if (!Coworkflow.IsAuthenticated)
            {
                List<LeaderBoardData> data = new List<LeaderBoardData>();
                LeaderBoardData defaultMyData = CreateData(1, "Me", serverBestScore);
                data.Add(defaultMyData);
                defaultMyData.UserScore = localBestScore;
                OnLeaderboardLoaded?.Invoke(data);
                OnMyRankUpdate?.Invoke(defaultMyData);
                return;
            }
            
            if (localBestScore > serverBestScore)
            {
                PlayGamesPlatform.Instance.ReportScore(localBestScore, LeaderboardId, success =>
                {
                    LoadLeaderboardDataAsync().Forget();
                });
            }
            else LoadLeaderboardDataAsync().Forget();
        }
        
        private async UniTaskVoid LoadLeaderboardDataAsync()
        {
            (List<LeaderBoardData> topScores, bool isStandalone) = await LoadTopScoresAsync();
            if (isStandalone)
            {
                Debug.Log($"Stand Alone: {topScores.Count} Data");
                OnMyRankUpdate?.Invoke(topScores[0]);
                OnLeaderboardLoaded?.Invoke(topScores);
                return;
            }
            List<LeaderBoardData> finalScores = await AddMyRankIfNeededAsync(topScores);
            OnLeaderboardLoaded?.Invoke(finalScores);
        }
        
        private async UniTask<(List<LeaderBoardData>, bool)> LoadTopScoresAsync()
        {
            UniTaskCompletionSource<(List<LeaderBoardData>, bool)> tcs = new UniTaskCompletionSource<(List<LeaderBoardData>, bool)>();
            PlayGamesPlatform.Instance.LoadScores(LeaderboardId, LeaderboardStart.TopScores, 10, LeaderboardCollection.Public, LeaderboardTimeSpan.AllTime, async data =>
            {
                Debug.Log($"TOP10 : {data.Scores.Length} Datas");
                if (data.Status != ResponseStatus.Success || data.Scores.Length == 0)
                {
                    List<LeaderBoardData> standAloneData = await CreateStandAloneData();
                    tcs.TrySetResult((standAloneData, true));
                    return;
                }
                
                string[] userIds = Array.ConvertAll(data.Scores, s => s.userID);
                PlayGamesPlatform.Instance.LoadUsers(userIds, async users =>
                {
                    Debug.Log($"TOP10 User: {users.Length} Datas");
                    List<LeaderBoardData> leaderBoardDatas = await CreateTop10Data(data, users);
                    tcs.TrySetResult((leaderBoardDatas, false));
                });
            });
            return await tcs.Task;
        }
        
        private async UniTask<List<LeaderBoardData>> CreateStandAloneData()
        {
            List<LeaderBoardData> result = new();
            string name = PlayGamesPlatform.Instance.localUser.userName;
            LeaderBoardData d = CreateData(1, string.IsNullOrEmpty(name) ? "Unknown Player" : name, DB.Play.GetRecord(name));
            result.Add(d);
            return result;
        }
        
        private async UniTask<List<LeaderBoardData>> CreateTop10Data(LeaderboardScoreData data, IUserProfile[] users)
        {
            List<LeaderBoardData> result = new();
            for (var i = 0; i < data.Scores.Length; i++)
            {
                var score = data.Scores[i];
                IUserProfile user = Array.Find(users, u => u.id == score.userID);
                string userName = user != null ? user.userName : "Unknown Player";
                LeaderBoardData d = CreateData(score.rank, userName, score.value);
                result.Add(d);
            }
            return result;
        }

        private async UniTask<List<LeaderBoardData>> AddMyRankIfNeededAsync(List<LeaderBoardData> topScores)
        {
            UniTaskCompletionSource<List<LeaderBoardData>> tcs = new UniTaskCompletionSource<List<LeaderBoardData>>();
            string currentUserName = PlayGamesPlatform.Instance.localUser.userName;
            bool alreadyInTop10 = topScores.Exists(x => x.UserName == currentUserName);
            if (alreadyInTop10)
            {
                LeaderBoardData d = topScores.FirstOrDefault(m => m.UserName == currentUserName);
                OnMyRankUpdate?.Invoke(d);
                tcs.TrySetResult(topScores);
                return await tcs.Task;
            }
            PlayGamesPlatform.Instance.LoadScores(LeaderboardId, LeaderboardStart.PlayerCentered, 1, LeaderboardCollection.Public, LeaderboardTimeSpan.AllTime, myData =>
            {
                if (myData.Status != ResponseStatus.Success || myData.Scores.Length <= 0)
                {
                    tcs.TrySetResult(topScores);
                    return;
                }
            
                IScore myScore = myData.Scores[0];
                var myRankData = CreateData(myScore.rank, currentUserName, myScore.value);
                OnMyRankUpdate?.Invoke(myRankData);
                tcs.TrySetResult(topScores);
            });
        
            return await tcs.Task;
        }

        private LeaderBoardData CreateData(int rank, string userName, long score)
        {
            string[] profileSprites = { "Cat", "Ele", "Mouse", "PolarBear", "Turtle", "WaterDog" };
            int index = Random.Range(0, profileSprites.Length);
            return new LeaderBoardData
            {
                UserRank = rank,
                UserName = userName,
                UserScore = score,
                UserSprite = _userAtlas.GetSprite($"{profileSprites[index]}")
            };
        }
    }
}