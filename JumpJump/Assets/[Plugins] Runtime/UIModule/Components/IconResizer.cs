using Scripts.UIModule.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace UserInterface.UIModule.Components
{
    [RequireComponent(typeof(Image), typeof(RectTransform))]
    public class IconResizer : MonoBehaviour
    {
        [SerializeField] private float maxSize = 100f;
        private RectTransform _rect;
        private Image _thisImage;
        
        private void Awake()
        {
            TryGetComponent(out _rect);
            TryGetComponent(out _thisImage);
        }
        
        private void Start()
        {
            ResizeIcon();
        }

        public void ResizeIcon()
        {
            if (_rect == null || _thisImage == null) return;
            _thisImage.SetNativeSize();
            _rect.ResizeIcon(maxSize);
        }

        public void ResizeIcon(Sprite sprite)
        {
            if (_rect == null || _thisImage == null) return;
            _thisImage.sprite = sprite;
            ResizeIcon();
        }
    }
}