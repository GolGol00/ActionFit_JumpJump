using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace UserInterface.UIModule.Components.LayOut
{
    /// <summary>
    /// 화면 가로 해상도에 따라 그리드 셀 크기와 내부 컴포넌트 스케일을 동적으로 조정하는 컴포넌트
    /// </summary>
    public class AdaptiveGridLayout : MonoBehaviour
    {
        [Header("기준 설정")]
        [SerializeField] private Vector2 referenceSize = new(1040f, 750f);  // 기본 설계 크기
        
        [Header("레이아웃 설정")]
        [SerializeField] private float minColumnWidth = 800f;         // 최소 컬럼 너비
        [SerializeField] private float maxColumnWidth = 2000f;         // 최대 컬럼 너비
        [SerializeField] private Vector2 spacing = new(10f, 50f);      // 아이템 간 간격
        [SerializeField] private Vector2 padding = new(10f, 10f);      // 그리드 여백
        [SerializeField] private float minScale = 0.7f;               // 최소 스케일
        [SerializeField] private float maxScale = 1.0f;               // 최대 스케일
        
        [Header("갱신 설정")] 

        [SerializeField] private bool continuousUpdate = true;        // 지속적 업데이트
        [SerializeField] private int updateInterval = 500;            // 업데이트 간격(ms)
        
        private GridLayoutGroup _gridLayoutGroup;
        private RectTransform _rectTransform;
        private float _lastScreenWidth;
        
        private void Awake()
        {
            _gridLayoutGroup = GetComponent<GridLayoutGroup>();
            _rectTransform = transform as RectTransform;
            
            if (_gridLayoutGroup == null)
            {
                enabled = false;
                return;
            }
            
            _gridLayoutGroup.spacing = spacing;
            _gridLayoutGroup.padding = new RectOffset(
                Mathf.RoundToInt(padding.x), 
                Mathf.RoundToInt(padding.x), 
                Mathf.RoundToInt(padding.y), 
                Mathf.RoundToInt(padding.y)
            );
            UpdateLayout();
        }
        
#if UNITY_EDITOR
        private void OnEnable()
        {
            if (continuousUpdate) MonitorScreenSize().Forget();
        }
      
        
        /// <summary>
        /// 화면 크기 변화 모니터링
        /// </summary>
        private async UniTaskVoid MonitorScreenSize()
        {
            _lastScreenWidth = Screen.width;
            
            while (gameObject.activeInHierarchy && continuousUpdate)
            {
                if (Mathf.Abs(Screen.width - _lastScreenWidth) > 1)
                {
                    _lastScreenWidth = Screen.width;
                    UpdateLayout();
                }
                
                await UniTask.Delay(updateInterval);
            }
        }
#endif
        
        /// <summary>
        /// 화면 크기에 따라 그리드 레이아웃 업데이트
        /// </summary>
        private void UpdateLayout()
        {
            if (_gridLayoutGroup == null) return;
            float screenWidth = Screen.width;
            float availableWidth = screenWidth - padding.x * 2;
            int columns = Mathf.Max(1, Mathf.FloorToInt(availableWidth / (minColumnWidth + spacing.x)));
            float idealColumnWidth = (availableWidth - spacing.x * (columns - 1)) / columns;
            float columnWidth = Mathf.Clamp(idealColumnWidth, minColumnWidth, maxColumnWidth);
            float itemScale = Mathf.Clamp(columnWidth / referenceSize.x, minScale, maxScale);
            Vector2 cellSize = new Vector2(columnWidth, referenceSize.y);
            _gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _gridLayoutGroup.constraintCount = columns;
            _gridLayoutGroup.cellSize = cellSize;
            
            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                child.localScale = new Vector3(itemScale, itemScale, 1f);
            }
            
            if (_rectTransform != null)
            {
                float containerWidth = columns * columnWidth + (columns - 1) * spacing.x + padding.x * 2;
                _rectTransform.sizeDelta = new Vector2(containerWidth, _rectTransform.sizeDelta.y);
            }
            UpdateContentHeight();
#if UNITY_EDITOR
            Debug.Log($"레이아웃 업데이트 - 화면 너비: {screenWidth}, 컬럼 수: {columns}, 컬럼 너비: {columnWidth}, 스케일: {itemScale}");
#endif
        }
        
        /// <summary>
        /// 스크롤 뷰 내용물 높이 업데이트
        /// </summary>
        private void UpdateContentHeight()
        {
            if (_gridLayoutGroup == null || _rectTransform == null) return;
            int itemCount = transform.childCount;
            if (itemCount == 0) return;
            int columns = _gridLayoutGroup.constraintCount;
            int rows = Mathf.CeilToInt((float)itemCount / columns);
            float rowHeight = _gridLayoutGroup.cellSize.y;
            float totalHeight = rows * rowHeight + (rows - 1) * spacing.y + padding.y * 2;
            _rectTransform.sizeDelta = new Vector2(_rectTransform.sizeDelta.x, totalHeight);
        }
        
        /// <summary>
        /// 화면 회전이나 크기 변경 시 호출
        /// </summary>
        private void OnRectTransformDimensionsChange()
        {
            if (!continuousUpdate) UpdateLayout();
        }
        
        /// <summary>
        /// 아이템이 추가되거나 제거될 때 높이 업데이트
        /// </summary>
        public void OnItemsChanged()
        {
            UpdateContentHeight();
        }
    }
}