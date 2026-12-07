using Shared;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game
{
    /// <summary>
    /// Show a pause window that pauses the game and shows the quests. Can only be used in the Overworld Scene
    /// </summary>
    public class PauseWindow : Shared.Window
    {
        private Animator _animator;
        private int _closedFrame = -1;

        /// <summary>True if the window was closed during the current frame (e.g. by Cancel sharing the same button as Pause).</summary>
        public bool ClosedThisFrame => _closedFrame == Time.frameCount;


        // Start is called before the first frame update
        public override void InitializeWindow(bool inGameplayScene)
        {
            base.InitializeWindow(inGameplayScene);
            _animator = GetComponent<Animator>();
        }


        protected override void OnOpen()
        {
            gameObject.SetActive(true);
            _animator.SetBool("VISIBLE", true);
        }


        protected override void OnClose()
        {
            _closedFrame = Time.frameCount;
            _animator.SetBool("VISIBLE", false);
        }


        public void Continue()
        {
            Close();
        }

        public void OpenOptions()
        {
            Close();
            GameUIController.Instance.OptionsWindow.Open(reopen: false);
        }

        public void Exit()
        {
            Close();
            GameController.Instance?.LoadMainMenu();
        }


        public override void UnfocusChild(GameObject childGO)
        {
            Close();
        }


    }
}