using UnityEngine;
using Unity.Cinemachine;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;

public class InGameCamController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CinemachineCamera vcam;
    [SerializeField] private CinemachineTargetGroup targetGroup;
    [SerializeField] private Camera renderCam;

    [Header("Resolution Clamp Provider ")]
    [SerializeField] private Scripts.Core.Resolution.CameraResolution resolutionProvider;

    [SerializeField] private float minOrthoSize = 6f;
    [SerializeField] private float maxOrthoSize = 10f;

    [SerializeField, Range(0.5f, 1f)] private float padding = 0.85f;
    [SerializeField] private float reframeTime = 0.35f;
    [SerializeField] private Ease reframeEase = Ease.OutQuad;

    private Tween sizeTween;
    
    public void UpdateTargetsAndReframe(Transform currentBlock, Transform nextBlock, Transform optionalPlayer = null)
    {
        targetGroup.Targets.Clear();
        if (currentBlock)   targetGroup.AddMember(currentBlock, 1f, EstimateRadius(currentBlock));
        if (nextBlock)      targetGroup.AddMember(nextBlock,    1f, EstimateRadius(nextBlock));
        if (optionalPlayer) targetGroup.AddMember(optionalPlayer, 0.6f, EstimateRadius(optionalPlayer) * 0.6f);

        float start  = vcam.Lens.OrthographicSize;
        float target = ComputeRequiredOrthoSize();

        float clampMin, clampMax;
        if (resolutionProvider != null)
        {
            var range = resolutionProvider.CurrentRange; 
            clampMin = range.min; clampMax = range.max;
        }
        else
        {
            clampMin = minOrthoSize; clampMax = maxOrthoSize;
        }

        target = Mathf.Clamp(target, clampMin, clampMax);

        sizeTween?.Kill();
        sizeTween = DOTween.To(
            () => start,
            v => { var l = vcam.Lens; l.OrthographicSize = v; vcam.Lens = l; },
            target,
            reframeTime
        ).SetEase(reframeEase);
    }

    private float EstimateRadius(Transform t)
    {
        var col = t.GetComponent<Collider>();
        if (!col) return 0.5f;
        return Mathf.Max(0.2f, col.bounds.extents.magnitude * 0.5f);
    }

    private float ComputeRequiredOrthoSize()
    {
        if (renderCam == null || targetGroup == null || targetGroup.Targets.Count == 0)
            return vcam != null ? vcam.Lens.OrthographicSize : 10f;

        var bounds = new Bounds(targetGroup.transform.position, Vector3.zero);
        foreach (var m in targetGroup.Targets)
        {
            if (m.Object == null) continue;
            var tr = m.Object;
            var col = tr.GetComponent<Collider>();
            var b = col ? col.bounds : new Bounds(tr.position, Vector3.one * (m.Radius * 2f));
            bounds.Encapsulate(b);
        }

        var camTr = renderCam.transform;
        Vector3 c = bounds.center, e = bounds.extents;
        Vector3[] corners =
        {
            c + new Vector3( e.x,  e.y,  e.z), c + new Vector3( e.x,  e.y, -e.z),
            c + new Vector3( e.x, -e.y,  e.z), c + new Vector3( e.x, -e.y, -e.z),
            c + new Vector3(-e.x,  e.y,  e.z), c + new Vector3(-e.x,  e.y, -e.z),
            c + new Vector3(-e.x, -e.y,  e.z), c + new Vector3(-e.x, -e.y, -e.z),
        };

        float minX = float.PositiveInfinity, maxX = float.NegativeInfinity;
        float minY = float.PositiveInfinity, maxY = float.NegativeInfinity;

        for (int i = 0; i < corners.Length; i++)
        {
            Vector3 p = camTr.InverseTransformPoint(corners[i]);
            if (p.x < minX) minX = p.x; if (p.x > maxX) maxX = p.x;
            if (p.y < minY) minY = p.y; if (p.y > maxY) maxY = p.y;
        }

        float halfH = (maxY - minY) * 0.5f / padding;
        float halfW = (maxX - minX) * 0.5f / padding;

        float aspect = renderCam.aspect;
        return Mathf.Max(halfH, halfW / aspect);
    }
}
