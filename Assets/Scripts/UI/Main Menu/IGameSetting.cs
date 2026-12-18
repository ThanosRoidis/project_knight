namespace Shared
{
    /// <summary>
    /// A setting editable from the options menu. Changes may be previewed immediately or deferred
    /// until Apply; they are written to the game options when <see cref="SaveSetting"/> is called.
    /// </summary>
    public interface IGameSetting
    {
        /// <summary>Applies the setting's current value in the game (volume, resolution, fps, ...).</summary>
        void ApplySetting();

        /// <summary>Writes the setting's current value into the game options. Does not write to disk.</summary>
        void SaveSetting();

        /// <summary>Reads the saved value from the game options into the UI. Does not apply it in the game.</summary>
        void LoadSetting();

        /// <summary>Reverts the UI and any previewed changes to the saved value.</summary>
        void ResetSetting()
        {
            LoadSetting();
            ApplySetting();
        }
    }
}
