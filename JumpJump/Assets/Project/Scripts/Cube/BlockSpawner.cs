using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;
using DG.Tweening; 
using Random = UnityEngine.Random;

public enum SpawnDirection
{
    Forward,
    Left
}

public class BlockSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] _blockPrefabs;
    [SerializeField] private int _poolCount = 10;
    [SerializeField] private float _interval = 0.5f;
    public float _distance = 3.0f;

    [Header("ScriptableObject / Config")] [SerializeField]
    private JumpTimingConfig _jumpTimingConfig;

    [SerializeField] private SpawnDifficultyConfig _spawnConfig;
    [SerializeField] private float _decalLift = 0.03f;

    [SerializeField] private GameObject _perfectDecalPrefab;
    private GameObject _perfectDecal;
    private static readonly Quaternion kDecalRot = Quaternion.LookRotation(Vector3.down);

    public GameObject _currentBlock;
    public GameObject _nextBlock;

    private readonly List<GameObject> _activeBlocks = new();
    private List<GameObject> _inactiveBlock = new();

    private Transform _playerTr;

    public SpawnDirection _currentDirection = SpawnDirection.Forward;
    public float _moveDistance = 0;
    public int _lastDistanceIndex { get; private set; } = 1;

    [SerializeField] [Range(1, 5)] int justRandomDistance = 2;

    public bool TryGetCurrentTiming(out JumpTimingConfig.Entry timing)
    {
        timing = default;
        if (_jumpTimingConfig == null) return false;

        int d = Mathf.Clamp(_lastDistanceIndex, 1, 5);
        return _jumpTimingConfig.TryGetTiming(d, out timing);
    }

    [SerializeField] private Vector3 _initBlockPos;
    [SerializeField] private float _blockSpawnHeight = 2.0f;

    [Header("Distance Cull")] [SerializeField]
    private float _despawnDistance = 10.0f;

    private float _despawnSqr;
    public float _blockGroundY = 0.75f;

    public float _wobbleheight = 0.25f;
    public float _wobbleDuration = 0.4f;

    [SerializeField] private float _colliderBoundValue = 0.5f;
    public float GetColliderBoundValue() => _colliderBoundValue;



    private Coroutine _cullCR;


    private void Start()
    {
        _playerTr = JJGameManager.Instance.GetPlayer().transform;

        StartCoroutine(GeneratePool());


        if (_perfectDecalPrefab != null)
        {
            _perfectDecal = Instantiate(_perfectDecalPrefab, _playerTr.position, Quaternion.identity);
            _perfectDecal.SetActive(false);
        }

        _despawnSqr = _despawnDistance * _despawnDistance;

    }

    private IEnumerator GeneratePool()
    {
        _inactiveBlock = new List<GameObject>(_blockPrefabs.Length * _poolCount);

        foreach (var prefab in _blockPrefabs)
        {
            for (int i = 0; i < _poolCount; i++)
            {
                var go = Instantiate(prefab, transform);
                go.SetActive(false);
                _inactiveBlock.Add(go);
                if (i % 5 == 0) yield return null;
            }
        }

        SpawnInitial();
    }


    private void OnEnable()
    {
        _cullCR = StartCoroutine(CoCull());
    }

    private void OnDisable()
    {
        if (_cullCR != null) StopCoroutine(_cullCR);
    }

    private IEnumerator CoCull()
    {
        var wait = new WaitForSeconds(0.25f);
        while (true)
        {
            DespawnFarBlocks();
            yield return wait;
        }
    }

    public GameObject GetBlock(int size)
    {

        if (_inactiveBlock.Count == 0) return null;

        int idx = Random.Range(0, _inactiveBlock.Count);
        var go = _inactiveBlock[idx];

        int last = _inactiveBlock.Count - 1;
        _inactiveBlock[idx] = _inactiveBlock[last];
        _inactiveBlock.RemoveAt(last);

        var bb = go.GetComponent<BlockBase>();
        if (bb)
        {
            bb.SetSize(size);
            bb.ApplyRandomToSlot0();
        }

        ActivateBlock(go);
        go.GetComponent<Collider>().enabled = true;
        return go;
    }



    private void ActivateBlock(GameObject go)
    {
        go.SetActive(true);
        go.GetComponent<Collider>().enabled = true;
        if (!_activeBlocks.Contains(go))
            _activeBlocks.Add(go);
    }

    public GameObject SpawnByScore(int score)
    {
        int size = _spawnConfig != null ? _spawnConfig.RollSize(score) : Random.Range(1, 6);
        _distance = _spawnConfig != null ? _spawnConfig.RollDistance(score) : Random.Range(1, 6);


        return SpawnBlock(size, (int)_distance, RandomSpawnDirecton());
    }

    public GameObject SpawnBlock(int size, int distance, SpawnDirection direction)
    {
        
        _currentDirection = direction;
        var basePos = _currentBlock
            ? _currentBlock.transform.position
            : JJGameManager.Instance.GetPlayer().transform.position;

        BlockBase currentBlockBase = _currentBlock.GetComponent<BlockBase>();
        float currentHalfSize = currentBlockBase.Size * 0.5f;
        GameObject block = GetBlock(size);


        if (!block) return null;

        BlockBase nextBlockBase = block.GetComponent<BlockBase>();
        nextBlockBase.SetRandomBaseMapToSlot0();
        nextBlockBase.SpawnPerDirection(_currentDirection);
        nextBlockBase.SaveOrigin();
        
        
        float nextHalfSize = nextBlockBase.Size * 0.5f;

        // 배치: 기본간격(0.5) + (_distance-1 * 2) * size
        _moveDistance = currentHalfSize + _interval + (distance - 1) * 2f + nextHalfSize;
        Vector3 dirVec = (_currentDirection == SpawnDirection.Forward)
            ? JJGameManager.Instance.GetPlayer().transform.forward
            : -JJGameManager.Instance.GetPlayer().transform.right;

        Vector3 landPos = basePos + dirVec * _moveDistance;
        landPos.y = _blockGroundY;
        Vector3 floatingPos = landPos;

        floatingPos.y = _blockGroundY + _blockSpawnHeight;

        block.transform.position = floatingPos;
        var p = block.transform.position;
        p.y = _blockGroundY;
        block.transform.DOMove(landPos, 0.5f).SetEase(Ease.OutBounce)
            .OnComplete(() => { block.transform.position = p; });
        _nextBlock = block;

        _lastDistanceIndex = distance;
        block.GetComponent<Collider>().enabled = true;

        return block;
    }

    private SpawnDirection RandomSpawnDirecton()
    {
        _currentDirection = (UnityEngine.Random.value < 0.5f)
            ? SpawnDirection.Forward
            : SpawnDirection.Left;
        return _currentDirection;
    }

    public void SpawnInitial(int scoreStart = 0)
    {
        int s1 = _spawnConfig.RollSize(scoreStart);
        _currentBlock = GetBlock(s1);
        if (_currentBlock)
        {
            var pos = _initBlockPos;
            pos.y = _blockGroundY;
            _currentBlock.transform.position = pos;
            var blockBase = _currentBlock.GetComponent<BlockBase>();
            blockBase?.SaveOrigin();
        }

        int s2 = _spawnConfig.RollSize(scoreStart);
        GameObject nextBlock = SpawnBlock(s2, justRandomDistance, SpawnDirection.Forward);
        _lastDistanceIndex = justRandomDistance;

    }

    public void PromoteNextToCurrent()
    {
        _currentBlock = _nextBlock;
        _nextBlock = null;
    }


    public void PlacePerfectLandDecal(bool isPerfect)
    {
        if (_perfectDecal == null || _nextBlock == null) return;

        if (!isPerfect)
        {
            _perfectDecal.SetActive(false);
            return;
        }

        var col = _nextBlock.GetComponent<Collider>();
        if (col == null)
        {
            _perfectDecal.SetActive(false);
            return;
        }

        var b = col.bounds;
        _perfectDecal.transform.SetPositionAndRotation(
            new Vector3(b.center.x, b.max.y + _decalLift, b.center.z),
            kDecalRot
        );
        _perfectDecal.SetActive(true);
    }

    public void ReturnBlock(GameObject go)
    {
        if (!go) return;

        go.transform.rotation = Quaternion.identity;

        var bb = go.GetComponent<BlockBase>();
        bb?.OnReturnedToPool();

        go.SetActive(false);
        _activeBlocks.Remove(go);
        _inactiveBlock.Add(go);
    }

    private void DespawnFarBlocks()
    {
        if (_activeBlocks.Count == 0 || _playerTr == null) return;

        Vector3 playerPos = _playerTr.position;
        playerPos.y = 0.0f;

        for (int i = _activeBlocks.Count - 1; i >= 0; i--)
        {
            var go = _activeBlocks[i];
            if (!go || !go.activeInHierarchy)
            {
                _activeBlocks.RemoveAt(i);
                continue;
            }

            if (go == _currentBlock || go == _nextBlock) continue;

            Vector3 d = go.transform.position;
            d.y = 0.0f;
            d -= playerPos;
            if (d.sqrMagnitude >= _despawnSqr)
            {
                ReturnBlock(go);
            }
        }
    }

    public void DespawnAllActiveBlock()
    {
        for (int i = _activeBlocks.Count - 1; i >= 0; i--)
        {
            
            var go = _activeBlocks[i];
            go.GetComponent<Collider>().enabled = true;
            ReturnBlock(go);
        }
    }

    
    public void DeactivateColliderNotCurrentBlock()
    {
        foreach (var go in _activeBlocks)
        {
            if (go != _nextBlock)
            {
                go.GetComponent<Collider>().enabled = false;
            }
        }
    }
    
    
    public void RestoreCurrentBlock()
    {
        if (_currentBlock == null) return;
        var blockBase = _currentBlock.GetComponent<BlockBase>();
        if (blockBase != null)
        {
            blockBase.RestoreOrigin();
            var col = _currentBlock.GetComponent<Collider>();
            if (col) col.enabled = true; 
        }
    }
    
    
    
}

