using UnityEngine;
using TMPro;
using DG.Tweening;


public class FloatingTextScore : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private CanvasGroup canvasGroup;

    
    [Range(0f, 1f)] public float followLerp = 1f;

    private RectTransform _rect;
    private Tween _moveTween, _fadeTween;
    private System.Action _onFinished;

    private bool _following;
    private Transform _followTarget;
    private Canvas _canvas;
    private RectTransform _followSpace;
    private Vector3 _worldOffset;
    private float _yOffset;

    private void Awake()
    {
        _rect = (RectTransform)transform;
        if (!label) label = GetComponentInChildren<TextMeshProUGUI>(true);
        if (!canvasGroup)
        {
            canvasGroup = GetComponent<UnityEngine.CanvasGroup>();
            if (!canvasGroup) canvasGroup = gameObject.AddComponent<UnityEngine.CanvasGroup>();
        }
    }

    private void OnValidate()
    {
        if (!label) label = GetComponentInChildren<TextMeshProUGUI>(true);
        if (!canvasGroup)
        {
            canvasGroup = GetComponent<UnityEngine.CanvasGroup>();
            if (!canvasGroup) canvasGroup = gameObject.AddComponent<UnityEngine.CanvasGroup>();
        }
    }

    private void OnDisable()
    {
        _moveTween?.Kill();
        _fadeTween?.Kill();
        _following = false;
    }

    public void Play(string text, Vector2 anchoredStart, float upDistance, float duration,
        System.Action onFinished = null, bool isWorldSpaceCanvas = false)
    {
        if (!label || !canvasGroup) { Debug.LogError("[FloatingTextScore] label/canvasGroup missing", this); return; }

        _onFinished = onFinished;
        gameObject.SetActive(true);

        label.text = text;
        canvasGroup.alpha = 1f;

        _moveTween?.Kill();
        _fadeTween?.Kill();

        if (!isWorldSpaceCanvas)
        {
            _rect.anchoredPosition = anchoredStart;

            _moveTween = _rect.DOAnchorPos(anchoredStart + new Vector2(0f, upDistance), duration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(UpdateType.Late, true)  
                .SetLink(gameObject);

            _fadeTween = canvasGroup.DOFade(0f, duration * 0.9f)
                .SetEase(Ease.InQuad)
                .SetUpdate(UpdateType.Late, true)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    gameObject.SetActive(false);
                    _onFinished?.Invoke();
                });
        }
        else
        {
            var parent = _rect.parent as RectTransform;
            Vector3 worldStart = parent ? parent.TransformPoint(new Vector3(anchoredStart.x, anchoredStart.y, 0f)) : (Vector3)anchoredStart;
            transform.position = worldStart;

            _moveTween = transform.DOMove(worldStart + new Vector3(0, upDistance * 0.01f, 0), duration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(UpdateType.Late, true)
                .SetLink(gameObject);

            _fadeTween = canvasGroup.DOFade(0f, duration * 0.9f)
                .SetEase(Ease.InQuad)
                .SetUpdate(UpdateType.Late, true)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    gameObject.SetActive(false);
                    _onFinished?.Invoke();
                });
        }
    }

    // ★ 플레이어를 따라가며 위로 떠오르는 방식 (요청사항)
    public void PlayFollow(
        string text,
        Transform followTarget,
        Canvas canvas,
        RectTransform followSpace,   // 보통 floatingRoot
        Vector3 worldOffset,         // 머리 위 오프셋(m)
        float upDistancePx,
        float duration,
        System.Action onFinished = null,
        Ease moveEase = Ease.OutQuad,
        Ease fadeEase = Ease.InQuad)
    {
        if (!label || !canvasGroup) { Debug.LogError("[FloatingTextScore] label/canvasGroup missing", this); return; }
        if (!followTarget || !followSpace || !canvas) { Debug.LogWarning("[FloatingTextScore] follow args missing", this); return; }

        if (canvas.renderMode != RenderMode.ScreenSpaceOverlay && canvas.worldCamera == null)
            canvas.worldCamera = Camera.main;

        _followTarget = followTarget;
        _canvas       = canvas;
        _followSpace  = followSpace;
        _worldOffset  = worldOffset;
        _yOffset      = 0f;
        _onFinished   = onFinished;
        _following    = true;

        gameObject.SetActive(true);
        label.text = text;
        canvasGroup.alpha = 1f;

        _moveTween?.Kill();
        _fadeTween?.Kill();

        ForceUpdateFollowPosition();

        _moveTween = DOTween.To(() => _yOffset, v => _yOffset = v, upDistancePx, duration)
            .SetEase(moveEase)
            .SetUpdate(UpdateType.Late, true)
            .SetLink(gameObject);

        _fadeTween = canvasGroup.DOFade(0f, duration * 0.9f)
            .SetEase(fadeEase)
            .SetUpdate(UpdateType.Late, true)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                _following = false;
                gameObject.SetActive(false);
                _onFinished?.Invoke();
            });
    }

    private void LateUpdate()
    {
        if (_following)
            UpdateFollowPosition();
    }

    private void ForceUpdateFollowPosition()
    {
        if (!_followTarget || !_followSpace || !_canvas) return;

        var baseAnch = UiCoordUtil.WorldToAnchoredIn(_followSpace, _followTarget.position + _worldOffset, _canvas);
        var clamped = ClampAnchoredPositionToRect(baseAnch + new Vector2(0f, _yOffset), _followSpace);
        _rect.anchoredPosition = clamped;
    }

    private void UpdateFollowPosition()
    {
        if (!_followTarget || !_followSpace || !_canvas) return;

        var baseAnch = UiCoordUtil.WorldToAnchoredIn(_followSpace, _followTarget.position + _worldOffset, _canvas);
        var target   = baseAnch + new Vector2(0f, _yOffset);

        target = ClampAnchoredPositionToRect(target, _followSpace);

        if (followLerp >= 0.999f)
            _rect.anchoredPosition = target;
        else
            _rect.anchoredPosition = Vector2.Lerp(_rect.anchoredPosition, target, followLerp);
    }
    
    private Vector2 ClampAnchoredPositionToRect(Vector2 pos, RectTransform rect)
    {
        Vector2 size = rect.rect.size;
        Vector2 halfSize = size * 0.5f;

        float x = Mathf.Clamp(pos.x, -halfSize.x + 20f, halfSize.x - 20f); 
        float y = Mathf.Clamp(pos.y, -halfSize.y + 20f, halfSize.y - 20f);

        return new Vector2(x, y);
    }
    
    public void PlayAtScreenCenter(
        string text,
        Canvas canvas,
        float upDistancePx,
        float duration,
        System.Action onFinished = null,
        Ease moveEase = Ease.OutQuad,
        Ease fadeEase = Ease.InQuad)
    {
        if (!label || !canvasGroup) { Debug.LogError("[FloatingTextScore] label/canvasGroup missing", this); return; }
        if (!canvas) { Debug.LogWarning("[FloatingTextScore] canvas missing", this); return; }

        _onFinished = onFinished;
        gameObject.SetActive(true);
        label.text = text;
        canvasGroup.alpha = 1f;

        _moveTween?.Kill();
        _fadeTween?.Kill();

        var parent = _rect.parent as RectTransform;
        _rect.anchoredPosition = Vector2.zero;

        _moveTween = _rect.DOAnchorPos(Vector2.up * upDistancePx, duration)
            .SetEase(moveEase)
            .SetUpdate(UpdateType.Late, true)
            .SetLink(gameObject);

        _fadeTween = canvasGroup.DOFade(0f, duration * 0.9f)
            .SetEase(fadeEase)
            .SetUpdate(UpdateType.Late, true)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
                _onFinished?.Invoke();
            });
    }
}
