using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;


namespace Shared
{
    public class AudioSlider : MonoBehaviour
    {
        [SerializeField] private Slider slider;
        [SerializeField] private VolumeType volumeType;


        // Start is called before the first frame update
        void Start()
        {
            SetVolume(AudioController.Instance.GetVolume(volumeType));
        }

        public void SetVolumeFromSlider(float value)
        {
            SetVolume(value);
        }

        private void SetVolume(float value)
        {
            if (value < 1) {
                value = 0.001f;
            }
            RefreshSlider(value);
            AudioController.Instance.SetVolume(volumeType, value);
        }

        private void RefreshSlider(float value)
        {
            slider.value = value;

        }
    }
}