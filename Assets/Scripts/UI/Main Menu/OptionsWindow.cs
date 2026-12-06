using Shared;
using UnityEngine;
using UnityEngine.UI;


public class OptionsWindow : Window
{
    [SerializeField] private Toggle crtToggle;
    [SerializeField] private Toggle bordersToggle;
    [SerializeField] private InternalResolutionSelector _internalResolutionSelector;
    [SerializeField] private ResolutionSelector _resolutionSelector;
    [SerializeField] private FpsSelector _fpsSelector;

    private Animator _animator;
    // Start is called before the first frame update

    // Start is called before the first frame update
    public override void InitializeWindow(bool inGameplayScene)
    {
        base.InitializeWindow(inGameplayScene);
        _animator = GetComponent<Animator>();
        Debug.Log("Animator initialized for OptionsWindow: " + (_animator != null ? "Success" : "Failed"));
    }

    protected override void OnOpen()
    {
        gameObject.SetActive(true);
        Debug.Log("Animator value: " + (_animator != null ? _animator.enabled.ToString() : "Animator is null"));
        _animator.SetBool("VISIBLE", true);

        //crtToggle.isOn = CameraController.Instance.CrtOn;
        //if(ScreenBorders.Instance != null)
        //    bordersToggle.isOn = ScreenBorders.Instance.BordersOn;

        _resolutionSelector.ResetSelectedResolution();
        _internalResolutionSelector.ResetSelection();
        _fpsSelector.ResetSelection();
    }


    protected override void OnClose()
    {
        _internalResolutionSelector.ApplyCurrent();
        _resolutionSelector.ApplyCurrent();
        _fpsSelector.ApplyCurrent();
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
