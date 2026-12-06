using System.Collections.Generic;
using UnityEngine;

namespace Shared
{
    public class InternalResolutionSelector : HorizontalSelector<Vector2Int>
    {
        [SerializeField] private RenderTexture renderTexture;

        protected override void Awake()
        {
            base.Awake();

            OptionLabelFormatter = r => string.Format("{0} x {1}", r.x, r.y);
            ApplyAction = r => {
                ApplyToRenderTexture(renderTexture, r.x, r.y);
                if (Game.GameOptions.Instance != null) {
                    Game.GameOptions.Instance.internalResolutionWidth = r.x;
                    Game.GameOptions.Instance.internalResolutionHeight = r.y;
                }
            };
            ResetSelection();
        }

        public void ResetSelection()
        {
            if (Game.GameOptions.Instance == null) return;
            Vector2Int current = new Vector2Int(Game.GameOptions.Instance.internalResolutionWidth, Game.GameOptions.Instance.internalResolutionHeight);
            ResetSelectedIndexByPredicate(r => r == current);
        }

        public static void ApplyToRenderTexture(RenderTexture rt, int width, int height)
        {
            if (rt == null || (rt.width == width && rt.height == height)) return;
            bool wasCreated = rt.IsCreated();
            if (wasCreated) rt.Release();
            rt.width = width;
            rt.height = height;
            if (wasCreated) rt.Create();
        }
    }
}
