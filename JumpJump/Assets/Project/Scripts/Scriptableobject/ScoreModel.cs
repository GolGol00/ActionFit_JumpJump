using UnityEngine;
using System;
using GooglePlayGames;
using Scripts.Core.Data;

[CreateAssetMenu(fileName = "ScoreModel", menuName = "Game/ScoreModel")]
public class ScoreModel : ScriptableObject
{
    [SerializeField] private int _finalScore;

    public event Action<ScoreModel> OnChanged;
    public event Action<int> OnAdded; 

    public int FinalScore
    {
        get => _finalScore;
        set
        {
            if (_finalScore == value) return;
            _finalScore = value;
            DB.Play.SetRecord(DB.Play.LoginID,_finalScore);
            JJGameManager.Instance.SetScore(_finalScore);
            OnChanged?.Invoke(this);
        }
    }

    public void ResetScore() => FinalScore = 0;
    public void Add(int delta)
    {
        FinalScore = Mathf.Max(0, FinalScore + delta);
        OnAdded?.Invoke(delta); 
    }
}