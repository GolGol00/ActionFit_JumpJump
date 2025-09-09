using System.Collections.Generic;
using UnityEngine;

public enum SkinName
{
     WaterDog = 0,
     Elephant,
     Cat,
     Mouse,
     PolarBear,
     Turtle
}

[CreateAssetMenu(fileName = "PlayerSkinConfig", menuName = "Game/PlayerSkinConfig")]
public class PlayerSkinConfig : ScriptableObject
{
    [System.Serializable]
    public struct Entry
    {
       public SkinName skinName;
       public RuntimeAnimatorController runtimeanimator;
       public Avatar avatar;
       public GameObject prefab;
    }

    public Entry[] entries;

    private Dictionary<SkinName, Entry> _map;

    public bool TryGet(SkinName name, out Entry e)
    {
        if (_map == null)
        {
            _map = new Dictionary<SkinName, Entry>();
            foreach (var it in entries) _map[it.skinName] = it;
        }
        return _map.TryGetValue(name, out e);
    }
    
}
