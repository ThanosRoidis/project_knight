using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;


namespace Shared
{
    public class AudioSlider : MenuSlider, IGameSetting
    {
        [SerializeField] private VolumeType volumeType;
        public VolumeType VolumeType { get => volumeType; }

        protected override void Start()
        {
            base.Start();
            if (!Application.isPlaying) return;
            ((IGameSetting)this).ResetSetting();
        }

        protected override void ValueChanged(float value)
        {
            ApplySetting();
        }

        public void ApplySetting()
        {
            if (value < 1) {
                SetValueWithoutNotify(0.001f);
            }
            AudioController.Instance.SetVolume(volumeType, value);
        }

        public void SaveSetting()
        {
            BaseGameOptions.Instance.SetVolume(volumeType, value);
        }

        public void LoadSetting()
        {
            SetValueWithoutNotify(BaseGameOptions.Instance.GetVolume(volumeType));
        }
    }
}
