using System;

using System.Globalization;

public sealed class ScoreViewModel : ViewModelBase
{
    private ScoreModel _model;  
    public event Action OnViewDataChanged;
    public event Action<int> OnScoreAdded; 

    public override void Initialize()
    {
    }

    public override void CleanUp()
    {
        if (_model != null)
        {
            
            _model.OnChanged -= HandleModelChanged;
            _model.OnAdded   -= HandleModelAdded;
        }
    }

    public void SetModel(ScoreModel model)
    {
        if (_model == model) return;

        if (_model != null)
        {
            _model.OnChanged -= HandleModelChanged;
            _model.OnAdded   -= HandleModelAdded;
        }

        _model = model;

        if (_model != null)
        {
            _model.OnChanged += HandleModelChanged;
            _model.OnAdded   += HandleModelAdded;
        }

        OnViewDataChanged?.Invoke();
    }

    private void HandleModelChanged(ScoreModel _) => OnViewDataChanged?.Invoke();
    private void HandleModelAdded(int delta) => OnScoreAdded?.Invoke(delta);

    public string FinalScoreText =>
        _model == null ? "Score : 0"
            : $"{_model.FinalScore.ToString("N0", CultureInfo.InvariantCulture)}";

    public void AddScore(int delta) => _model?.Add(delta);

    public void ResetScore()
    {
        _model?.ResetScore();
    }
    public int  GetScore()            => _model?.FinalScore ?? 0;
}