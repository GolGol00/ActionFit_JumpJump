using TMPro;
using UnityEngine;

public sealed class ScoreView : UI<ScoreViewModel>
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [Header("Model Asset ()")]
    [SerializeField] private ScoreModel scoreModelAsset;
    
    [SerializeField] private bool instantiateRuntimeModel = true;

    [Header("Floating Score Settings")]
    [SerializeField] private Canvas canvas;                 // 이 View가 속한 Canvas
    [SerializeField] private Transform playerHead;          // 플레이어 머리(또는 중앙) Transform
    [SerializeField] private FloatingTextScore floatingPrefab;
    [SerializeField] private float floatUpDistance = 80f;   // UI px 단위(캔버스 로컬 좌표)
    [SerializeField] private float floatDuration = 1.0f;  
    
    
    public UnityEngine.Localization.LocalizedString localizedText;
    
    [SerializeField] private RectTransform floatingRoot;
    [SerializeField] private Vector3 worldHeadOffset = new Vector3(0, 0.3f, 0); 
    
    private ScoreModel _runtimeModel;
    private FloatTextPool _pool;
    protected override void BindViewModel()
    {
        if (instantiateRuntimeModel)
        {
            if (scoreModelAsset != null)
            {
                _runtimeModel = Instantiate(scoreModelAsset);
                _runtimeModel.name = scoreModelAsset.name + " (Runtime)";
            }
            else
            {
                _runtimeModel = ScriptableObject.CreateInstance<ScoreModel>();
                _runtimeModel.name = "ScoreModel (Runtime)";
            }
        }

        ViewModel.SetModel(_runtimeModel);
        ViewModel.OnViewDataChanged += Refresh;
        
        
        //ViewModel.OnScoreAdded += HandleScoreAdded;
        ViewModel.OnScoreAdded += HandleScoreAdded;

        if (!canvas) canvas = GetComponentInParent<Canvas>();
        if (!floatingRoot) floatingRoot = canvas.transform as RectTransform;
        _pool = new FloatTextPool(floatingPrefab, canvas.transform);
        Refresh();
        
    }

    private void OnDestroy()
    {
        if (ViewModel != null)
        {
            ViewModel.OnViewDataChanged -= Refresh;
            ViewModel.OnScoreAdded      -= HandleScoreAdded;
            ViewModel.CleanUp();
        }
    }

    
    private void Refresh()
    {
        if (scoreText != null)
            scoreText.text = localizedText.GetLocalizedString() + " : " + ViewModel.FinalScoreText;
    }
    private void HandleScoreGain(int value)
    {
        floatingPrefab.PlayAtScreenCenter(
            text: $"+{value}",
            canvas: canvas,
            upDistancePx: 80f,
            duration: 1f
        );
    }
    private void HandleScoreAdded(int delta)
    {
        if (!playerHead || !floatingPrefab) return;

        if (!floatingRoot)
        {
            var myCanvas = GetComponentInParent<Canvas>();
            floatingRoot = myCanvas ? (RectTransform)myCanvas.transform : null;
        }
        var targetCanvas = floatingRoot ? floatingRoot.GetComponentInParent<Canvas>() : canvas;
        if (!targetCanvas) return;

        var item = _pool.Get();
        item.transform.SetParent(floatingRoot, false);  // 같은 좌표계로

        item.PlayFollow(
            $"+{delta}",
            playerHead,
            targetCanvas,
            floatingRoot,
            worldHeadOffset, 
            floatUpDistance,
            floatDuration,       
            () => _pool.Release(item)
        );
    }
    public void OnClick_Add100() => ViewModel.AddScore(100);
    public void OnClick_Reset()  => ViewModel.ResetScore();
    
    
    public async void Close() => await CloseAsync();
}