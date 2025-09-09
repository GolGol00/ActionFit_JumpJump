using System;
using System.Collections.Generic;
using UnityEngine;


public class LocalizationManager 
{
    private Dictionary<string, string> _localizedText = new();

    public void LoadLocalization(string language)
    {
        _localizedText.Clear();

        TextAsset textAsset = Resources.Load<TextAsset>("DataTable/LocalizationTable");
        string[] lines = textAsset.text.Split('\n');

        int langIndex = -1;
        string[] headers = lines[0].Split(',');
        for (int i = 0; i < headers.Length; i++)
        {
            if (headers[i].Trim().Equals(language, StringComparison.OrdinalIgnoreCase))
            {
                langIndex = i;
                break;
            }
        }

        if (langIndex == -1)
        {
            return;
        }

        for (int i = 1; i < lines.Length; i++)
        {
            string[] cols = lines[i].Split(',');
            if (cols.Length <= langIndex) continue;
            _localizedText[cols[0]] = cols[langIndex];
        }
    }

    public string GetText(string key)
    {
        return _localizedText.TryGetValue(key, out var value) ? value : $"#{key}";
    }
}
