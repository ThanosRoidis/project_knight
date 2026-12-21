using UnityEngine;

namespace Shared
{
    /// <summary>Toggle for the screen borders. Applies them through the UIController.</summary>
    public class ScreenBordersToggle : MenuToggle, IGameSetting
    {
        protected override void ValueChanged(bool value)
        {
            ApplySetting();
        }

        public void ApplySetting()
        {
            if (BaseUIController.Instance != null)
                BaseUIController.Instance.SetScreenBorders(isOn);
        }

        public void SaveSetting()
        {
            BaseGameOptions.Instance.screenBorders = isOn;
        }

        public void LoadSetting()
        {
            SetIsOnWithoutNotify(BaseGameOptions.Instance.screenBorders);
        }
    }
}
