using System.Collections.Generic;
using UnityEngine;

namespace Shared
{
    public class FpsSelector : HorizontalSelector<int>
    {
        [SerializeField] private List<int> fpsPresets = new List<int> { 20, 24, 30, 60, 90, 120};

        protected override void Awake()
        {
            base.Awake();

            Options = new List<int>(fpsPresets);
            OptionLabelFormatter = fps => fps + " FPS";
            ApplyAction = fps => {
                Application.targetFrameRate = fps;
                if (BaseGameOptions.Instance != null)
                    BaseGameOptions.Instance.targetFps = fps;
            };
            ResetSelection();
        }

        public void ResetSelection()
        {
            if (BaseGameOptions.Instance == null) return;
            int current = BaseGameOptions.Instance.targetFps;
            ResetSelectedIndexByPredicate((int i) => Options[i] == current);
        }
    }
}
