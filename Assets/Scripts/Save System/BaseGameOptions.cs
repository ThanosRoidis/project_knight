using Shared;
using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

[Serializable]
public class BaseGameOptionsContainer
{
    public bool screenBorders;
    public bool crtFilter;
    public float masterVolume;
    public float musicVolume;
    public float sfxVolume;
    public int screenWidth = 640;
    public int screenHeight = 480;
    public bool fullscreen = false;
    public int targetFps = 30;

    // Necessary
    public BaseGameOptionsContainer() : base()
    {
    }

    public BaseGameOptionsContainer(BaseGameOptions gameOptions)
    {
        this.screenBorders = gameOptions.screenBorders;
        this.crtFilter = gameOptions.crtFilter;
        this.masterVolume = gameOptions.masterVolume;
        this.musicVolume = gameOptions.musicVolume;
        this.sfxVolume = gameOptions.sfxVolume;
        this.screenWidth = gameOptions.screenWidth;
        this.screenHeight = gameOptions.screenHeight;
        this.fullscreen = gameOptions.fullscreen;
        this.targetFps = gameOptions.targetFps;
    }
}

namespace Shared
{
    public abstract class BaseGameOptions : Singleton<BaseGameOptions>
    {
        [Tooltip("Filename used to persist the options (placed in the same save directory as ConsistentData)")]
        public string fileName = "game_options.json";

        [Header("Gameplay")]
        public bool screenBorders = true;
        public bool crtFilter = true;

        [Header("Audio")]
        [Range(0f, 100f)] public float masterVolume = 50f;
        [Range(0f, 100f)] public float musicVolume = 50f;
        [Range(0f, 100f)] public float sfxVolume = 50f;

        [Header("Video")]
        public int screenWidth = 640;
        public int screenHeight = 480;
        public bool fullscreen = false;
        public int targetFps = 30;

        // Generic version: populate
        protected virtual void FromContainer(BaseGameOptionsContainer container)
        {
            this.screenBorders = container.screenBorders;
            this.crtFilter = container.crtFilter;
            this.masterVolume = container.masterVolume;
            this.musicVolume = container.musicVolume;
            this.sfxVolume = container.sfxVolume;
            this.screenWidth = container.screenWidth;
            this.screenHeight = container.screenHeight;
            this.fullscreen = container.fullscreen;
            this.targetFps = container.targetFps;
        }

        private string GetFilePath(string overrideFilename = null)
        {
            string fname = string.IsNullOrEmpty(overrideFilename) ? fileName : overrideFilename;
            string dir = BaseConsistentData.GetSaveDirectory();
            // Ensure directory exists
            try {
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            } catch { }
            return Path.Join(dir, fname);
        }

        /// <summary>
        /// Save options to a single non-encrypted JSON file. Returns true on success.
        /// Generic overload allows saving a derived container type.
        /// </summary>
        public bool SaveToFile(string overrideFilename = null)
        {
            string path = GetFilePath(overrideFilename);
            IDataService dataService = new JsonDataService();
            try {
                bool ok = SaveContainer(dataService, path);
                if (!ok) Debug.LogError($"Failed to save GameOptions to {path}");
                return ok;
            } catch (Exception e) {
                Debug.LogError($"Exception saving GameOptions: {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// Load options from the JSON file and apply them to this ScriptableObject. Returns true on success.
        /// </summary>
        public bool LoadFromFile(string overrideFilename = null)
        {
            string path = GetFilePath(overrideFilename);
            IDataService dataService = new JsonDataService();
            try {
                BaseGameOptionsContainer container = LoadContainer(dataService, path);
                FromContainer(container);
                return true;
            } catch (Exception e) {
                Debug.LogError($"Exception loading GameOptions: {e.Message}");
                return false;
            }
        }


        // Use DataService.LoadData<GameOptionsContainer>(dataService, saveFilepath) with the correct type for GameOptionsContainer
        /// <summary>
        /// Load a container from file
        /// </summary>
        /// <param name="dataService"></param>
        /// <param name="saveFilepath"></param>
        /// <returns></returns>
        protected abstract BaseGameOptionsContainer LoadContainer(IDataService dataService, string saveFilepath);

        /// <summary>
        /// Create a container from data and store to a file
        /// </summary>
        /// <param name="dataService"></param>
        /// <param name="saveFilepath"></param>
        /// <returns></returns>
        protected abstract bool SaveContainer(IDataService dataService, string saveFilepath);

        public void SetVolume(VolumeType volType, float value)
        {
            switch (volType) {
                case VolumeType.MASTER:
                    masterVolume = value;
                    break;
                case VolumeType.MUSIC:
                    musicVolume = value;
                    break;
                case VolumeType.SFX:
                    sfxVolume = value;
                    break;
            }
        }

        public float GetVolume(VolumeType volType)
        {
            switch (volType) {
                case VolumeType.MASTER:
                    return masterVolume;
                case VolumeType.MUSIC:
                    return musicVolume;
                case VolumeType.SFX:
                    return sfxVolume;
                default:
                    return 0f;
            }
        }
    }
}