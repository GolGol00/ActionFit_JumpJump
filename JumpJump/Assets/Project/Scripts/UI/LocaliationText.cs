using TMPro;
using UnityEngine;

using UnityEngine.Localization;
using UnityEngine.Localization.Components;


public class LocaliationText : MonoBehaviour
{
    public  LocalizedString localizedText;
    private TextMeshProUGUI _text;

    private void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        if (localizedText != null)
        {
            localizedText.StringChanged += UpdateText;
            localizedText.RefreshString();
        }
    }

    private void OnDisable()
    {
        if (localizedText != null)
            localizedText.StringChanged -= UpdateText;
    }

    public void UpdateText(string translatedValue)
    {
        if (_text != null)
            _text.text = translatedValue;
    }
}
