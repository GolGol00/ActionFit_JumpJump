using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Scripts.Core.Data;
using UnityEngine;
using UnityEngine.EventSystems;

public class SafeArea : MonoBehaviour
{
    #region Options
    [Header("Banner Settings")]
    [SerializeField] private float androidBannerHeight = 250f;
    [SerializeField] private float iosBannerHeight = 100f;
#if UNITY_EDITOR
    private enum PlatformSimulation { Android, iOS }
    [SerializeField] private PlatformSimulation editorPlatformSimulation = PlatformSimulation.Android;
#endif
    
    [Header("Safe Area Settings")]
    [SerializeField] private RectTransform[] safePanels;
    [SerializeField] private bool conformX = true;
    [SerializeField] private bool conformY = true;
    
    [Header("Animation Settings")]
    [SerializeField] private float animationDuration = 0.3f;
    [SerializeField] private Ease animationEase = Ease.OutQuad;
    [SerializeField] private bool animateChanges = true;
    
    #endregion

    #region Fields

    public static SafeArea Instance { get; private set; }
    private static readonly List<RectTransform> RegisteredTransforms = new();
    private static Rect _lastSafeArea = new(0, 0, 0, 0);
    private static Vector2Int _lastScreenSize = new(0, 0);
    private bool _isAnimating;
    private CancellationTokenSource _validationCts;
    [SerializeField] private EventSystem eventSystem;

    #if UNITY_EDITOR
    private RectTransform _simulatedAreaVisual;
    #endif
    #endregion

    #region Initialize
    private void Awake()
    {
        Instance = this;
        if (safePanels is { Length: > 0 })
        {
            RegisteredTransforms.AddRange(safePanels);
        }
        _validationCts = new CancellationTokenSource();
    }
    
    private async void OnEnable()
    {
        if (_validationCts != null)
        {
            _validationCts.Cancel();
            _validationCts.Dispose();
        }

        _validationCts = new CancellationTokenSource();
        await UniTask.Delay(1000);
        StartResolutionValidation(_validationCts.Token).Forget();
    }
    
    private void OnDisable()
    {
        if (_validationCts == null) return;
        _validationCts.Cancel();
        _validationCts.Dispose();
        _validationCts = null;
    }
    
    private void OnDestroy()
    {
        if (_validationCts == null) return;
        _validationCts.Cancel();
        _validationCts.Dispose();
        _validationCts = null;
        Instance = null;
    }

    private async UniTaskVoid StartResolutionValidation(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested && gameObject != null && gameObject.activeInHierarchy)
            {
                Rect currentSafeArea = Screen.safeArea;
                if (currentSafeArea != _lastSafeArea || Screen.width != _lastScreenSize.x || Screen.height != _lastScreenSize.y)
                {
                    ApplySafeArea();
                }
                await UniTask.Delay(500, cancellationToken: cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // 취소 처리 - 무시
        }
        catch (Exception ex)
        {
            Debug.LogError($"Resolution validation error: {ex.Message}");
        }
    }
    #endregion

    #region Private Functions

    private void ApplySafeArea()
    {
        if (_isAnimating) return;
        eventSystem.enabled = false;
        Debug.Log("Safe Area Applying");
        Rect safeArea = Screen.safeArea;
        
        _lastSafeArea = safeArea;
        _lastScreenSize.x = Screen.width;
        _lastScreenSize.y = Screen.height;

        if (!conformX)
        {
            safeArea.x = 0;
            safeArea.width = Screen.width;
        }

        if (!conformY)
        {
            safeArea.y = 0;
            safeArea.height = Screen.height;
        }
        
        if (Screen.width <= 0 || Screen.height <= 0) return;
        
        if (!DB.IAP.AdRemove)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            float bannerHeight = androidBannerHeight;
#elif UNITY_IOS && !UNITY_EDITOR
            float bannerHeight = iosBannerHeight;
#elif UNITY_EDITOR
            float bannerHeight = editorPlatformSimulation == PlatformSimulation.Android ? androidBannerHeight : iosBannerHeight;
#endif
            safeArea.y += bannerHeight;
            safeArea.height -= bannerHeight;
        }
        
        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;
        
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;
        
        if (float.IsNaN(anchorMin.x) || float.IsNaN(anchorMin.y) || float.IsNaN(anchorMax.x) || float.IsNaN(anchorMax.y)) return;
        
        if (anchorMin.x < 0 || anchorMin.y < 0 || anchorMax.x < 0 || anchorMax.y < 0) return;
        
        UpdateSafeAreaRectTransforms(anchorMin, anchorMax);
    }
    
    private void UpdateSafeAreaRectTransforms(Vector2 anchorMin, Vector2 anchorMax)
    {
        for (int i = 0; i < RegisteredTransforms.Count; i++)
        {
            if (RegisteredTransforms[i] != null)
            {
                if (animateChanges) AnimateRectTransform(RegisteredTransforms[i], anchorMin, anchorMax);
                else SetRectTransformAnchors(RegisteredTransforms[i], anchorMin, anchorMax);
            }
            else
            {
                RegisteredTransforms.RemoveAt(i);
                i--;
            }
        }
        eventSystem.enabled = true;
    }
    
    private void SetRectTransformAnchors(RectTransform rectTransform, Vector2 anchorMin, Vector2 anchorMax)
    {
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
    }
    
    private void AnimateRectTransform(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
    {
        _isAnimating = true;
        DOTween.Kill(rect);
        Vector2 startAnchorMin = rect.anchorMin;
        Vector2 startAnchorMax = rect.anchorMax;
        Sequence sequence = DOTween.Sequence();
        sequence.Append(DOTween.To(() => startAnchorMin, x => rect.anchorMin = x, anchorMin, animationDuration).SetEase(animationEase));
        sequence.Join(DOTween.To(() => startAnchorMax, x => rect.anchorMax = x, anchorMax, animationDuration).SetEase(animationEase));
        sequence.OnComplete(() =>
        {
            _isAnimating = false;
        });
    }
    
    #endregion

    #region PUBLIC FUNCTIONS

    /// <summary>
    /// 배너 표시 상태가 변경되었을 때 호출합니다.
    /// </summary>
    public static void SetBannerVisibility()
    {
        Instance?.ApplySafeArea();
    }

    /// <summary>
    ///  메뉴얼 Safe Area 등록 및 실행
    /// </summary>
    /// <param name="addSafeArea"></param>
    public static void AddSafeArea(RectTransform addSafeArea)
    {
        if (addSafeArea == null || Instance == null) return;
        RegisteredTransforms.Add(addSafeArea);
        Instance?.ApplySafeArea();
    }

    #endregion
}