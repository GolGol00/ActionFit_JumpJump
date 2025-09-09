using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderBoardElements : MonoBehaviour
{
    public enum ElementType { My, Foreign }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Image avatar; 
    [SerializeField] private TextMeshProUGUI rank;
    [SerializeField] private TextMeshProUGUI displayName;
    [SerializeField] private TextMeshProUGUI score;
    [SerializeField] private ElementType elementType = ElementType.Foreign;
    
    public ElementType Type => elementType;
    
    public string Name => displayName.text;
    
    public string Rank => rank.text;
    
    public void SetData(LeaderBoardData element)
    {
        avatar.sprite = element.UserSprite;
        rank.text = $"{element.UserRank}.";
        displayName.text = element.UserName;
        score.text = element.UserScore.ToString("N0");
        gameObject.SetActive(true);
    }

    private void OnDisable()
    {
        Clear();
    }

    public void Clear()
    {
        rank.text = "-";
        displayName.text = "-";
        score.text = "-";
    }
}
