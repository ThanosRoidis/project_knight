using UnityEngine;
using UnityEngine.UI;

namespace Shared
{
    /// <summary>
    /// Note: Only have this gameobject in the main menu and then it is transferred between scenes
    /// </summary>
    public class ScreenBorders : Singleton<ScreenBorders>
    {

        private bool bordersOn;
        [SerializeField] private GameObject borderLeft;
        [SerializeField] private GameObject borderRight;
        [SerializeField] private ScreenBordersSkin defaultSkin;

        public bool BordersOn { get => bordersOn; private set => bordersOn = value; }

        // Start is called before the first frame update
        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(this.gameObject);
            bordersOn = BaseGameOptions.Instance.screenBorders;
            if (defaultSkin != null) {
                SetSkin(defaultSkin);
            }
            SetScreenBorders(bordersOn, true);
        }

        public void SetScreenBorders(bool isOn, bool redrawCamera = true)
        {
            BordersOn = isOn;
            borderLeft.SetActive(isOn);
            borderRight.SetActive(isOn);
            //if (redrawCamera)
            //    CameraController.Instance.RedrawCamera();
        }

        public void SetSkin(ScreenBordersSkin skin)
        {
            borderLeft.GetComponent<Image>().sprite = skin.imageLeft;
            borderRight.GetComponent<Image>().sprite = skin.imageRight;
        }
    }
}