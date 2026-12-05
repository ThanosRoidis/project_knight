using Boxerino;
using Shared;
using System.Threading.Tasks;
using TMPro;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.UI;

namespace Template
{
    public class MainMenuController : BaseGameController
    {
        public static new MainMenuController Instance { get => (MainMenuController)BaseGameController.Instance; }

        [Header("Press Button Prompt")]
        [SerializeField] private GameObject gameLogo;
        [SerializeField] private Button pressButtonPrompt;
        [SerializeField] private float showPressButtonPromptDelay = 0.8f;

        private bool _onBootup; // First time entering main menu since game app launch

        protected override void Awake()
        {
            _onBootup = GameObject.FindGameObjectWithTag("SAVE_DATA") == null;
            base.Awake();
       }


        // Start is called before the first frame update
        protected void Start()
        {
            pressButtonPrompt.gameObject.SetActive(false);

            FadeImage.Instance.FadeClear();

            StartCoroutine(GenericUtils.ExecuteDelayed(() => {
                pressButtonPrompt.gameObject.SetActive(true);
                AudioController.Instance.PlayStageMusic();
            }, FadeImage.Instance.FadeClearDuration + showPressButtonPromptDelay));
        }

        public void ShowMenuWindow()
        {
            MainMenuUIController.Instance.ShowMainMenuWindow();
        }


        public void Continue()
        {
            StartPlayScene();
        }

        public void NewGame()
        {
            GameObject saveDataGO = Instantiate(initialSaveDataGO);
            saveData = saveDataGO.GetComponent<BaseConsistentData>();
            print("Creating new initial save data...");
            saveData.SaveData(); // save initial save data

            StartPlayScene();
        }


        private void StartPlayScene()
        {
            MainMenuUIController.Instance.CloseAllWindows();
            AudioController.Instance.StopStageMusic();
            SceneController.Instance.LoadPlayScene();
        }


        public void QuitGame()
        {
            MainMenuUIController.Instance.CloseAllWindows();
            AudioController.Instance.StopStageMusic();
            SceneController.Instance.ExitGame();
        }

        public override void LockPlayerControl()
        {
        }

        public override void UnlockPlayerControl()
        {
        }

    }
}