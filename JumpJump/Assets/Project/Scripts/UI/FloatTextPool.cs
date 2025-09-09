using UnityEngine;

using System.Collections.Generic;
public class FloatTextPool
{

    private readonly Queue<FloatingTextScore> _pool = new();
    private readonly FloatingTextScore _prefab;
    private readonly Transform _parent;

    public FloatTextPool(FloatingTextScore prefab, Transform parent)
    {
        _prefab = prefab;
        _parent = parent;
    }

    public FloatingTextScore Get()
    {
        if (_pool.Count > 0) return _pool.Dequeue();
        return Object.Instantiate(_prefab, _parent);
    }

    public void Release(FloatingTextScore item) => _pool.Enqueue(item);
}

public static class UiCoordUtil
{
    public static Vector2 WorldToAnchoredIn(RectTransform targetRect, Vector3 worldPos, Canvas canvas)
    {
        var cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        if (canvas.renderMode == RenderMode.WorldSpace)
        {
            Vector3 local = targetRect.InverseTransformPoint(worldPos);
            return new Vector2(local.x, local.y);
        }
        else
        {
            Vector2 screen = RectTransformUtility.WorldToScreenPoint(cam, worldPos);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(targetRect, screen, cam, out var localPoint);
            return localPoint;
        }
    }
}
