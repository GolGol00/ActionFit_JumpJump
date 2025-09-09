using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public static partial class Extensions
{
    #region GameObject
    /// <summary>
    /// Get component if it exists or add new one
    /// </summary>
    public static T GetOrSetComponent<T>(this GameObject gameObject) where T : Component
    {
        if (gameObject.TryGetComponent(out T component)) return component;
        return (T)gameObject.AddComponent(typeof(T));
    }
    #endregion
    
    #region Transform
    /// <summary>
    /// Flip object x scale
    /// </summary>
    public static void FlipX(this Transform transform, bool flip)
    {
        transform.localScale = new Vector3(flip ? -Mathf.Abs(transform.localScale.x) : Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    /// <summary>
    /// Flip object y scale
    /// </summary>
    public static void FlipY(this Transform transform, bool flip)
    {
        transform.localScale = new Vector3(transform.localScale.x, flip ? -Mathf.Abs(transform.localScale.y) : Mathf.Abs(transform.localScale.y), transform.localScale.z);
    }

    /// <summary>
    /// Try to get child
    /// </summary>
    /// <returns>child or null if child is not exists</returns>
    public static Transform TryGetChild(this Transform transform, int index)
    {
        if (transform.childCount < index)
            return transform.GetChild(index);

        return null;
    }

    /// <summary>
    /// Reset transforms local position, rotation and scale
    /// </summary>
    public static Transform ResetLocal(this Transform transform)
    {
        transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);

        transform.localScale = Vector3.one;

        return transform;
    }

    /// <summary>
    /// Reset transforms position, rotation and scale
    /// </summary>
    public static Transform ResetGlobal(this Transform transform)
    {
        transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

        transform.localScale = Vector3.one;

        return transform;
    }

    public static Transform SetPositionX(this Transform transform, float x)
    {
        var position = transform.position;
        position.x = x;
        transform.position = position;

        return transform;
    }

    public static Transform SetPositionY(this Transform transform, float y)
    {
        var position = transform.position;
        position.y = y;
        transform.position = position;

        return transform;
    }

    public static Transform SetPositionZ(this Transform transform, float z)
    {
        var position = transform.position;
        position.z = z;
        transform.position = position;

        return transform;
    }

    #endregion
    
    #region RectTransform

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SetWidth(this Graphic graphic, float width)
    {
        graphic.rectTransform.sizeDelta = graphic.rectTransform.sizeDelta.SetX(width);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float GetWidth(this Graphic graphic)
    {
        return graphic.rectTransform.GetWidth();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float GetWidth(this RectTransform rect)
    {
        return rect.sizeDelta.x;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RectTransform SetAnchoredPositionX(this Graphic graphic, float x)
    {
        return graphic.rectTransform.SetAnchoredPositionX(x);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RectTransform SetAnchoredPositionY(this Graphic graphic, float y)
    {
        return graphic.rectTransform.SetAnchoredPositionY(y);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RectTransform SetAnchoredPositionX(this RectTransform rectTransform, float x)
    {
        rectTransform.anchoredPosition = rectTransform.anchoredPosition.SetX(x);
        return rectTransform;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RectTransform SetAnchoredPositionY(this RectTransform rectTransform, float y)
    {
        rectTransform.anchoredPosition = rectTransform.anchoredPosition.SetY(y);
        return rectTransform;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static float GetAnchoredPositionX(this Graphic graphic)
    {
        return graphic.rectTransform.anchoredPosition.x;
    }
    #endregion
    
    #region ScrollRect

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsTargetHigherThanViewport(this ScrollRect scrollRect, RectTransform target)
    {
        return scrollRect.viewport.InverseTransformPoint(target.transform.position).y - scrollRect.viewport.rect.height / 2 > 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsTargetLowerThanViewport(this ScrollRect scrollRect, RectTransform target)
    {
        return -target.transform.localPosition.y + target.sizeDelta.y > scrollRect.viewport.rect.height;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SnapTargetBottom(this ScrollRect scrollRect, RectTransform target, float offsetX = 0, float offsetY = 0)
    {
        var targetPosition = target.position + Vector3.up * (scrollRect.viewport.rect.height - target.rect.height);
        scrollRect.SnapToTarget(targetPosition, offsetX, offsetY);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void SnapTargetTop(this ScrollRect scrollRect, RectTransform target, float offsetX = 0, float offsetY = 0)
    {
        scrollRect.SnapToTarget(target.position, offsetX, offsetY);
    }

    public static void SnapToTarget(this ScrollRect scrollRect, Vector3 target, float offsetX = 0, float offsetY = 0)
    {
        Vector2 contentPosition = scrollRect.viewport.InverseTransformPoint(scrollRect.content.position);
        Vector2 newPosition = scrollRect.viewport.InverseTransformPoint(target);
        newPosition = new Vector2(newPosition.x + offsetX, newPosition.y + offsetY);

        if (!scrollRect.horizontal)
            newPosition.x = contentPosition.x;

        if (!scrollRect.vertical)
            newPosition.y = contentPosition.y;

        scrollRect.content.anchoredPosition = contentPosition - newPosition;
    }

    #endregion
    
    #region Object
    public static string ObjectToString(this object parentObject, int maxDepth = 3)
    {
        if (parentObject == null)
            return "NULL";

        maxDepth = Mathf.Clamp(maxDepth, 1, 10);

        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.AppendLine("<b>" + parentObject + "</b>");
        stringBuilder.AppendLine("");

        string fieldsString = GetFields(0, maxDepth, "  ", parentObject);
        if(!string.IsNullOrEmpty(fieldsString))
        {
            stringBuilder.AppendLine("Variables:");
            stringBuilder.Append(fieldsString);
        }

        return stringBuilder.ToString();
    }

    private static string GetFields(int depth, int maxDepth, string space, object parentObject)
    {
        depth += 1;
           
        StringBuilder stringBuilder = new StringBuilder();
        Type parentObjectType = parentObject.GetType();

        FieldInfo[] fieldInfos = parentObjectType.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        string fieldName;
        object value;

        for (int i = 0; i < fieldInfos.Length; i++)
        {
            Type fieldType = fieldInfos[i].FieldType;

            fieldName = fieldInfos[i].Name;
            value = fieldInfos[i].GetValue(parentObject);

            if (fieldType.IsClass && fieldType != typeof(string))
            {
                if (fieldType.IsArray)
                {
                    Type elementType = fieldType.GetElementType();
                    if (elementType != null)
                    {
                        FieldInfo[] arrayFieldInfos = elementType.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

                        IList list = (IList)value;
                        if(list != null)
                        {
                            stringBuilder.AppendLine(space + fieldName + " - " + fieldType.ToString());

                            int listCount = list.Count;
                            for (int j = 0; j < listCount; j++)
                            {
                                stringBuilder.AppendLine(space + " - Element " + (j + 1));
                                if (list[j] != null)
                                {
                                    for (int f = 0; f < arrayFieldInfos.Length; f++)
                                    {
                                        object arrayValue = arrayFieldInfos[f].GetValue(list[j]);

                                        stringBuilder.AppendLine(space + "    " + arrayFieldInfos[f].Name + " - " + (arrayValue != null ? arrayValue.ToString() : "NULL"));
                                    }
                                }
                                else
                                {
                                    stringBuilder.AppendLine(space + "    NULL");
                                }
                            }
                        }
                        else
                        {
                            stringBuilder.AppendLine(space + fieldName + " - NULL");
                        }
                    }
                }
                else
                {
                    if (value != null)
                    {
                        stringBuilder.AppendLine(space + fieldName + " - " + fieldType.ToString());

                        if (depth < maxDepth)
                            stringBuilder.Append(GetFields(depth, maxDepth, space + "    ", value));
                    }
                    else
                    {
                        stringBuilder.AppendLine(space + fieldName + " - NULL");
                    }
                }
            }
            else
            {
                stringBuilder.AppendLine(space + fieldName + " - " + (value != null ? value.ToString() : "NULL"));
            }
        }

        return stringBuilder.ToString();
    }
    #endregion
}