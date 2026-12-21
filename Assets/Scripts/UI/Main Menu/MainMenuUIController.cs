using Shared;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    public class MainMenuUIController : BaseUIController
    {
        public static new MainMenuUIController Instance { get => (MainMenuUIController)BaseUIController.Instance; }

        [Header("Main Menu")]
        [SerializeField] private MenuWindow _mainMenuWindow;
        [SerializeField] private Selectable continueMenuItem;
        [SerializeField] private Selectable newGameMenuItem;
        [SerializeField] private OptionsWindow _optionsWindow;



        public MenuWindow MainMenuWindow { get => _mainMenuWindow; }
        public OptionsWindow OptionsWindow { get => _optionsWindow; }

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