using System.Collections.Generic;
using UnityEngine;

namespace Shared
{
    public class FpsSelector : HorizontalSelector<int>
    {
        protected override void Awake()
        {
            base.Awake();
            if (!Application.isPlaying) return;

            OptionLabelFormatter = fps => fps + " FPS";
            ApplyAction = fps => Application.targetFrameRate = fps;
            LoadSetting();
        }

        public override void SaveSetting()
        {
            if (BaseGameOptions.Instance != null)
                BaseGameOptions.Instance.targetFps = GetSelectedOption();
        }

        public override void LoadSetting()
        {
            if (BaseGameOptions.Instance == null) return;
            int current = BaseGameOptions.Instance.targetFps;
            ResetSelectedIndexByPredicate((int i) => Options[i] == current);
        }
    }
}
