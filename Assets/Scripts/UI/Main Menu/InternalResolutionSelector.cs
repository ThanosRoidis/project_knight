using System.Collections.Generic;
using UnityEngine;
using Shared;

namespace Game
{
    public class InternalResolutionSelector : HorizontalSelector<Vector2Int>
    {
        [SerializeField] private RenderTexture renderTexture;

        protected override void Awake()
        {
            base.Awake();
            if (!Application.isPlaying) return;

            OptionLabelFormatter = r => string.Format("{0} x {1}", r.x, r.y);
            ApplyAction = r => ApplyToRenderTexture(renderTexture, r.x, r.y);
            LoadSetting();
        }

        public override void SaveSetting()
        {
            if (GameOptions.Instance == null) return;
            Vector2Int r = GetSelectedOption();
            GameOptions.Instance.internalResolutionWidth = r.x;
            GameOptions.Instance.internalResolutionHeight = r.y;
        }

        public override void LoadSetting()
        {
            if (GameOptions.Instance == null) return;
            Vector2Int current = new Vector2Int(GameOptions.Instance.internalResolutionWidth, GameOptions.Instance.internalResolutionHeight);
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
