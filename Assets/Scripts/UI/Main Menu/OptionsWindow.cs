using Shared;
using UnityEngine;
using UnityEngine.UI;


public class OptionsWindow : Window
{
    [SerializeField] private Toggle crtToggle;
    [SerializeField] private Toggle bordersToggle;
    [SerializeField] private ResolutionSelector _internalResolutionSelector;
    [SerializeField] private ResolutionSelector _resolutionSelector;

    private Animator _animator;
    // Start is called before the first frame update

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

        //crtToggle.isOn = CameraController.Instance.CrtOn;
        //if(ScreenBorders.Instance != null)
        //    bordersToggle.isOn = ScreenBorders.Instance.BordersOn;
        _resolutionSelector.ResetSelectedResolution();
    }


    protected override void OnClose()
    {
        BaseGameOptions.Instance.SaveToFile();
        _animator.SetBool("VISIBLE", false);
    }
    

    public override void UnfocusChild(GameObject childGO)
    {
        throw new System.NotImplementedException();
    }


    public void ToggleCRTFilter(Toggle toggle)
    {
        //Shared.CameraController.Instance.CrtOn = toggle.isOn;
    }


    public void ToggleBorders(Toggle toggle)
    {
        //if(Shared.ScreenBorders.Instance != null)
        //    Shared.ScreenBorders.Instance.SetScreenBorders(toggle.isOn);
    }

}
