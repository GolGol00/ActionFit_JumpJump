using UnityEngine;

[CreateAssetMenu(fileName = "JumpTimingConfig", menuName = "Game/Jump Timing Config")]
public class JumpTimingConfig : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
        [Range(0,6)] public int _distance;   
        public float perfectTime;             // 완벽 착지 필요 시간
        public float tolerance;               // ± 오차 범위
    }

    public Entry[] entries;

    public bool TryGetTiming(int distance, out Entry entry)
    {
        foreach (var e in entries)
        {
            if (e._distance == distance)
            {
                entry = e;
                return true;
            }
        }
        entry = default;
        return false;
    }
}