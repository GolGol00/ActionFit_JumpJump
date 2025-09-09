using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LeaderBoard : MonoBehaviour
{
    private LeaderBoardElements[] _topSlots;

    public void UpdateTop10(List<LeaderBoardData> dataList)
    {
        _topSlots ??= GetComponentsInChildren<LeaderBoardElements>(true);
        LeaderBoardElements[] foreignSlots = _topSlots.Where(slot => slot.Type == LeaderBoardElements.ElementType.Foreign).ToArray();
        
        for (var i = 0; i < foreignSlots.Length; i++)
        {
            LeaderBoardElements slot = foreignSlots[i];
            slot.gameObject.SetActive(false);
        }
        
        if (dataList == null || dataList.Count == 0) return;
        
        int maxCount = Mathf.Min(dataList.Count, foreignSlots.Length);
        
        for (int i = 0; i < maxCount; i++)
        {
            LeaderBoardElements element = foreignSlots[i];
            element.SetData(dataList[i]);
        }
    }

    public void UpdateMyRank(LeaderBoardData data)
    {
        _topSlots ??= GetComponentsInChildren<LeaderBoardElements>(true);
        LeaderBoardElements[] mySlots = _topSlots.Where(slot => slot.Type == LeaderBoardElements.ElementType.My).ToArray();
        
        for (var i = 0; i < mySlots.Length; i++)
        {
            LeaderBoardElements slot = mySlots[i];
            if (data.UserName != null) slot.SetData(data);
            else slot.gameObject.SetActive(false);
        }
    }
}