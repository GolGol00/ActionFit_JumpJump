using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UserInterface.UIModule.Extensions;

/// <summary>
/// 전역 로딩 상태 관리 시스템
/// </summary>
public class LoadingManager : MonoBehaviour
{
    #region Singleton
    
    private static LoadingManager _instance;
    
    public static LoadingManager Instance
    {
        get
        {
            if (_instance != null) return _instance;
            GameObject go = new GameObject("LoadingManager");
            _instance = go.AddComponent<LoadingManager>();
            DontDestroyOnLoad(go);
            return _instance;
        }
    }
    
    #endregion
    [Header("Resource")]
    [SerializeField] private Sprite sprite;
    
    [Header("로딩 표시 설정")]
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private float fadeOutDuration = 0.3f;
    [SerializeField] private bool useTimeout = true;
    [SerializeField] private float timeoutDuration = 10f; // 최대 로딩 시간
    
    private GameObject _loadingIndicator;
    private CanvasGroup _indicatorCanvasGroup;
    private int _activeLoadingOperations = 0;
    private readonly Dictionary<string, (DateTime startTime, bool hasTimeout)> _activeOperations = new();
    private bool _isIndicatorVisible = false;
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
        DontDestroyOnLoad(gameObject);
        InitializeLoadingIndicator();
    }
    
    private void InitializeLoadingIndicator()
    {
        if (_loadingIndicator == null)
        {
            _loadingIndicator = new GameObject("LoadingIndicator");
            _loadingIndicator.transform.SetParent(transform);
            
            var canvas = _loadingIndicator.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;
            
            var canvasScaler = _loadingIndicator.AddComponent<CanvasScaler>();
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            
            var panel = new GameObject("Panel");
            panel.transform.SetParent(_loadingIndicator.transform);
            
            var panelRect = panel.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.sizeDelta = Vector2.zero;
            
            var image = panel.AddComponent<Image>();
            image.color = new Color(0, 0, 0, 0.5f);
            
            var spinner = new GameObject("Spinner");
            spinner.transform.SetParent(panel.transform);
        
            var spinnerRect = spinner.AddComponent<RectTransform>();
            spinnerRect.sizeDelta = new Vector2(100, 100);
            spinnerRect.anchoredPosition = Vector2.zero;
            spinnerRect.anchorMin = new Vector2(0.5f, 0.5f);
            spinnerRect.anchorMax = new Vector2(0.5f, 0.5f);
            var spinnerImage = spinner.AddComponent<Image>();
            spinnerImage.sprite = sprite;
            spinner.AddComponent<SpinnerRotator>();
        }
        
        _indicatorCanvasGroup = _loadingIndicator.GetComponent<CanvasGroup>();
        if (_indicatorCanvasGroup == null) _indicatorCanvasGroup = _loadingIndicator.AddComponent<CanvasGroup>();
        _indicatorCanvasGroup.alpha = 0;
        _loadingIndicator.SetActive(false);
    }
    
    public void OnEnable()
    {
        if (useTimeout) CheckTimeouts().Forget();
    }
    
    private async UniTaskVoid CheckTimeouts()
    {
        while (this != null && gameObject != null && gameObject.activeInHierarchy)
        {
            var keysToRemove = new List<string>();
            
            foreach (var operation in _activeOperations)
            {
                if (!operation.Value.hasTimeout || !((DateTime.Now - operation.Value.startTime).TotalSeconds > timeoutDuration)) continue;
                Debug.LogWarning($"Loading operation '{operation.Key}' timed out after {timeoutDuration}s");
                keysToRemove.Add(operation.Key);
            }
            
            foreach (var key in keysToRemove)
            {
                _activeOperations.Remove(key);
                DecrementLoadingCount();
            }
            
            await UniTask.Delay(1000);
        }
    }
    
    /// <summary>
    /// 로딩 작업 시작
    /// </summary>
    /// <param name="operationId">작업 식별자 (선택)</param>
    /// <param name="useTimeout">타임아웃 적용 여부</param>
    public void StartLoading(string operationId = null, bool useTimeout = true)
    {
        string id = string.IsNullOrEmpty(operationId) ? Guid.NewGuid().ToString() : operationId;
        _activeOperations[id] = (DateTime.Now, useTimeout && this.useTimeout);
        IncrementLoadingCount();
    }
    
    /// <summary>
    /// 로딩 작업 종료
    /// </summary>
    /// <param name="operationId">작업 식별자</param>
    public void FinishLoading(string operationId = null)
    {
        if (string.IsNullOrEmpty(operationId))
        {
            DecrementLoadingCount();
            return;
        }
        
        if (_activeOperations.ContainsKey(operationId))
        {
            _activeOperations.Remove(operationId);
            DecrementLoadingCount();
        }
    }
    
    private void IncrementLoadingCount()
    {
        _activeLoadingOperations++;
        UpdateLoadingIndicator();
    }
    
    private void DecrementLoadingCount()
    {
        _activeLoadingOperations = Mathf.Max(0, _activeLoadingOperations - 1);
        UpdateLoadingIndicator();
    }
    
    private void UpdateLoadingIndicator()
    {
        bool shouldShow = _activeLoadingOperations > 0;
        
        if (shouldShow == _isIndicatorVisible)
            return;
        
        _isIndicatorVisible = shouldShow;
        
        if (shouldShow)
        {
            ShowLoadingIndicator();
        }
        else
        {
            HideLoadingIndicator();
        }
    }
    
    private void ShowLoadingIndicator()
    {
        _loadingIndicator.SetActive(true);
        _indicatorCanvasGroup.DOKill();
        _indicatorCanvasGroup.DOFade(1f, fadeInDuration);
    }
    
    private void HideLoadingIndicator()
    {
        _indicatorCanvasGroup.DOKill();
        _indicatorCanvasGroup.DOFade(0f, fadeOutDuration)
            .OnComplete(() => {
                if (_activeLoadingOperations <= 0) // 다시 확인
                    _loadingIndicator.SetActive(false);
            });
    }
    
    /// <summary>
    /// 모든 로딩 작업 강제 완료
    /// </summary>
    public void ClearAllLoadingOperations()
    {
        _activeOperations.Clear();
        _activeLoadingOperations = 0;
        UpdateLoadingIndicator();
    }
    
    private void OnDestroy()
    {
        _instance = null;
    }
}