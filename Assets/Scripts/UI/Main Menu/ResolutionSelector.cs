using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public struct ResolutionOption
{
    public Resolution resolution;
    public FullScreenMode fullscreenMode;
}

namespace Shared
{
    public class ResolutionSelector : HorizontalSelector<ResolutionOption>
    {
        private static int BASE_RESOLUTION_HEIGHT = 480;
        private const int MIN_WIDTH = 640;
        private const int MIN_HEIGHT = 480;
        [SerializeField] private List<Vector2Int> aspectRatios;

        protected override bool ApplyOnSelection => false;

        protected override void Awake()
        {
            base.Awake();
            if (!Application.isPlaying) return;

            InitializeResolutionOptions();

            // Populate the base selector options from the resolved resolutionOptions

            // Provide label formatter for resolution options
            base.OptionLabelFormatter = resOp => string.Format("{0} x {1}\n{2}", resOp.resolution.width, resOp.resolution.height, resOp.fullscreenMode == FullScreenMode.ExclusiveFullScreen ? "Fullscreen" : "Windowed");

            // Register apply behavior with the base selector so callers can invoke ApplyCurrent()
            base.ApplyAction = resOp => {
                Screen.SetResolution(resOp.resolution.width, resOp.resolution.height, resOp.fullscreenMode, Screen.currentResolution.refreshRateRatio);
                PlayerPrefs.Save();
            };

            LoadSetting();
        }

        public override void SaveSetting()
        {
            if (BaseGameOptions.Instance == null) return;
            ResolutionOption resOp = GetSelectedOption();
            BaseGameOptions.Instance.screenWidth = resOp.resolution.width;
            BaseGameOptions.Instance.screenHeight = resOp.resolution.height;
            BaseGameOptions.Instance.fullscreen = resOp.fullscreenMode == FullScreenMode.ExclusiveFullScreen;
        }

        public override void LoadSetting()
        {
            int width = BaseGameOptions.Instance != null ? BaseGameOptions.Instance.screenWidth : Screen.width;
            int height = BaseGameOptions.Instance != null ? BaseGameOptions.Instance.screenHeight : Screen.height;
            bool fullscreen = BaseGameOptions.Instance != null ? BaseGameOptions.Instance.fullscreen : Screen.fullScreen;
            ResetSelectedIndexByPredicate(resOp => resOp.resolution.width == width && resOp.resolution.height == height
                && (resOp.fullscreenMode == FullScreenMode.ExclusiveFullScreen) == fullscreen);
        }

        /// <summary>
        /// Initializes the list of resolution options (resolutionOptions) by combining 
        /// fullscreen and windowed resolutions based on the available screen resolutions and specified aspect ratios.
        /// </summary>
        private void InitializeResolutionOptions()
        {
            List<Resolution> fullScreenResolutions = DeduplicateBySize(Screen.resolutions.Where(res => res.width >= MIN_WIDTH && res.height >= MIN_HEIGHT).ToArray());
            int maxHeight = fullScreenResolutions[fullScreenResolutions.Count - 1].height;
            int maxWidth = fullScreenResolutions[fullScreenResolutions.Count - 1].width;

            List<Resolution> windowedResolutions = new List<Resolution>();
            // 1. Add windowed retro resolutions
            int scale = 1;
            int height = BASE_RESOLUTION_HEIGHT * scale;
            while (height <= maxHeight) {
                foreach (Vector2Int ar in aspectRatios) {
                    int width = (int)(height * (1f * ar.x) / ar.y);
                    if (width > maxWidth) continue;
                    Resolution r = new Resolution {
                        width = width,
                        height = height,
                        refreshRateRatio = Screen.currentResolution.refreshRateRatio
                    };
                    // Skip fullscreen resolutions cause we have them already
                    if (ResolutionIsFullScreen(r)) continue;

                    windowedResolutions.Add(r);
                }
                scale++;
                height = BASE_RESOLUTION_HEIGHT * scale;
            }


            List<ResolutionOption> resolutionOptions = new List<ResolutionOption>();
            // Add both fullscreen and windowed options
            foreach (Resolution r in fullScreenResolutions) {
                ResolutionOption resOpFull = new ResolutionOption();
                resOpFull.resolution = r;
                resOpFull.fullscreenMode = FullScreenMode.ExclusiveFullScreen;
                ResolutionOption resOpWd = new ResolutionOption();
                resOpWd.resolution = r;
                resOpWd.fullscreenMode = FullScreenMode.Windowed;

                resolutionOptions.Add(resOpFull);
                resolutionOptions.Add(resOpWd);
            }
            foreach (Resolution r in windowedResolutions) {
                ResolutionOption resOpWd = new ResolutionOption();
                resOpWd.resolution = r;
                resOpWd.fullscreenMode = FullScreenMode.Windowed;
                resolutionOptions.Add(resOpWd);
            }

            resolutionOptions = resolutionOptions.OrderBy(r => r.resolution.height).ThenBy(r => r.resolution.width).ThenByDescending(r => r.fullscreenMode).ToList();
            base.Options = resolutionOptions;
        }

        private bool ResolutionIsFullScreen(Resolution r)
        {

            bool isFullscreen = false;
            // If resolution is one of the native monitor resolutions, fullscreen
            foreach (var native in Screen.resolutions) {
                if (native.width == r.width && native.height == r.height) {
                    isFullscreen = true;
                    break;
                }
            }
            return isFullscreen;
        }

        List<Resolution> DeduplicateBySize(Resolution[] input)
        {
            HashSet<(int, int)> seen = new HashSet<(int, int)>();
            List<Resolution> output = new List<Resolution>();

            foreach (var r in input) {
                var key = (r.width, r.height);

                if (!seen.Contains(key)) {
                    seen.Add(key);
                    output.Add(r);
                }
            }

            return output;
        }
    }
}