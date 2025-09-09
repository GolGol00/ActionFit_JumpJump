using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "TalkInteractionConfig", menuName = "Game/Talk Interaction Config")]
public class TalkInteractionConfig : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
        public Sprite sprite;
        public UnityEngine.Localization.LocalizedString localizedText;
    }

    public Entry[] entries;

    public int Count => entries?.Length ?? 0;

    public bool TryGetEntry(int index, out Entry entry)
    {
        if (entries != null && index >= 0 && index < entries.Length)
        {
            entry = entries[index];
            return true;
        }

        entry = default;
        return false;
    }
}