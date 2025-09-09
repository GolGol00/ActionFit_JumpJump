using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialView : UI<TutorialViewModel>
{
    [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI talkLabel;
    [SerializeField] private Button nextButton;

    [SerializeField] private TalkInteractionConfig _config;

    protected override void BindViewModel()
    {
        // ViewModel.OnRequestShowEntry += HandleShowEntry;
        // ViewModel.OnTutorialFinished += HandleTutorialFinished;
        
        nextButton.onClick.AddListener(() =>
        {
            ViewModel.OnNextClickedAsync().Forget();
        });
        
    }

    protected  void OnDestroy()
    {
        if (ViewModel != null)
        {
            // ViewModel.OnRequestShowEntry -= HandleShowEntry;
            // ViewModel.OnTutorialFinished -= HandleTutorialFinished;
        }

        if (nextButton) nextButton.onClick.RemoveAllListeners();
    }

    public async UniTask ShowEntryWithAction(int index)
    {
        HUD.Instance.InActivateHud();
        await ShowAsync();
        ViewModel._currentIndex = index;
        HandleShowEntry(index);
    }
    private void HandleShowEntry(int index)
    {
        if (_config == null) return;

        if (_config.TryGetEntry(index, out var entry))
        {
            if (portraitImage) portraitImage.sprite = entry.sprite;

            if (talkLabel && entry.localizedText != null)
            {
                entry.localizedText.StringChanged += (localizedValue) =>
                {
                    talkLabel.text = localizedValue;
                };

                entry.localizedText.RefreshString();
            }
        }
        else
        {
            HandleTutorialFinished();
        }
    }

    private async void HandleTutorialFinished()
    {
        await CloseAsync();
    }
}