using System;
using Cysharp.Threading.Tasks;
using JSAM;
using ProjectCore.Monetize;
using UnityEngine;
using UnityEngine.EventSystems;
using UserInterface.UIModule.Components;

public class PlaySceneBtn : EventBtn
{
    public override async void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData);
        await UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(1);

    }
}
