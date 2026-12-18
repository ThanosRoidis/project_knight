using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Shared;


namespace Game
{
    [DefaultExecutionOrder(-100)]
    public class GameController : Shared.BaseGameController
    {
        public static new GameController Instance { get => (GameController)BaseGameController.Instance; }

        [SerializeField] private int targetFPS = 30;
        [SerializeField] private float hitstopSlowdown = 0.01f;
        private float hitstopStartTime;
        private float hitstopDuration;
        private bool loadGameoverOnPlayerDeath;

        private enum FlowState
        {
            None,
            Timelapse,
            Diary,
            FadingIn,
            Briefing,
            Playing,
            Grade,
            Ending
        }

        private ShiftData shift;

        /// <summary>The shift being played. Resolved in Awake (before default-order scripts such as QuestFlagConditional). Null without a campaign.</summary>
        public ShiftData CurrentShift { get => shift;}
        private List<TaskInstance> tasks = new List<TaskInstance>();
        private FlowState flowState = FlowState.None;

        /// <summary>Whether broken doors can be repaired in the current shift (always true without a shift flow).</summary>
        public bool CanRepairDoors => shift == null || shift.canRepairDoors;
        /// <summary>Whether locked doors can be opened in the current shift (always true without a shift flow).</summary>
        public bool CanOpenLockedDoors => shift == null || shift.canOpenLockedDoors;

        /// <summary>When a shift flow is active, the intro fade is triggered by the flow (after the diary), not by SceneController.</summary>
        public override bool HandlesFadeIntro => CurrentShift != null && DiaryUI.Instance != null && GameUIController.Instance != null && GameUIController.Instance.TaskListWindow != null;

        protected override void Awake()
        {
            base.Awake();
            LoadShift();
            Application.targetFrameRate = BaseGameOptions.Instance != null ? BaseGameOptions.Instance.targetFps : targetFPS;
            hitstopStartTime = -1f;
            hitstopDuration = -1f;

            AddToStartGameCallback(() => AudioController.Instance.PlayMusic());
        }

        protected virtual void Start()
        {
            LockPlayerControl();
            SetupShift();

            FadeImage.Instance.ExecuteOnClear += OnFadeCleared;

            if (HandlesFadeIntro) {
                flowState = FlowState.Timelapse;
                ShiftTimelapseUI timelapse = ShiftTimelapseUI.Instance;
                if (timelapse == null) {
                    Debug.LogError("GameController: add an active ShiftTimelapseUI to the scene.", this);
                    ShowDiary();
                } else if (!timelapse.Show(GetPreviousShiftDay(), shift.day, ShowDiary)) {
                    ShowDiary();
                }
            }
        }

        private int GetPreviousShiftDay()
        {
            ConsistentData data = ConsistentData.Instance;
            CampaignScenario campaign = data != null ? data.campaign : null;
            int index = data != null ? data.currentShiftIndex : 0;
            if (index <= 0) return shift.day;
            if (campaign == null || index >= campaign.shifts.Count || campaign.shifts[index - 1] == null) {
                Debug.LogWarning("GameController: previous shift is missing; showing the current day only.", this);
                return shift.day;
            }
            int previousDay = campaign.shifts[index - 1].day;
            if (previousDay > shift.day) {
                Debug.LogWarning("GameController: previous shift day is later than the current shift day; showing the current day only.", this);
                return shift.day;
            }
            return previousDay;
        }

        private void ShowDiary()
        {
            flowState = FlowState.Diary;
            DiaryUI.Instance.Show(shift.day, shift.diaryEntry);
        }

        /// <summary>
        /// Advances the shift flow (timelapse -> diary -> fade in -> task list -> gameplay, and the grade screen). Input is forwarded by PlayerController.
        /// </summary>
        public void Progress()
        {
            switch (flowState) {
                case FlowState.Diary:
                    // First reveal the full text, then close the diary and clear the fade.
                    if (!DiaryUI.Instance.Advance()) break;
                    flowState = FlowState.FadingIn;
                    FadeImage.Instance.FadeClear();
                    break;
                case FlowState.Briefing:
                    GameUIController.Instance.TaskListWindow.Close();
                    break;
                case FlowState.Playing:
                    if (GameUIController.Instance != null && GameUIController.Instance.TaskListWindow != null &&
                        GameUIController.Instance.OpenedWindow == GameUIController.Instance.TaskListWindow) {
                        GameUIController.Instance.TaskListWindow.Close();
                    }
                    break;
                case FlowState.Grade:
                    if (!ShiftGradeUI.Instance.Advance()) break;
                    flowState = FlowState.Ending;
                    AdvanceShift();
                    break;
            }
        }

        private void OnFadeCleared()
        {
            if (!HandlesFadeIntro) {
                flowState = FlowState.Playing;
                StartGameplay();
                return;
            }

            if (flowState == FlowState.FadingIn) {
                flowState = FlowState.Briefing;
                GameUIController.Instance.TaskListWindow.Open();
            }
        }

        public void OnBriefingClosed()
        {
            if (flowState != FlowState.Briefing) return;
            flowState = FlowState.Playing;
            StartGameplay();
        }

