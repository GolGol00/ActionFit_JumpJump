using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using DG.Tweening;
using JSAM;
using Runtime.Wrappings;
using UserInterface.UIModule.Extensions;

namespace UserInterface.UIModule.Components
{
    [RequireComponent(typeof(UnityEvent))]
    public class EventBtn : MonoBehaviour, IPointerClickHandler
    {
        private const string GlobalButtonLockId = "GlobalButtonLock";

        [SerializeField] protected UnityEvent onClickEvent;
        [SerializeField] private bool useVisualFeedback = true;
        [SerializeField] private bool useGlobalButtonLock = true;
        
        private bool _enable = true;
        private const float ThrottleTime = 0.5f;
        private bool _isProcessing;
        private string _buttonId;
        private readonly Vector2 _pivot = new(0.5f, 0.5f);
        private static bool _globalButtonLocked;

        protected virtual void Awake()
        {
            RectTransform rect = transform.GetComponent<RectTransform>();
            rect.pivot = _pivot;
        }
        
        protected virtual void OnEnable()
        {
            _buttonId = $"btn_{gameObject.GetInstanceID()}";
            _isProcessing = false;
        }

        protected virtual void OnDisable()
        {
            _isProcessing = false;
            _buttonId = null;
        }

        public virtual void OnPointerClick(PointerEventData eventData)
        {
            if (!_enable || _globalButtonLocked) return;
            if (_isProcessing) return;
            if (useGlobalButtonLock && !InputControlUtility.Throttle(GlobalButtonLockId, ThrottleTime))
            {
                if (useVisualFeedback) PeekVisualFeedback();
                return;
            }
            
            if (!InputControlUtility.Throttle(_buttonId, ThrottleTime))
            {
                if (useVisualFeedback) PeekVisualFeedback();
                return;
            }
            
            _isProcessing = true;
            SoundWrapping.Click();
            
            //AudioManager.PlaySound(AudioAssetSounds.Btn);
            PlayAction();
        }

        private void PeekVisualFeedback()
        {
            transform.DOKill();
            transform.DOShakeScale(0.1f, 0.05f, 3, 45, false);
        }

        private void PlayAction()
        {
            transform
                .DOPunchScale(new Vector3(0.2f, 0.2f, 0), 0.2f, 5, 0.5f)
                .OnComplete(() =>
                {
                    onClickEvent?.Invoke();
                    onClickEvent?.RemoveAllListeners();
                    _isProcessing = false;
                });
        }

        public void EnableBtn(bool enable)
        {
            _enable = enable;
        }

        public static void LockAllBtn()
        {
            _globalButtonLocked = true;
#if UNITY_EDITOR
            Debug.Log($"Global Lock : {_globalButtonLocked}");
#endif
        }

        public static void UnlockAllBtn()
        {
            _globalButtonLocked = false;
#if UNITY_EDITOR
            Debug.Log($"Global Lock : {_globalButtonLocked}");
#endif
        }

        protected bool IsEnableBtn() => _enable && !_globalButtonLocked;
    }
}