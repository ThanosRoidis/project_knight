using Shared;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;


public class OptionsWindow : Window
{
    private Animator _animator;
    // True if the user has pressed the Apply button, false if they have closed the window without applying changes
    private bool _changesSaved;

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

        _changesSaved = false;
        foreach (IGameSetting setting in GetComponentsInChildren<IGameSetting>(true))
            setting.LoadSetting();
    }


    protected override void OnClose()
    {
        // Closing without pressing Apply reverts every setting to the saved value
        if (!_changesSaved) {
            foreach (IGameSetting setting in GetComponentsInChildren<IGameSetting>(true))
                setting.ResetSetting();
        }
        _changesSaved = false;
        _animator.SetBool("VISIBLE", false);
    }
    

    public override void UnfocusChild(GameObject childGO)
    {
        throw new System.NotImplementedException();
    }


    public void ApplyChanges()
    {
        foreach (IGameSetting setting in GetComponentsInChildren<IGameSetting>(true))
            setting.SaveSetting();
        BaseGameOptions.Instance.SaveToFile();
        _changesSaved = true;
        Close();
    }
}
