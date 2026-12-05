using Boxerino;
using Shared;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Template
{
    public class MainMenuUIController : UIController
    {
        public static new MainMenuUIController Instance { get => (MainMenuUIController)UIController.Instance; }

        [Header("Main Menu")]
        [SerializeField] private MenuWindow _mainMenuWindow;
        [SerializeField] private Selectable continueMenuItem;
        [SerializeField] private Selectable newGameMenuItem;
        [SerializeField] private OptionsWindow _optionsWindow;



        public MenuWindow MainMenuWindow { get => _mainMenuWindow; }
        public OptionsWindow OptionsWindow { get => _optionsWindow; }

        public override Window OpenedWindow
        {
            get => base.OpenedWindow;
            set {
                base.OpenedWindow = value;
            }
        }
        protected override void Awake()
        {
            windows = new List<Window> {
                _mainMenuWindow,
                _optionsWindow,
            };
            base.Awake();

        }

        // Called the first time it opens
        public void ShowMainMenuWindow()
        {
            GameObject preseletectedOption;
            if (!ConsistentData.SaveFileExists()) {
                continueMenuItem.gameObject.SetActive(false);
                preseletectedOption = newGameMenuItem.gameObject;
            } else {
                preseletectedOption = continueMenuItem.gameObject;
            }
            MainMenuWindow.DefaultSelection = preseletectedOption;
            MainMenuWindow.Open();


        }

    }
}