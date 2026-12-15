using Shared;
using UnityEngine;

namespace Game
{
    /// <summary>Game over scene: shows a diary entry, and returns to the main menu on the progress input.</summary>
    [DefaultExecutionOrder(-100)]
    public class GameOverController : BaseGameController
    {
        public static new GameOverController Instance { get => (GameOverController)BaseGameController.Instance; }

        [Header("Diary")]
        [SerializeField] private int day = 1;
        [SerializeField, TextArea(3, 10)] private string diaryEntry;
        [Tooltip("If set (and a campaign shift is active), the day number is taken from the current shift.")]
        [SerializeField] private bool useCurrentShiftDay = true;

        private InputMaster controls;
        private bool leaving;

        /// <summary>The intro fade is triggered here, after the diary is shown, not by SceneController.</summary>
        public override bool HandlesFadeIntro => DiaryUI.Instance != null;

        protected override void Awake()
        {
            base.Awake();
            controls = new InputMaster();
            controls.UI.Progress.performed += ctx => Progress();
        }

        private void OnEnable()
        {
            controls?.Enable();
        }

        private void OnDisable()
        {
            controls?.Disable();
        }

        private void Start()
        {
            int shownDay = day;
            ConsistentData data = ConsistentData.Instance;
            if (useCurrentShiftDay && data != null && data.campaign != null
                && data.currentShiftIndex >= 0 && data.currentShiftIndex < data.campaign.shifts.Count) {
                shownDay = data.campaign.shifts[data.currentShiftIndex].day;
            }

            if (DiaryUI.Instance != null) {
                DiaryUI.Instance.Show(shownDay, diaryEntry);
            }
            FadeImage.Instance.FadeClear();
        }

        /// <summary>First press reveals the full text, the next one returns to the main menu.</summary>
        public void Progress()
        {
            if (leaving) return;
            if (DiaryUI.Instance != null && !DiaryUI.Instance.Advance()) return;

            leaving = true;
            SceneController.Instance.LoadMainMenuScene();
        }

        public override void LockPlayerControl() { }
        public override void UnlockPlayerControl() { }
    }
}
