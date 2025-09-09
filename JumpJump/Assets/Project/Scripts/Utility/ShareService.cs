using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Sych.ShareAssets.Runtime; 

public static class ShareService
{
    public static string BuildScoreText(int score, string deepLink = null)
    {
        return string.IsNullOrEmpty(deepLink)
            ? $"내 점수 {score}점! 너도 도전해봐!"
            : $"내 점수 {score}점! 너도 도전해봐 👉 {deepLink}";
    }

    //txt
    public static async UniTask ShareScoreTextAsync(int score, string deepLink = null)
    {
        if (!Share.IsPlatformSupported)
        {
            Debug.LogWarning("[Share] Platform not supported.");
            return;
        }

        var text = BuildScoreText(score, deepLink);
        bool ok = await Share.ItemAsync(text);
        Debug.Log(ok ? "[Share] Opened share sheet (text)" : "[Share] Failed to open share sheet (text)");
    }

    //scrreenshot
    public static async UniTask<string> CaptureScreenshotAsync(string fileName = "share_image.png", int scale = 1)
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);
        ScreenCapture.CaptureScreenshot(fileName, scale);
        await UniTask.DelayFrame(2); 
        return path;
    }

    
    public static async UniTask ShareImageAsync(string imagePath)
    {
        if (!Share.IsPlatformSupported)
        {
            Debug.LogWarning("[Share] Platform not supported.");
            return;
        }
        bool ok = await Share.ItemAsync(imagePath);
        Debug.Log(ok ? "[Share] Opened share sheet (image)" : "[Share] Failed to open share sheet (image)");
    }
}