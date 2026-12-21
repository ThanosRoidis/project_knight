using Game;
using Shared;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    public class GameUIController : BaseUIController
    {
        public static new GameUIController Instance { get => (GameUIController)BaseUIController.Instance; }

        [SerializeField] private PauseWindow _pauseWindow;
        [SerializeField] private OptionsWindow _optionsWindow;
        [SerializeField] private TaskListUI _taskListWindow;



        public PauseWindow PauseWindow { get => _pauseWindow; }
        public OptionsWindow OptionsWindow { get => _optionsWindow; }
        public TaskListUI TaskListWindow { get => _taskListWindow; }


        protected override void Awake()
        {
            windows = new List<Window> {
                _pauseWindow,
                _optionsWindow,
                _taskListWindow,
            };
            base.Awake();

            controls.UI.Pause.performed += context => {
                if (GameController.Instance.GameIsOn && OpenedWindow == null && !PauseWindow.ClosedThisFrame) {
                    PauseWindow.Open();
                }
            };
        }
    }
}
