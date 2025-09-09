using System;
using System.Collections.Generic;
using ProjectCore.Preference;
using Scripts.Core.Data.Define;
using UnityEngine;

namespace Scripts.Core.Data.Entities
{
    [Serializable]
    public class PlayData : PreferenceObjectBase
    {
        public PlayData() : base(GameData.PlayData) { }
        
        
        
        [SerializeField] private Dictionary<string, long> idRecordScores = new();
        public Dictionary<string, long> IdRecordScores
        {
            get => idRecordScores;
            set
            {
                idRecordScores = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }

        public long GetRecord(string leaderboardId)
        {
            return idRecordScores.TryGetValue(leaderboardId, out var score) ? score : 0;
        }

        public bool SetRecord(string leaderboardId, long newScore)
        {
            if (idRecordScores.TryGetValue(leaderboardId, out var oldScore))
            {
                if (newScore <= oldScore) return false;
            }

            idRecordScores[leaderboardId] = newScore;
            Prefs.MarkForSave(GameData.SaveDataName);
            return true;
        }
        [SerializeField] private string loginID;

        public string LoginID
        {
            get => string.IsNullOrEmpty(loginID) ? "DefaultUser" : loginID;
            set
            {
                loginID = string.IsNullOrEmpty(value) ? "DefaultUser" : value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }
        
        [SerializeField] private bool isVoteRating;

        public bool IsVoteRating
        {
            get => isVoteRating;
            set
            {
                isVoteRating = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }

        [SerializeField] private long voteView;

        public long VoteView
        {
            get => voteView;
            set
            {
                voteView = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }
        
        [SerializeField] private bool newbeeTutorial = true ;

        public bool IsNewBee
        {
            get => newbeeTutorial;
            set
            {
                newbeeTutorial = value;
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }

        [SerializeField] private string nextRatingPromptDate = string.Empty;

        public DateTime NextRatingPromptDate
        {
            get => string.IsNullOrEmpty(nextRatingPromptDate)
                ? DateTime.MinValue
                : DateTime.ParseExact(nextRatingPromptDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            set
            {
                nextRatingPromptDate = value.ToString("yyyy-MM-dd");
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }
        [SerializeField] private string lastRatingCloseDate = string.Empty;

        public DateTime LastRatingCloseDate
        {
            get => string.IsNullOrEmpty(lastRatingCloseDate)
                ? DateTime.MinValue
                : DateTime.ParseExact(lastRatingCloseDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            set
            {
                lastRatingCloseDate = value.ToString("yyyy-MM-dd");
                Prefs.MarkForSave(GameData.SaveDataName);
            }
        }
        
        #region App Start

        [SerializeField] private string appStartDate = string.Empty;

        public DateTime AppStartDateTime
        {
            get => string.IsNullOrEmpty(appStartDate) ? DateTime.UtcNow.Date : DateTime.ParseExact(appStartDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            set => appStartDate = value.ToString("yyyy-MM-dd");
        } 
        
        // [SerializeField] private long appVotelaterCount = 0;
        //
        // public long AppVotelaterCount
        // {
        //     get => appVotelaterCount;
        //     set
        //     {
        //         appVotelaterCount ++;
        //         Prefs.MarkForSave(GameData.SaveDataName);
        //     }
        // }
        public void StartApp()
        {
            if (!string.IsNullOrEmpty(appStartDate)) return;
            AppStartDateTime = DateTime.UtcNow.Date;
            Prefs.MarkForSave(GameData.SaveDataName);
        }

        public bool IsAppStarted(int day)
        {
            if (string.IsNullOrEmpty(appStartDate))
            {
                StartApp();
                return false;
            }
            DateTime startDate = AppStartDateTime;
            DateTime currentDate = DateTime.UtcNow.Date;
            TimeSpan difference = currentDate - startDate;
            int elapsedDays = (int)difference.TotalDays;
            return elapsedDays >= day;
        }

        #endregion
    }
}