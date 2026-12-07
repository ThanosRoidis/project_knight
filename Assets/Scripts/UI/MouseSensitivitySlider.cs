using Game;
using UnityEngine;


namespace Shared
{
    public class MouseSensitivitySlider : MenuSlider, IGameSetting
    {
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
            if (PlayerController.Instance != null) PlayerController.Instance.MouseSensitivity = value;
        }

        public void SaveSetting()
        {
            GameOptions.Instance.mouseSensitivity = value;
        }

        public void LoadSetting()
        {
            SetValueWithoutNotify(GameOptions.Instance.mouseSensitivity);
        }
    }
}
