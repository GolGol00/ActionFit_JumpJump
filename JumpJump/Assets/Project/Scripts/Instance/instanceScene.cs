using Cysharp.Threading.Tasks;
using DG.Tweening;
using JSAM;
using ProjectCore.Monetize;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
[System.Serializable]
public class TweenOption
{
    public float duration = 1f;
    public float strength = 10f;
    public int vibrato = 3;
    public float randomness = 0f;
    public bool fadeOut = true;
    public LoopType loopType = LoopType.Yoyo;
    public Ease ease = Ease.InOutSine;
}

public class instanceScene : MonoBehaviour
{

    [SerializeField] private Image TitleImage;
    [Header("Tween 옵션")]
    [SerializeField] private TweenOption tweenOption;
    private Tween _shakeTween;

        private async void Start()
        {
            ShakeLogo();
            await UniTask.Delay(1000);
            Scene currentTitleScene = SceneManager.GetActiveScene();
            var loadOp = SceneManager.LoadSceneAsync(1, LoadSceneMode.Additive);
            await loadOp.ToUniTask();
            await UniTask.WaitUntil(() => JJGameManager.Instance != null);
            await JJGameManager.Instance.WaitBootReadyAsync();
            AudioManager.PlayMusic(AudioAssetMusic.BGM);
            var gameScene = SceneManager.GetSceneByBuildIndex(1);
            SceneManager.SetActiveScene(gameScene);
            _shakeTween?.Kill();
            ADS.ShowAppOpen();

#if UNITY_EDITOR
            UnityEditor.Selection.activeObject = null;
            UnityEditor.SceneView.RepaintAll();
            UnityEditor.EditorApplication.RepaintHierarchyWindow();
#endif
            await UniTask.NextFrame();
            await SceneManager.UnloadSceneAsync(currentTitleScene);
        }

        private void ShakeLogo()
        {
            _shakeTween = TitleImage.rectTransform
                .DOShakePosition(
                    duration: tweenOption.duration,
                    strength: new Vector3(0, tweenOption.strength, 0),
                    vibrato: tweenOption.vibrato,
                    randomness: tweenOption.randomness,
                    fadeOut: tweenOption.fadeOut)
                .SetLoops(-1, tweenOption.loopType)
                .SetEase(tweenOption.ease);
        }
}
