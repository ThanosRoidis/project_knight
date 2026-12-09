using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Shared;


namespace Game
{
    public class GameController : Shared.BaseGameController
    {
        public static new GameController Instance { get => (GameController)BaseGameController.Instance; }

        [SerializeField] private int targetFPS = 30;
        [SerializeField] private float hitstopSlowdown = 0.01f;
        [SerializeField] private List<GameObject> enemyGroups;
        private Dictionary<string, GameObject> tag2enemyGroup;
        private float hitstopStartTime;
        private float hitstopDuration;

        private enum FlowState
        {
            None,
            Diary,
            FadingIn,
            Briefing,
            Playing,
            Grade,
            Ending
        }

        private ShiftData shift;
        private List<TaskInstance> tasks = new List<TaskInstance>();
        private FlowState flowState = FlowState.None;

        /// <summary>Whether broken doors can be repaired in the current shift (always true without a shift flow).</summary>
        public bool CanRepairDoors => shift == null || shift.canRepairDoors;
        /// <summary>Whether locked doors can be opened in the current shift (always true without a shift flow).</summary>
        public bool CanOpenLockedDoors => shift == null || shift.canOpenLockedDoors;

        /// <summary>When a shift flow is active, the intro fade is triggered by the flow (after the diary), not by SceneController.</summary>
        public override bool HandlesFadeIntro => GetCurrentShift() != null && DiaryUI.Instance != null && TaskListUI.Instance != null;

        private InputMaster controls;
        protected override void Awake()
        {
            base.Awake();
            Application.targetFrameRate = BaseGameOptions.Instance != null ? BaseGameOptions.Instance.targetFps : targetFPS;
            hitstopStartTime = -1f;
            hitstopDuration = -1f;

            controls = new InputMaster();
            controls.UI.Progress.performed += ctx => Progress();
            AddToStartGameCallback(() => AudioController.Instance.PlayMusic());
        }

        protected virtual void Start()
        {
            LockPlayerControl();
            SetupShift();

            FadeImage.Instance.ExecuteOnClear += OnFadeCleared;

            if (shift != null) {
                // 1. Scene loads  2. Show the diary entry (screen is still faded out)
                flowState = FlowState.Diary;
                DiaryUI.Instance.Show(shift.day, shift.diaryEntry);
            }
        }
        void OnEnable()
        {
            controls.Enable();
        }

        void OnDisable()
        {
            controls.Disable();
        }

        /// <summary>
        /// Advances the shift flow (diary -> fade in -> task list -> gameplay, and the grade screen). Input is forwarded by PlayerController.
        /// </summary>
        public void Progress()
        {
            switch (flowState) {
                case FlowState.Diary:
                    // 3. Press continue (first reveals the full text, then closes)  4. FadeImage will clear
                    if (!DiaryUI.Instance.Advance()) break;
                    flowState = FlowState.FadingIn;
                    FadeImage.Instance.FadeClear();
                    break;
                case FlowState.Briefing:
                    // 6. Press continue  7. Assume control
                    TaskListUI.Instance.Hide();
                    flowState = FlowState.Playing;
                    StartGameplay();
                    break;
                case FlowState.Grade:
                    flowState = FlowState.Ending;
                    AdvanceShift();
                    break;
            }
        }

        private void OnFadeCleared()
        {
            if (shift == null) {
                StartGameplay();
                return;
            }

            if (flowState == FlowState.FadingIn) {
                // 5. Shift tasks are shown
                flowState = FlowState.Briefing;
                IEnumerable<string> visible = tasks.Where(t => !t.Data.hidden).Select(t => t.Data.displayName);
                TaskListUI.Instance.ShowBriefing(shift.captainComment, visible);
            }
        }

        public override void StartGameplay()
        {
            base.StartGameplay();
            UnlockPlayerControl();
        }

        private ShiftData GetCurrentShift()
        {
            ConsistentData data = ConsistentData.Instance;
            CampaignScenario campaign = data != null ? data.campaign : null;
            if (campaign == null) return null;
            int index = data.currentShiftIndex;
            return index >= 0 && index < campaign.shifts.Count ? campaign.shifts[index] : null;
        }

        private void SetupShift()
        {
            ShiftData current = GetCurrentShift();
            tag2enemyGroup = new Dictionary<string, GameObject>();
            foreach (GameObject group in enemyGroups) {
                tag2enemyGroup[group.tag] = group;
                group.SetActive(false);
            }


            if (current == null || DiaryUI.Instance == null || TaskListUI.Instance == null) {
                Debug.LogWarning("GameController: no valid shift/campaign/UI, running without shift flow.");
                return;
            }

            shift = current;
            SceneContext context = SceneContext.Gather(shift);
            tasks = shift.tasks.Where(t => t != null).Select(t => t.CreateInstance(context)).ToList();
        }

        public GameObject GetEnemyGroup(string tag)
        {
            if (tag2enemyGroup.TryGetValue(tag, out GameObject group)) return group;
            return null;
        }

        /// <summary>Called by the end-of-shift interactable.</summary>
        public void FinishShift()
        {
            if (shift == null || flowState != FlowState.Playing) return;
            flowState = FlowState.Grade;

            LockPlayerControl();

            float totalWeight = tasks.Sum(t => t.Data.weight);
            float score = totalWeight <= 0f ? 1f : tasks.Sum(t => t.Data.weight * t.Progress) / totalWeight;
            string grade = $"{Mathf.RoundToInt(score * 100f)}%";

            IEnumerable<string> results = tasks
                .Where(t => !t.Data.hidden)
                .Select(t => $"{t.Data.displayName}: {(t.IsComplete ? "Done" : $"{Mathf.RoundToInt(t.Progress * 100f)}%")}");

            TaskListUI.Instance.ShowGrade(grade, results);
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

        public void OnPlayerDied(Actor player)
        {
            LockPlayerControl();

            Camera cam = Camera.main;
            if (cam != null) {
                Transform camTransform = cam.transform;
                camTransform.SetParent(null, true);

                if (!camTransform.TryGetComponent(out BoxCollider col)) {
                    col = camTransform.gameObject.AddComponent<BoxCollider>();
                }
                col.size = new Vector3(0.3f, 0.3f, 0.3f);

                Rigidbody rb = camTransform.gameObject.AddComponent<Rigidbody>();
                rb.mass = 1f;
                rb.AddTorque(UnityEngine.Random.onUnitSphere * 2f, ForceMode.VelocityChange);
            }

            Destroy(player.gameObject);
            StartCoroutine(Shared.GenericUtils.ExecuteDelayed(() => {
                SceneController.Instance.LoadPlayScene();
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
            SceneController.Instance.LoadMainMenuScene();
        }
        public void ExitGame()
        {
            SceneController.Instance.ExitGame();
        }

    }
}