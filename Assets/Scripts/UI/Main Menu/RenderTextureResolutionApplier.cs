using UnityEngine;

namespace Shared
{
    /// <summary>Applies the saved internal resolution and screen resolution at startup.</summary>
    public class RenderTextureResolutionApplier : MonoBehaviour
    {
        [SerializeField] private RenderTexture renderTexture;

        private void Start()
        {
            Game.GameOptions options = Game.GameOptions.Instance;
            if (options == null) return;

            InternalResolutionSelector.ApplyToRenderTexture(renderTexture, options.internalResolutionWidth, options.internalResolutionHeight);
            Screen.SetResolution(options.screenWidth, options.screenHeight,
                options.fullscreen ? FullScreenMode.ExclusiveFullScreen : FullScreenMode.Windowed);
        }
    }
}
