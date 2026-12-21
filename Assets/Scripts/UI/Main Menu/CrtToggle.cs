using UnityEngine;

namespace Shared
{
    /// <summary>Toggle for the CRT filter. Applies it through the UIController.</summary>
    public class CrtToggle : MenuToggle, IGameSetting
    {
        protected override void ValueChanged(bool value)
        {
            ApplySetting();
        }

        public void ApplySetting()
        {
            if (BaseUIController.Instance != null)
                BaseUIController.Instance.CrtOn = isOn;
        }

        public void SaveSetting()
        {
            BaseGameOptions.Instance.crtFilter = isOn;
        }

        public void LoadSetting()
        {
            SetIsOnWithoutNotify(BaseGameOptions.Instance.crtFilter);
        }
    }
}
