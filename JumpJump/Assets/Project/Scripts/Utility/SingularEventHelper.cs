using UnityEngine;
public static class SingularEventHelper
{
    private static int _lastSentScore = 0;

    public static string[] GetScoreAchievedEvents(int currentScore)
    {
        var events = new System.Collections.Generic.List<string>();

        // 30점 이상부터 이벤트 발생
        if (currentScore < 30) 
            return events.ToArray();

        // 30~100 : 10 단위
        for (int s = Mathf.Max(30, _lastSentScore + 1); s <= Mathf.Min(currentScore, 100); s++)
        {
            if (s % 10 == 0)
                events.Add(SingularSendEventNaming.ScoreAchievedPrefix + s);
        }

        // 101~500 : 50 단위
        for (int s = Mathf.Max(101, _lastSentScore + 1); s <= Mathf.Min(currentScore, 500); s++)
        {
            if (s % 50 == 0)
                events.Add(SingularSendEventNaming.ScoreAchievedPrefix + s);
        }

        // 501~1000 : 100 단위
        for (int s = Mathf.Max(501, _lastSentScore + 1); s <= Mathf.Min(currentScore, 1000); s++)
        {
            if (s % 100 == 0)
                events.Add(SingularSendEventNaming.ScoreAchievedPrefix + s);
        }

        // 1000 초과 → 기타
        if (_lastSentScore <= 1000 && currentScore > 1000)
        {
            events.Add(SingularSendEventNaming.ScoreAchievedPrefix + "other");
        }

        _lastSentScore = currentScore;
        return events.ToArray();
    }

    public static void Reset() => _lastSentScore = 0;
}