        public void ToggleTaskList()
        {
            if ((flowState != FlowState.Playing && flowState != FlowState.Briefing) || GameUIController.Instance == null) return;
            TaskListUI taskList = GameUIController.Instance.TaskListWindow;
            if (taskList == null) {
                Debug.LogError("GameController: no task list window is assigned.", this);
                return;
            }
            if (GameUIController.Instance.OpenedWindow == taskList) taskList.Close();
            else if (flowState == FlowState.Playing && GameUIController.Instance.OpenedWindow == null) taskList.Open();
        }

        public override void StartGameplay()
        {
            base.StartGameplay();
            UnlockPlayerControl();
        }

        private void LoadShift()
        {
            ConsistentData data = ConsistentData.Instance;
            CampaignScenario campaign = data != null ? data.campaign : null;
            int index = data != null ? data.currentShiftIndex : -1;
            shift = campaign != null && index >= 0 && index < campaign.shifts.Count ? campaign.shifts[index] : null;
        }

        private void SetupShift()
        {
            if (shift == null || DiaryUI.Instance == null || GameUIController.Instance == null || GameUIController.Instance.TaskListWindow == null) {
                Debug.LogWarning("GameController: no valid shift/campaign/UI, running without shift flow.");
                return;
            }

            SceneContext context = SceneContext.Gather(shift);
            tasks = shift.tasks.Where(t => t != null).Select(t => t.CreateInstance(context)).ToList();
            IEnumerable<string> visible = tasks.Where(t => !t.Data.hidden).Select(t => t.Data.displayName);
            GameUIController.Instance.TaskListWindow.SetBriefing(shift.captainComment, visible);
        }

        /// <summary>Called by the end-of-shift interactable.</summary>
        public void FinishShift()
        {
            if (shift == null || flowState != FlowState.Playing) return;
            if (ShiftGradeUI.Instance == null) {
                Debug.LogError("GameController: assign a ShiftGradeUI before ending the shift.", this);
                return;
            }
            if (!ShiftGradeUI.Instance.Show(tasks)) return;

            gameEnded = true;
            flowState = FlowState.Grade;
            LockPlayerControl();
        }

        private void AdvanceShift()
        {
            ConsistentData data = ConsistentData.Instance;
            CampaignScenario campaign = data != null ? data.campaign : null;
            int next = (data != null ? data.currentShiftIndex : 0) + 1;

            if (campaign != null && next < campaign.shifts.Count) {
                data.currentShiftIndex = next;
                data.SaveData();
                SceneController.Instance.LoadPlayScene();
                return;
            }

            if (data != null) {
                data.currentShiftIndex = 0;
                data.SaveData();
            }
            SceneController.Instance.LoadMainMenuScene();
        }


        private void Update()
        {
            if (hitstopStartTime > 0f) {
                if (GenericUtils.TimeElapsed(hitstopStartTime, hitstopDuration, 1 / Time.timeScale)) {
                    Time.timeScale /= hitstopSlowdown;
                    hitstopStartTime = -1f;
                    hitstopDuration = -1f;
                }
            }
        }


        public override void PauseTime()
        {
            base.PauseTime();
            LockPlayerControl();
        }


        public override void ContinueTime()
        {
            base.ContinueTime();
            UnlockPlayerControl();
        }

        public override void LockPlayerControl()
        {
            PlayerController.Instance.InputLocked = true;
        }

        public override void UnlockPlayerControl()
        {
            PlayerController.Instance.InputLocked = false;
        }

        public void KillPlayer()
        {
            if (PlayerController.Instance == null || !PlayerController.Instance.TryGetComponent(out Actor player)) {
                Debug.LogError("GameController: cannot kill the player because the player actor is missing.", this);
                return;
            }

            player.Die();
        }

        /// <summary>Call before killing the player to use the ending scene instead of restarting.</summary>
        public void SetGameoverOnPlayerDeath()
        {
            loadGameoverOnPlayerDeath = true;
        }

        public void OnPlayerDied()
        {
            gameEnded = true;
            LockPlayerControl();
            bool showEnding = loadGameoverOnPlayerDeath;
            StartCoroutine(Shared.GenericUtils.ExecuteDelayed(() => {
                if (showEnding) SceneController.Instance.LoadGameoverScene();
                else SceneController.Instance.LoadPlayScene();
            }, 2f));
        }

        public void ApplyHitstop(float duration)
        {
            if (duration == 0) {
                return;
            }
            //If hitstop is already happening, reset it
            if (hitstopStartTime > 0f) {
                if (duration > hitstopDuration - (Time.time - hitstopStartTime)) {
                    hitstopDuration = duration;
                    hitstopStartTime = Time.time;
                }
            } else {
                hitstopStartTime = Time.time;
                hitstopDuration = duration;
                Time.timeScale *= hitstopSlowdown;
            }
        }

        public void LoadMainMenu()
        {
            gameEnded = true;
            LockPlayerControl();
            SceneController.Instance.LoadMainMenuScene();
        }
        
        public void LoadGameover()
        {
            gameEnded = true;
            LockPlayerControl();
            SceneController.Instance.LoadGameoverScene();
        }

        public void ExitGame()
        {
            gameEnded = true;
            LockPlayerControl();
            SceneController.Instance.ExitGame();
        }

    }
}