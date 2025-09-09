using JSAM;
using ProjectCore.Module;
using Scripts.Core.Data;
using UnityEngine;
using UserInterface.UIModule.Components;

namespace Scripts.Views.Option
{
    public class OptionBtn : EventBtn
    {
        [SerializeField] private GameObject disableBtn;
        [SerializeField] private OptionViewModel.Options option = OptionViewModel.Options.Sound;
        protected override void OnEnable()
        {
            base.OnEnable();
            OptionViewModel.OnOptionChanged += UpdateOptions;
            UpdateOptions();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            OptionViewModel.OnOptionChanged -= UpdateOptions;
            UpdateOptions();
        }

        private void UpdateOptions()
        {
            switch (option)
            {
                case OptionViewModel.Options.Sound:
                    disableBtn.SetActive(AudioManager.SoundMuted);
                    break;
                case OptionViewModel.Options.Music:
                    disableBtn.SetActive(AudioManager.MusicMuted);
                    break;
                case OptionViewModel.Options.Haptic:
                    disableBtn.SetActive(!Haptic.Using);
                    break;
            }
        }
    }
}