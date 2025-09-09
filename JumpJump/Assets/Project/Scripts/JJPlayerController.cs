using System;
using System.Collections.Generic;
using System.Threading;
using Core;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using DG.Tweening;
using JSAM;
using ProjectCore.Module;
using Scripts.Core.Data;
using UnityEngine.InputSystem.Controls;

public class JJPlayerController : MonoBehaviour
{
    #region Awake용컴포넌트
    private PlayerInput _playerInput;
    private InputAction _jumpAction;
    private InputAction _posAction;
    private Rigidbody _rigid;
    private Collider _col;
    private Animator _animator;
    #endregion

    #region 인게임bool프로퍼티 예외처리용
    private bool _isJumping;
    private bool _isCharging;
    private bool _isPerfectTime = false;
    private bool _isFirstLand = false;
    private bool _isRotMesh = false;
    private bool _isinsideXZ;
    private bool _isJustOneCollison = false;
    private bool _isTlitDead = false;
    #endregion
    
    
    private int _comboCount = 0;
    [Header("Ballistic Settings")]
    [SerializeField] private float _flightTime = 2.0f;
    [SerializeField] private float _minScale = 0.25f;
    [SerializeField] private float _maxScale = 1.6f;
    private float _chargeTime;
    private float _maxchargeTime = 3.0f;
    [SerializeField]
    private float _chargeMultipy = 1.0f;

    [Header("Dynamic Mesh Change")]
    public Transform _meshPivotTransform;
    [SerializeField] private float _rotateDuration = 0.25f;
    [SerializeField] private Ease _rotateEase = Ease.OutCubic;
    private int delayTime; 
    private Tween _rotateTween;
    private Tween _sinkTween;
    private Vector3 _meshChangeScale = new Vector3(2f, 0.5f, 2f);
    private Vector3 _meshOriginScale = Vector3.one;

    [SerializeField] private float _squashDuration = 0.25f;
    [SerializeField] private float _restoreSpeedMul = 2f;

    [SerializeField] private Vector3 _startPos = new Vector3(0f, 6f, 0f);

    private BlockSpawner _spawner;
    private InGameCamController _camCtrl;    
    private const float _hEPS = 0.01f;

    [Header("Config")]
    [SerializeField] private PlayerSkinConfig config;
    [SerializeField] private GameObject _startSkin;
    [SerializeField] public SkinName _curSkinName = SkinName.Elephant;
    private Avatar _avatar;
    private GameObject currentVisual;
    private CancellationTokenSource _cancellationTokenSource;
    public CancellationTokenSource GetCancellationTokenOnDestroy( ){return _cancellationTokenSource;}
    
    [SerializeField] float  _marginY = 1.0f;
    [SerializeField]  private  float _colliderBoundValue = 0.6f;
    private bool _isDead;
    
    public Rigidbody Getrigid() {return _rigid; }
    
     #region ADBreak전용함수프로퍼티
    
    public bool IsCharging => _isCharging;
    public bool IsJumping  => _isJumping;

    public bool InputLocked { get; private set; }
    public void SetInputLock(bool locked) => InputLocked = locked;

    public event Action OnJumpBegan; 
    public event Action OnLanded;
    public event Action OnJumpEnded;
    
    
    #endregion
    
    #region 타이머관련
    private float _customDeltaTime;


    private void HandleDeltaTime(float dt)
    {
        _customDeltaTime = dt; 
    }
    #endregion

    [SerializeField]
    private int _maxcombo = 5;

    public bool _isEffectOn = false;
    

    private async void Awake()
    {
        _rigid = GetComponent<Rigidbody>();
        _col = GetComponent<Collider>();
        _playerInput = GetComponent<PlayerInput>();
        _animator = GetComponent<Animator>();
        _jumpAction = _playerInput.actions["Attack"];
        _posAction = _playerInput.actions["Point"];
        _avatar = GetComponent<Avatar>();
        await SetSkin(_curSkinName);
        _cancellationTokenSource = new CancellationTokenSource();
    }

    private void OnEnable()
    {
        
        if (_cancellationTokenSource == null)
            _cancellationTokenSource = new CancellationTokenSource();
        
        
        _playerInput.actions.FindActionMap("UI").Enable();
        _playerInput.actions.FindActionMap("Player").Enable();
        _jumpAction.Enable();
        _posAction.Enable();
        _jumpAction.started += OnJumpStarted;
        _jumpAction.canceled += OnJumpReleased;
        TimeController.OnUpdate += HandleDeltaTime;
        transform.position = _startPos;
        
        SetInputLock(true);
        
    }

