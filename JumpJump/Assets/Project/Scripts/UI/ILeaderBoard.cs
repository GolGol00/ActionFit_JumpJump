using System;
using System.Collections.Generic;

public interface ILeaderBoard
{
    event Action<List<LeaderBoardData>, LeaderBoardData> OnCreateLeaderboard;
    void LoadLeaderboardData();
}