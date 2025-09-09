using System;
using System.Text;
using UnityEngine;

public class FeedbackSystem
{
    #region Fields

    private readonly string[] _subjectNames;
    private readonly StringBuilder _stringBuilder = new();
    private const string Mail = "actionfitspt@gmail.com";
    public event Action OnSucceeded;

    #endregion

    public FeedbackSystem(string[] subjectNames)
    {
        _subjectNames = subjectNames;
    }

    public void SendFeedback(int rating)
    {
        var emailUrl = BuildEmailUrl(rating);
        Application.OpenURL(emailUrl);
        OnSucceeded?.Invoke();
    }


    private string BuildEmailUrl(int rating)
    {
        _stringBuilder.Clear()
            .Append("mailto:").Append(Mail)
            .Append("?subject=").Append(Uri.EscapeDataString(GetSubject()))
            .Append("&body=").Append(Uri.EscapeDataString(GetEmailBody(rating)));
        return _stringBuilder.ToString();
    }

    private int GetLocalizeIndex()
    {
        SystemLanguage systemLanguage = UnityEngine.Device.Application.systemLanguage;
        return systemLanguage switch
        {
            SystemLanguage.English => 0,
            SystemLanguage.Japanese => 1,
            SystemLanguage.Korean => 2,
            _ => 0
        };
    }
    
    private string GetSubject()
    {
        int index = GetLocalizeIndex();
        return index >= _subjectNames.Length ? _subjectNames[0] : _subjectNames[index];
    }
    
    private readonly string[] _goodResponse = 
    {
        "Thank you!",
        "ありがとう！",
        "감사합니다!"
    };
    
    private readonly string[] _notGoodResponse = 
    {
        "We’ll do better!",
        "もっと頑張ります！",
        "더 나아질게요!"
    };

    public string GetResponse(bool goodOrNot)
    {
        int index = GetLocalizeIndex();
        return goodOrNot ? _goodResponse[index] : _notGoodResponse[index];
    }

    private string GetEmailBody(int ratingCount)
    {
        StringBuilder bodyBuilder = new StringBuilder();
        bodyBuilder.AppendLine("\n\n")
            .AppendLine("Device Information:")
            .Append("Device Model: ").AppendLine(SystemInfo.deviceModel)
            .Append("Device OS: ").AppendLine(SystemInfo.operatingSystem)
            .Append("Version_Platform: ").Append(Application.version).Append('_').AppendLine(Application.platform.ToString())
            .Append("Rating Score: ").AppendLine(ratingCount.ToString());
        return bodyBuilder.ToString();
    }
}
