using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public enum BlockHead
{
    None = 0,
    OneSide,
    TwoSide,
    FourSide,
}
public class BlockBase : MonoBehaviour,IBlock
{
    [Header("Block Properties")] 
    private int _blockSize = 1;
    [SerializeField] private Collider _collider;
    [SerializeField] private Transform _pivotMeshTransform;
    public Transform GetPivotMeshTransform() => _pivotMeshTransform;
    
    [SerializeField] private BlockHead _blockHead;
    
    private Vector3 _baseScale;

    private static readonly float[] kSizeToScale = { 0f, 0.5f, 0.8f, 1.1f, 1.3f, 1.5f };
    
    public int Size => _blockSize;
    public Collider GetCollider => _collider ? _collider : GetComponent<Collider>();

    
    
    private MeshRenderer _meshRenderer;
    [SerializeField]
    private List<Material> materials ;
    
    
    [Header("Rot Settings")]
    private float _rotAngle = 45f;
    private float _rotDuration = 1.0f;
    [SerializeField] private Ease _rotEase = Ease.OutCubic;
    private Tween _rotTween;
    

    private Tween _wobblePosTween;
    private Tween _wobbleRotTween;
    
    [SerializeField] private Texture2D[] _baseMaps; 
    private static readonly int BaseMapID = Shader.PropertyToID("_BaseMap");
    private static readonly int MainTexID = Shader.PropertyToID("_MainTex");
    private MaterialPropertyBlock _mpb;

    
    private Vector3 _originPos;
    private Quaternion _originRot;
    
    private void Reset()
    {
        _collider = GetComponent<Collider>();
    }

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _baseScale = transform.localScale;
        _meshRenderer = GetComponentInChildren<MeshRenderer>();
        _mpb = new MaterialPropertyBlock(); 
        
        _originPos = transform.localPosition;
        _originRot = transform.localRotation;

    }
    
    public void SetSize(int size)
    {
        _blockSize = Mathf.Clamp(size, 1, 5);
        float s = kSizeToScale[_blockSize];
        
        Vector3 newScale = new Vector3(s, s, s);
        transform.localScale = newScale;
    }
    public void SpawnPerDirection(SpawnDirection dir)
    {
        
        Quaternion rot = Quaternion.identity;
        switch (_blockHead)
        {
            case BlockHead.None:
            {
                break;
            }
            case BlockHead.OneSide:
            {

                if (dir == SpawnDirection.Forward)
                {
                    rot = Quaternion.Euler(0f, 90.0f, 0f);
                    transform.rotation = rot;
                }
                else
                {
                    rot = Quaternion.Euler(0f, 180f, 0f);
                    transform.rotation = rot;
                }
                break;
            }
            case BlockHead.TwoSide:
            {

                if (dir == SpawnDirection.Forward)
                {
                    rot = Quaternion.Euler(0f, 135.0f, 0f);
                    transform.rotation = rot;
                }
                else
                {
                    rot = Quaternion.Euler(0f, 45.0f, 0f);
                    transform.rotation = rot;
                }
                break;
            }
            case BlockHead.FourSide:
            {
                rot = Quaternion.Euler(0f, 45.0f, 0f);
                transform.rotation = rot;
                break;
            }
        }
    }

    public void OnReturnedToPool()
    {
        _wobblePosTween?.Kill();
        _wobbleRotTween?.Kill();
        _wobblePosTween = null;
        _wobbleRotTween = null;
        transform.localRotation = Quaternion.identity;
        transform.localPosition = new Vector3(transform.localPosition.x, 0f, transform.localPosition.z);

        
        _rotTween?.Kill();
        _rotTween = null;
        gameObject.SetActive(false);
    }
    public void ApplyRandomToSlot0()
    {
        if (_meshRenderer == null || materials == null || materials.Count == 0) return;

        int pick = Random.Range(0, materials.Count);

        var arr = (Material[])_meshRenderer.sharedMaterials.Clone(); 
        if (arr.Length == 0) return;

        arr[0] = materials[pick]; 
        _meshRenderer.sharedMaterials = arr;
    }
    
    public void TiltByLocalOffset(BoxCollider box, Vector3 worldPoint)
    {
        if (box == null) return;

        var t = box.transform;
        Vector3 local = t.InverseTransformPoint(worldPoint) - box.center;
        float bound = JJGameManager.Instance.GetBlockSpawner().GetColliderBoundValue();
        Vector3 he = box.size * bound;

        float rotX = 0f;
        float rotZ = 0f; 

        if (Mathf.Abs(local.x) > he.x)
        {
            rotZ = (local.x > 0f) ? -_rotAngle : _rotAngle;
        }

        if (Mathf.Abs(local.z) > he.z)
        {
            rotX = (local.z > 0f) ? +_rotAngle : -_rotAngle;
        }

        if (Mathf.Approximately(rotX, 0f) && Mathf.Approximately(rotZ, 0f)) return;

        
        
        Vector3 targetEuler = new Vector3(rotX, transform.localEulerAngles.y, rotZ);

        _rotTween?.Kill();
        _rotTween = transform.DOLocalRotate(targetEuler, _rotDuration)
            .SetEase(_rotEase)
            .SetUpdate(UpdateType.Late)
            .OnComplete(() =>
            {
                transform.DOMoveY(-2f, 1f).SetEase(Ease.Linear);
            });
    }
    
    
    //텍스쳐 갈아끼우기
    public void SetSlot0BaseMap(Texture2D tex)
    {
        if (_meshRenderer == null || tex == null) return;
        if (_meshRenderer.sharedMaterials == null || _meshRenderer.sharedMaterials.Length == 0) return;

        _meshRenderer.GetPropertyBlock(_mpb, 0);

        var mat0 = _meshRenderer.sharedMaterials[0];
        if (mat0 != null && mat0.HasProperty(BaseMapID))
            _mpb.SetTexture(BaseMapID, tex);

        _meshRenderer.SetPropertyBlock(_mpb, 0);
    }
    public void SetRandomBaseMapToSlot0()
    {
        if (_baseMaps == null || _baseMaps.Length == 0) return;
        var tex = _baseMaps[Random.Range(0, _baseMaps.Length)];
        SetSlot0BaseMap(tex);
    }
    
    public void SaveOrigin()
    {
        _originPos = transform.position;
        _originRot = transform.rotation;
    }

    public void RestoreOrigin()
    {
        
        transform.position = _originPos;
        transform.rotation = _originRot;
        
    }
    
    
    
}