    private void OnDisable()
    {
        _jumpAction.started -= OnJumpStarted;
        _jumpAction.canceled -= OnJumpReleased;
        
        TimeController.OnUpdate -= HandleDeltaTime;
        _jumpAction.Disable();
    }

    private void OnDestroy()
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
    }

    private void Start()
    {
        _spawner = JJGameManager.Instance.GetBlockSpawner();
        _camCtrl = JJGameManager.Instance.GetCameraController();
        delayTime = (int)JJGameManager.Instance.GetEffectManager()._sinkduration * 1000;
    }

    private void OnJumpStarted(InputAction.CallbackContext _cbc)
    {
        if (_cancellationTokenSource == null)
        {
            Debug.LogWarning("JumpStarted 전에 CancellationTokenSource가 초기화되지 않았습니다.");
            return;
        }
        
        
        bool isOverUI = IsPointerOnUI(CurrentScreen());
        if (isOverUI) return;
        if (_isDead) return;
        if (InputLocked && !_isCharging) return;
        
        HandleJumpStartedAsync(false, _cancellationTokenSource.Token).Forget();
        
        
        AudioManager.SoundVolume = 1.0f;
        AudioManager.PlaySound(AudioAssetSounds.ChargeSound);
    }
    
    private async UniTaskVoid HandleJumpStartedAsync(bool isOverUI, CancellationToken cancellationToken)
    {
        try
        {
            await UniTask.NextFrame(cancellationToken); 
            
         
            if (_isJumping || _isCharging || _isRotMesh) return;
            
            _isCharging = true;
            _chargeTime = 0f;
            _isPerfectTime = false;
            _isRotMesh = false;
            _spawner.PlacePerfectLandDecal(false);
            
            if (_meshPivotTransform) SquashScaleAsync(cancellationToken).Forget();
            ChargingLoopAsync(cancellationToken).Forget();
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void OnJumpReleased(InputAction.CallbackContext _cbc)
    {
        
        bool isOverUI = IsPointerOnUI(CurrentScreen());
        HandleJumpReleasedAsync(isOverUI, _cancellationTokenSource.Token).Forget();
        
        
        AudioManager.StopSound(AudioAssetSounds.ChargeSound);
    }
    
    public async UniTask HandleJumpReleasedAsync(bool isOverUI, CancellationToken cancellationToken, bool _isTutorial = false)
    {
        try
        {
            await UniTask.NextFrame(cancellationToken);

            if (isOverUI) return;
            if (!_isCharging) return;
            //if (JJGameManager.Instance._isNewBee) return;
            
            _isCharging = false;

            ForceJump(_isTutorial,_chargeTime);

            //여기에서 OInvoke로 알려주는데 이부분은 사용불가능
            OnJumpBegan?.Invoke();
            
            _spawner.PlacePerfectLandDecal(false);
            if (_meshPivotTransform) StartRestoreFastAsync(cancellationToken).Forget();
        }
        catch (OperationCanceledException)
        {
        }
    }
    
    private async UniTaskVoid ChargingLoopAsync(CancellationToken cancellationToken)
    {
        bool prevPerfect = false;
        bool firstEffect = false;
        try
        {
            while (_isCharging)
            {
                cancellationToken.ThrowIfCancellationRequested();

                _chargeTime += _chargeMultipy * _customDeltaTime 
                    ;

                if (_spawner.TryGetCurrentTiming(out var timing))
                {
                    float lb = timing.perfectTime - timing.tolerance;
                    float ub = timing.perfectTime + timing.tolerance;
                    bool nowPerfect = (_chargeTime >= lb  && _chargeTime <= ub );
                    
                    if (nowPerfect != prevPerfect) 
                    {
                        
                        prevPerfect = nowPerfect;
                        _isPerfectTime = nowPerfect;

                        if (!firstEffect)
                        {
                            firstEffect = true;
                            Vector3 pos = _spawner._nextBlock.transform.position;

                            if (_isEffectOn)
                            {
                                await ToggleEffect(nowPerfect, pos);
                            }
                            
                            if (JJGameManager.Instance._isNewBee)
                            {
                                var tutorialview =  await UINavigation.Instance.SafeGetView<TutorialView>();
                                
                                await tutorialview.ShowEntryWithAction(1);
                                SetInputLock(true);
                            }
                        }
                    }
                }

                if (_chargeTime >= _maxchargeTime) 
                    _chargeTime = _maxchargeTime;

                await UniTask.NextFrame(cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
    
    private async UniTaskVoid SquashScaleAsync(CancellationToken cancellationToken)
    {
        float t = 0f;
        Vector3 start = _meshPivotTransform.localScale;

        try
        {
            while (_isCharging && t < 1f)
            {
                cancellationToken.ThrowIfCancellationRequested();

                t += _customDeltaTime  / Mathf.Max(0.0001f, _squashDuration);

                _meshPivotTransform.localScale = Vector3.Lerp(start, _meshChangeScale, Mathf.Clamp01(t));
                
                await UniTask.NextFrame(cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
        }
    }
    
    private async UniTaskVoid StartRestoreFastAsync(CancellationToken cancellationToken)
    {
        if (!_meshPivotTransform) return;

        float duration = Mathf.Max(0.0001f, _squashDuration / Mathf.Max(0.0001f, _restoreSpeedMul));
        float t = 0f;
        Vector3 start = _meshPivotTransform.localScale;

        try
        {
            while (t < 1f)
            {
                cancellationToken.ThrowIfCancellationRequested();

                t += _customDeltaTime  / duration;
                _meshPivotTransform.localScale = Vector3.Lerp(start, _meshOriginScale, t);
                
                await UniTask.NextFrame(cancellationToken);
            }

            _meshPivotTransform.localScale = _meshOriginScale;
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void ForceJump(bool isPerfect = false, float chargeSeconds=1.0f)
    {
        _isJustOneCollison = false;
        
        AudioManager.PlaySound(AudioAssetSounds.Jump);
        
        Vector3 anchor;
        float scale = 1f;
        
        if (_spawner && _spawner._nextBlock)
            anchor = ComputeAnchor(_spawner._nextBlock, _marginY);
        else
            anchor = transform.position + transform.forward * 3f + Vector3.up * 1f;

      
        if (isPerfect)
        {
            scale = 1;
        }
        else
        {
            if (_spawner != null && _spawner.TryGetCurrentTiming(out var timing))
                scale = ComputeScaleFromCharge(chargeSeconds, timing.perfectTime, timing.tolerance, _minScale, _maxScale);
            else
                scale = Mathf.Clamp(chargeSeconds / 0.6f, _minScale, _maxScale);
        }

        Vector3 from = transform.position;
        Vector3 fromXZ = new Vector3(from.x, 0f, from.z);
        Vector3 toXZ = new Vector3(anchor.x, 0f, anchor.z);
        Vector3 scaledXZ = Vector3.LerpUnclamped(fromXZ, toXZ, scale);
        // Vector3 target = new Vector3(scaledXZ.x, transform.position.y, scaledXZ.z);
        Vector3 target = new Vector3(scaledXZ.x, anchor.y,           scaledXZ.z);
        
        Vector3 v0 = SolveBallisticByTime(from, target, _flightTime, Physics.gravity);

        _rigid.linearVelocity = Vector3.zero;
        _rigid.angularVelocity = Vector3.zero;
        _rigid.linearVelocity = v0;

        _isJumping = true;
        _chargeTime = 0f;
        
        _animator.SetBool("IsJump", _isJumping);
        _animator.SetBool("IsPerfect", _isPerfectTime);
    }

    private async void OnCollisionEnter(Collision collision)
    {
        if (collision.collider == null) return;

        if (_animator.runtimeAnimatorController != null)
        {
            _animator.SetBool("IsJump", false);
            _animator.SetBool("IsPerfect", false);
        }
            
        
        if (collision.collider.CompareTag("Ground"))
        {
            _isDead = true;
            _rigid.linearVelocity = Vector3.zero;
            _rigid.angularVelocity = Vector3.zero;
            _sinkTween?.Kill(false);
            
            AudioManager.PlaySound(AudioAssetSounds.Sink);
            JJGameManager.Instance.GetEffectManager().WaterSinkEffect(transform.position);
            
            _sinkTween = _meshPivotTransform
                .DOLocalMoveY(-4f, 2f)
                .SetEase(Ease.Linear)
                .SetLink(gameObject, LinkBehaviour.KillOnDisable | LinkBehaviour.KillOnDestroy);
            
            OnJumpEnded?.Invoke();

            if (!_isTlitDead)
            {
                _spawner._currentBlock.GetComponent<BlockBase>().SaveOrigin();
            }
            
            RestartWithDelay();

            return;
        }
        
        if (_isJustOneCollison) return;
        if (_isRotMesh) return;
        
        _isJumping = false; 
        _spawner.PlacePerfectLandDecal(false);
       
        if (_isFirstLand == false)
        {
            _isFirstLand = true;
            if (_spawner._currentDirection != SpawnDirection.Forward)
            {
                RotateBySpawnDir(_spawner._currentDirection);
            }
            _camCtrl.UpdateTargetsAndReframe(
                _spawner._currentBlock.transform,
                _spawner._nextBlock.transform,
                transform);             
            SetInputLock(false);


            if (JJGameManager.Instance._isNewBee)
            {
                var tutorialview =  await UINavigation.Instance.SafeGetView<TutorialView>();
                int index = tutorialview.ViewModel._currentIndex;
                await tutorialview.ShowEntryWithAction(index);
                SetInputLock(true);
            }
            
            return;
        }
        if (collision.collider.CompareTag("Block") || collision.collider.GetComponent<BlockBase>() != null)
        {
           
            if (collision.collider.gameObject != _spawner._currentBlock &&
                collision.collider.gameObject != _spawner._nextBlock)
            {
                RestartWithDelay();
                return;
            }
            _rigid.linearVelocity = Vector3.zero;
            _rigid.angularVelocity = Vector3.zero;
            Vector3 playerCenter = _col.bounds.center;     
            
            if (collision.collider is BoxCollider bc)
            {
                _isinsideXZ = IsInsideXZ_OBB(bc, playerCenter);
                var blockBase = collision.collider.GetComponent<BlockBase>();

                if (_isinsideXZ)
                {
                    _rigid.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

                    float h = JJGameManager.Instance.GetBlockSpawner()._wobbleheight;
                    float t = JJGameManager.Instance.GetBlockSpawner()._wobbleDuration;

                    var blockPivot = blockBase.GetPivotMeshTransform();
                    blockPivot.DOKill(false);
                    _meshPivotTransform.DOKill(false);

                    float blockStartY = blockPivot.localPosition.y;
                    float meshStartY  = _meshPivotTransform.localPosition.y;

                    blockPivot.DOLocalMoveY(blockStartY - h, t).OnComplete(() =>
                        blockPivot.DOLocalMoveY(blockStartY, t * 0.5f));

                    _meshPivotTransform.DOLocalMoveY(meshStartY - h, t).OnComplete(() =>
                        _meshPivotTransform.DOLocalMoveY(meshStartY, t * 0.5f));
                    
                }
                else
                {
                    _rigid.constraints = RigidbodyConstraints.None;
                    _isRotMesh = true;

                     _spawner.DeactivateColliderNotCurrentBlock();
                    if (blockBase != null)
                    {
                        _isTlitDead = true;
                        blockBase.SaveOrigin();
                        blockBase.TiltByLocalOffset(bc, playerCenter);
                    }
                }
            }
            else
            {
                _isinsideXZ = IsInsideXZ_AABB(collision.collider.bounds, playerCenter);
                if (_isinsideXZ)
                    _rigid.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                else
                {
                    _rigid.constraints = RigidbodyConstraints.None;                        
                    _isRotMesh = true;

                }
            }
        }

        var block = collision.collider.GetComponent<BlockBase>();
        if (collision.collider.gameObject == _spawner._currentBlock) return;

        if (block != null)
        {
            
            _isJustOneCollison = true;
            
            if (_isinsideXZ)
            {
                CalcComboScore();
                
                OnLanded?.Invoke();
            }

            
            if (_isPerfectTime)
            {
                AudioManager.PlaySound(AudioAssetSounds.PerfectLanding);
                JJGameManager.Instance.GetEffectManager().PlayPerfectLandingEffect(_comboCount, collision.transform.position);
                Haptic.Soft();
                
               
            }
            else
            {
                AudioManager.PlaySound(AudioAssetSounds.NormalLanding);
            }
            SpawnDirection beforeDir = _spawner._currentDirection;
            _spawner.PromoteNextToCurrent();

            _animator.SetBool("IsPerfect", _isPerfectTime);
            _animator.SetBool("IsJump", _isJumping);
            
            
            int score =  UINavigation.Instance.GetExistView<ScoreView>().ViewModel.GetScore();
            _spawner.SpawnByScore(score);
            

            _camCtrl.UpdateTargetsAndReframe(
                _spawner._currentBlock.transform,
                _spawner._nextBlock.transform,
                transform
            );

            if (beforeDir != _spawner._currentDirection)
                RotateBySpawnDir(_spawner._currentDirection);
        }
    }


    private void OnCollisionExit(Collision collision)
    {
        if (collision == null) return;
        if (collision.collider.CompareTag("Block") || collision.collider.GetComponent<BlockBase>() != null)
        {
            _isJumping = true;
        }
    }

    private Vector3 ComputeAnchor(GameObject block, float extraY)
    {
        var b = block.GetComponent<IBlock>();
        var col = (b != null ? b.GetCollider : block.GetComponent<Collider>());
        Bounds bounds = col.bounds;
        return new Vector3(bounds.center.x, bounds.max.y + extraY, bounds.center.z);
    }

    private float ComputeScaleFromCharge(float t, float perfect, float tol, float minS, float maxS)
    {
        float lb = perfect - tol;
        float ub = perfect + tol;
        if (t >= lb && t <= ub) return 1f;
        float scale = t / Mathf.Max(0.0001f, perfect);
        return Mathf.Clamp(scale, minS, maxS);
    }

    private Vector3 SolveBallisticByTime(Vector3 p0, Vector3 p, float T, Vector3 g)
    {
        return (p - p0 - 0.5f * g * (T * T)) / T;
    }

    private void RotateBySpawnDir(SpawnDirection dir)
    {
        var pivot = _meshPivotTransform != null ? _meshPivotTransform : transform;
        Vector3 e = pivot.localEulerAngles;

        float deltaYaw = (dir == SpawnDirection.Forward) ? 90f : -90f;
        float targetYaw = e.y + deltaYaw;

        _rotateTween?.Kill(false);
        _rotateTween = pivot.DOLocalRotate(new Vector3(e.x, targetYaw, e.z), _rotateDuration)
            .SetEase(_rotateEase)
            .SetUpdate(UpdateType.Late)
            .SetLink(gameObject, LinkBehaviour.KillOnDisable | LinkBehaviour.KillOnDestroy);
    }

    public void ReStartPlayer()
    {
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
        _cancellationTokenSource = new CancellationTokenSource();

        _rigid.linearVelocity = Vector3.zero;
        _rigid.angularVelocity = Vector3.zero;
        
        _sinkTween?.Kill(false);
        _rotateTween?.Kill(false);
        _meshPivotTransform.DOKill(false);
        DOTween.Kill(_meshPivotTransform, false);

        if (JJGameManager.Instance._curRestartType == GameRestartType.Restart)
        {
            transform.position = _startPos;
        }
        else if (JJGameManager.Instance._curRestartType == GameRestartType.Resume)
        {
            var currentBlock = JJGameManager.Instance.GetBlockSpawner()._currentBlock;
           
            Vector3 originPos =  JJGameManager.Instance.GetBlockSpawner()._currentBlock.transform.position;
            float y = _startPos.y;
            originPos.y = y;
            transform.position = originPos; 
        }

        transform.rotation = Quaternion.identity;

        if (_meshPivotTransform)
        {
            _meshPivotTransform.localRotation = Quaternion.identity;
            _meshPivotTransform.localPosition = new Vector3(0f, -1.0f, 0f); 
        }
        _rigid.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        _isFirstLand = false;
        _isRotMesh = false;
        _isDead = false;
        
        _isTlitDead = false;
    
        _isJustOneCollison = false;
        SetInputLock(false);
    
        _comboCount = 0;
    
        _animator.SetBool("IsJump", false);
        _animator.SetBool("IsPerfect", false);
    }
    
    public async UniTask SetSkin(SkinName skin)
    {
        if (config == null || !config.TryGet(skin, out var entry)) return;
        if (entry.prefab == null || _meshPivotTransform == null) return;
        if (currentVisual) Destroy(currentVisual);
        currentVisual = Instantiate(entry.prefab, _meshPivotTransform);
        await UniTask.Delay(1000);
        var t = currentVisual.transform;
        if (!_animator) return;
        if (entry.avatar) _animator.avatar = entry.avatar;
        if (entry.runtimeanimator) _animator.runtimeAnimatorController = entry.runtimeanimator;
        _curSkinName = skin;
        _animator.Rebind();
        _animator.Update(0f);
    }

    private  bool IsInsideXZ_AABB(Bounds b, Vector3 p)
    {
        return p.x >= b.min.x - _hEPS && p.x <= b.max.x + _hEPS &&
               p.z >= b.min.z - _hEPS && p.z <= b.max.z + _hEPS;
    }

    private  bool IsInsideXZ_OBB(BoxCollider box, Vector3 worldPoint)
    {
        var t = box.transform;
        Vector3 local = t.InverseTransformPoint(worldPoint) - box.center;
        Vector3 he = box.size * _colliderBoundValue;
        return Mathf.Abs(local.x) <= he.x + _hEPS &&
               Mathf.Abs(local.z) <= he.z + _hEPS;
    }
    
    private async void CalcComboScore()
    {
        var scoreView = UINavigation.Instance.GetExistView<ScoreView>();
        if (scoreView == null) return;
        if (_isPerfectTime)
        {
            _comboCount++;
            _comboCount = Mathf.Min(_comboCount, _maxcombo);
            int comboScore = 2 * _comboCount;
            scoreView.ViewModel.AddScore(comboScore);
            
        }
        else
        {
            scoreView.ViewModel.AddScore(1);
            _comboCount = 0;
        }
        
        await JJGameManager.Instance.SendScoreSingularEvent();
        
        
    }

    Vector2 CurrentScreen() => _posAction.ReadValue<Vector2>();

    Vector2 CurrentWorld() => ScreenToWorld(CurrentScreen());
    public static Vector3 SetZ( Vector2 v, float z = 10f)
        => new Vector3(v.x, v.y, z);
    Vector2 ScreenToWorld(Vector2 screen)
    {
        var cam = Camera.main;
        if (!cam) return Vector2.zero;

       
       
        float zDistance = 10f; 

        Vector3 screenWithZ = new Vector3(screen.x, screen.y, zDistance);
        Vector3 world = cam.ScreenToWorldPoint(screenWithZ);
        return new Vector2(world.x, world.y);
    }
    private async void RestartWithDelay()
    {
       
        _isJustOneCollison = false;
        ;
        await UniTask.Delay(delayTime);

        HUD.Instance.InActivateHud();
        HUD.Instance.ActivateCertainHUD(HUDParts.Score);
        
        
        if (CanShowRatingView()) 
        {
            var ratingView = await UINavigation.Instance.GetView<RatingView>();
            await ratingView.ShowAsync();
        }
        else
        {
            GameOverView view = await UINavigation.Instance.GetView<GameOverView>();
            await view.ShowAsync();
        }
        
    }
    
    //UI 위치 읽어오는용도
    private bool IsPointerOnUI(Vector2 screen)
    {
        if (EventSystem.current == null) return false;

        var data = new PointerEventData(EventSystem.current) { position = screen };
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(data, results);
        return results.Count > 0;
    }
    private bool IsPointerOnUIFast()
    {
        var es = EventSystem.current;
        if (es == null) return false;

        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            if (es.IsPointerOverGameObject()) return true; 
        }

        var ts = Touchscreen.current;
        if (ts != null)
        {
            var touches = ts.touches; 
            for (int i = 0; i < touches.Count; i++)
            {
                var t = touches[i];
                if (!t.isInProgress) continue;
                int id = t.touchId.ReadValue();
                if (es.IsPointerOverGameObject(id)) return true;
            }
        }

        return false;
    }

    private async UniTask ToggleEffect(bool isOn, Vector3 pos)
    {

        _spawner.PlacePerfectLandDecal(isOn);
        await JJGameManager.Instance.GetEffectManager().PerfectChargeEffect(pos);

    }
    public bool CanShowRatingView()
    {
        if (DB.Play.IsVoteRating) return false;

        if (DB.Play.LastRatingCloseDate == DateTime.MinValue)
            return true;

        if (DateTime.UtcNow.Date < DB.Play.NextRatingPromptDate)
            return false;

        return true;
    }
}