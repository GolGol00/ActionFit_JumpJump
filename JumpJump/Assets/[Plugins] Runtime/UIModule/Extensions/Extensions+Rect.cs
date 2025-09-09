using UnityEngine;

namespace Scripts.UIModule.Extensions
{
    public static partial class Extensions
    {
        public static void ResizeIcon(this RectTransform rectTransform, float maxSize)
        {
            if (!(rectTransform.rect.width > maxSize) && !(rectTransform.rect.height > maxSize)) return;
            float scaleRatio;
            if (rectTransform.rect.width > rectTransform.rect.height) scaleRatio = maxSize / rectTransform.rect.width;
            else scaleRatio = maxSize / rectTransform.rect.height;
            Vector2 newSize = new Vector2(rectTransform.rect.width * scaleRatio, rectTransform.rect.height * scaleRatio);
            rectTransform.sizeDelta = newSize;
        }
        
        public static void ResizeRoom(this RectTransform rectTransform, Vector2 nativeSize)
        {
            if (!(nativeSize.x > 250) && !(nativeSize.y > 250)) return;
            float scaleRatio;
            if (nativeSize.x > nativeSize.y) scaleRatio = 250f / nativeSize.x;
            else scaleRatio = 250f / nativeSize.y;
            Vector2 newSize = new Vector2(nativeSize.x * scaleRatio, nativeSize.y * scaleRatio);
            rectTransform.sizeDelta = newSize;
        }
    }
}