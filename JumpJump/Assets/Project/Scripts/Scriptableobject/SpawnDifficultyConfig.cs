using UnityEngine;

[CreateAssetMenu(fileName = "SpawnDifficultyConfig", menuName = "Game/Spawn Difficulty Config")]
public class SpawnDifficultyConfig : ScriptableObject
{
    [System.Serializable]
    public class Bracket
    {
        public int minScore;
        public int maxScoreExclusive = 1000000;

        public Vector2Int allowedSize     = new Vector2Int(1, 5);
        public Vector2Int allowedDistance = new Vector2Int(1, 5);

        public float[] sizeProbs;
        public float[] distanceProbs;
    }

    public Bracket[] brackets;

    public Bracket GetBracket(int score)
    {
        if (brackets == null || brackets.Length == 0) return null;
        foreach (var b in brackets)
            if (score >= b.minScore && score < b.maxScoreExclusive) return b;
        return brackets[brackets.Length - 1];
    }
    public int RollSize(int score)     => RollIndex1To5(GetBracket(score)?.sizeProbs,     
        GetBracket(score)?.allowedSize     ?? new Vector2Int(1,5));
    public int RollDistance(int score) => RollIndex1To5(GetBracket(score)?.distanceProbs,
        GetBracket(score)?.allowedDistance ?? new Vector2Int(1,5));

    private int RollIndex1To5(float[] probs, Vector2Int allow)
    {
        if (probs == null || probs.Length < 5) return 1;

        float total = 0f;
        for (int i = 0; i < 5; i++)
        {
            int v = i + 1;
            bool allowed = (v >= allow.x && v <= allow.y);
            total += allowed ? Mathf.Clamp01(probs[i]) : 0f;
        }
        if (total <= 0f)
        {
            int minV = Mathf.Clamp(allow.x, 1, 5);
            int maxV = Mathf.Clamp(allow.y, 1, 5);
            if (minV > maxV) (minV, maxV) = (maxV, minV);
            return Random.Range(minV, maxV + 1);
        }

        float r = Random.value * total;
        float acc = 0f;
        for (int i = 0; i < 5; i++)
        {
            int v = i + 1;
            bool allowed = (v >= allow.x && v <= allow.y);
            float w = allowed ? Mathf.Clamp01(probs[i]) : 0f;
            acc += w;
            if (r <= acc) return v;
        }
        return allow.y;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (brackets == null) return;

        bool anyChanged = false;
        foreach (var b in brackets)
        {
            anyChanged |= Clamp01InPlace(b.sizeProbs);
            anyChanged |= Clamp01InPlace(b.distanceProbs);
        }
        if (anyChanged)
            UnityEditor.EditorUtility.SetDirty(this);
    }

    private bool Clamp01InPlace(float[] arr)
    {
        if (arr == null) return false;
        bool over1 = false;
        for (int i = 0; i < arr.Length; i++)
            if (arr[i] > 1.0001f) { over1 = true; break; }

        bool changed = false;
        for (int i = 0; i < arr.Length; i++)
        {
            float v = over1 ? Mathf.Clamp01(arr[i] / 100f) : Mathf.Clamp01(arr[i]);
            if (!Mathf.Approximately(v, arr[i]))
            {
                arr[i] = v; 
                changed = true;
            }
        }
        return changed;
    }
#endif
}

