using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Scripts.Core.Resolution
{
    public class CameraResolution : MonoBehaviour
    {
        public static CameraResolution Instance { get; private set; }
        
        [Header("Optional: 카메라를 이 스크립트에서 직접 구동할지")] 
        [SerializeField] private bool driveCameraSize = false;

        [SerializeField, Range(0f, 1f)] private float driveMidBias = 0.5f; 
        [SerializeField] private Ease actionEase = Ease.OutQuad;
        [SerializeField] private float duration = 0.5f;

        public Camera Camera => _camera;
        public Camera UICamera { get; private set; }

        private Camera _camera;
        private float _screenAspect;
        private Tweener _sizeTween;

        private float _minSize, _maxSize;
        public (float min, float max) CurrentRange => (_minSize, _maxSize);

        private void Awake()
        {
            TryGetComponent(out _camera);
            var urp = _camera.GetUniversalAdditionalCameraData();
            if (urp.cameraStack.Count > 0) UICamera = urp.cameraStack[0];

            Resolution();

#if UNITY_EDITOR
            _ = ResolutionValidate();
#endif
        }

        public float ClampByAspect(float desired)
        {
            Resolution();
            return Mathf.Clamp(desired, _minSize, _maxSize);
        }

        private async UniTaskVoid ResolutionValidate()
        {
            while (true)
            {
                float a = (float)Screen.width / Screen.height;
                if (!Mathf.Approximately(a, _screenAspect))
                    Resolution();
                await UniTask.Delay(1000);
            }
        }

        public void Resolution()
        {
            _screenAspect = (float)Screen.width / Screen.height;
            (_minSize, _maxSize) = GetRangeForAspect(_screenAspect);

            if (driveCameraSize && _camera && _camera.orthographic)
            {
                float target = Mathf.Lerp(_minSize, _maxSize, driveMidBias);
                _sizeTween?.Kill();
                _sizeTween = _camera.DOOrthoSize(target, duration).SetEase(actionEase);
            }

            Debug.Log($"[Resolution] Aspect={_screenAspect:F4}  Range=({_minSize:F2}~{_maxSize:F2})");
        }
        private static (float min, float max) GetRangeForAspect(float a)
        {
            if (a <= 0.3611f) return (9f, 15f);

            if (a <= 0.4000f)
            {
                float t = Mathf.InverseLerp(0.3611f, 0.4000f, a);
                float min = Mathf.Lerp(9f, 9f, t);
                float max = Mathf.Lerp(15f, 13f, t);
                return (min, max);
            }

            if (a <= 0.4600f)
            {
                float t = Mathf.InverseLerp(0.4000f, 0.4600f, a);
                float min = Mathf.Lerp(9f, 9f, t);
                float max = Mathf.Lerp(13f, 14f, t);
                return (min, max);
            }

            if (a <= 0.8005f)
            {
                float t = Mathf.InverseLerp(0.4600f, 0.8005f, a);
                float min = Mathf.Lerp(9f, 6f, t);
                float max = Mathf.Lerp(14f, 9f, t);
                return (min, max);
            }

            return (6f, 9f);
        }
        public float GetCurrentCameraHeight() => _camera.orthographicSize * 2f; public float GetCurrentCameraWidth() => GetCurrentCameraHeight() * _camera.aspect;

    }
}