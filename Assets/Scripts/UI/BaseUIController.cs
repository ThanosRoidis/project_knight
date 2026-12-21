using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Shared
{
    public class BaseUIController : Singleton<BaseUIController>
    {
        [SerializeField] protected bool _inGameplayScene;
        [SerializeField] protected Image transparencyImage;
        [SerializeField] protected ScreenBorders screenBordersPrefab;

        protected Window openedWindow;
        public virtual Window OpenedWindow { 
            get => openedWindow; 
            set {
                openedWindow = value;
            }
        }
        public Image TransparencyImage { get => transparencyImage; }


        [SerializeField] protected Volume crtFilterVolume;
        private bool crtOn;
        public bool CrtOn
        {
            get => crtOn; set {
                crtOn = value;
                if (crtFilterVolume != null) 
                    crtFilterVolume.enabled = crtOn;
            }
        }



        protected List<Window> windows;

        protected InputMaster controls;

        protected override void Awake()
        {
            base.Awake();
            windows ??= new List<Window>();

            foreach (var window in windows) {
                window?.InitializeWindow(_inGameplayScene);
            }

            if (BaseGameOptions.Instance.screenBorders) {
                SpawnScreenBorders();
            }

            CrtOn = BaseGameOptions.Instance.crtFilter;

            controls = new InputMaster();
            controls.UI.Cancel.performed += context => {
                if (OpenedWindow != null && OpenedWindow.CloseOnBack) {
                    OpenedWindow.Close(true);
                }
            };
        }

        /// <summary>Shows or hides the screen borders, creating them if they do not exist yet.</summary>
        public void SetScreenBorders(bool isOn)
        {
            if (isOn)
                SpawnScreenBorders();
            if (ScreenBorders.Instance != null)
                ScreenBorders.Instance.SetScreenBorders(isOn);
        }

        private void SpawnScreenBorders()
        {
            if (ScreenBorders.Instance != null || screenBordersPrefab == null)
                return;

            // There are two options for the screen borders prefab:
            // either it has a Canvas component and it needs to be instantiated without a parent,
            // or it is a regular UI object that needs to be instantiated as a child of the UIController's transform.
            if (screenBordersPrefab.GetComponent<Canvas>() == null) {
                Instantiate(screenBordersPrefab, transform);
            } else {
                Instantiate(screenBordersPrefab);
            }
        }

        public void CloseAllWindows()
        {
            // In case OpenedWindow is not be part of this.windows
            if (openedWindow != null) {
                openedWindow.Close(openParentWindow:false);
            }
            foreach (var window in windows) {
                if(window.Opened)
                    window.Close(openParentWindow: false);
            }
        }

        public void OnEnable()
        {
            controls.Enable();
        }
        public void OnDisable()
        {
            controls.Disable();
        }


        public static Vector2 ChildNormalizedToParentNormalized(RectTransform child, RectTransform parent, Vector2 normalized)
        {
            // Normalized -> child local space (relative to the child's pivot)
            Vector2 childLocal = Rect.NormalizedToPoint(child.rect, normalized);

            // Child local -> world -> parent local space
            Vector3 world = child.TransformPoint(childLocal);
            Vector2 parentLocal = parent.InverseTransformPoint(world);

            // Parent local -> normalized [0,1] of the parent rect
            return Rect.PointToNormalized(parent.rect, parentLocal);
        }
    }
}