using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RatingStar : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Sprite[] starSprites;
    [SerializeField] private float animationDuration = 0.3f;
    [SerializeField] private float scaleMultiplier = 1.2f;
    [SerializeField] private float rotationAngle = 15f;
    
    [SerializeField]
    private Image _starImage;
    private Vector3 _originalScale;
    private Tween _currentTween;
    private int _starIndex;
    
    private readonly Color _disableColor = new(0.3f, 0.3f, 0.3f, 1f);
    private readonly Color _enableColor = new(1f, 1f, 1f, 1f);
    
    public event Action<int> OnStarSelected;

    private void Awake()
    {
        _originalScale = new Vector3(1, 1, 1);
    }

    private void OnEnable()
    {
            _starImage = GetComponent<Image>();
            UnSelectStar();
            _starImage.sprite = starSprites[1];
            _starImage.color = _enableColor;
            
    }
    private void OnDisable()
    {
        _currentTween?.Kill();
        
        transform.localScale = _originalScale;
        transform.rotation = Quaternion.identity;
    }

    public void SetStarIndex(int index)
    {
        _starIndex = index;
    }

    public void UnSelectStar()
    {
        if (_starImage == null) return;
        _currentTween?.Kill();
        _starImage.sprite = starSprites[0];
        _starImage.color = _disableColor;
        transform.localScale = _originalScale;
        transform.rotation = Quaternion.identity;
    }

    public void SelectStar()
    {
        if (_starImage == null) return;
        _currentTween?.Kill();
        Sequence sequence = DOTween.Sequence();
        sequence
            .Append(transform.DOScale(_originalScale * scaleMultiplier, animationDuration * 0.4f).SetEase(Ease.OutBack))
            .Join(transform.DORotate(new Vector3(0, 0, rotationAngle), animationDuration * 0.4f))
            .AppendCallback(() =>
            {
                _starImage.sprite = starSprites[1];
                _starImage.color = _enableColor;
            })
            .Append(transform.DOScale(_originalScale, animationDuration * 0.3f))
            .Join(transform.DORotate(Vector3.zero, animationDuration * 0.3f));
        _currentTween = sequence;
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        OnStarSelected?.Invoke(_starIndex);
    }
}
