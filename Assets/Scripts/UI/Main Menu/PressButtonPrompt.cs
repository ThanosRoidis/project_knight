using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Template;
using TMPro;

public class PressButtonPrompt : MonoBehaviour, ISubmitHandler
{
    private PlayerInput controls;
    private Button button;
    [SerializeField] private Animator animator;

    private bool connecting;

    // Start is called before the first frame update
    void Awake()
    {
        button = GetComponent<Button>();
        controls = new PlayerInput();
        controls.UI.Any.performed += context => {
            button.Select();
        };
        connecting = false;
    }

    public async void OnSubmit(BaseEventData eventData)
    {
        if (!connecting) {
            connecting = true;
            Destroy(gameObject);
            MainMenuController.Instance.ShowMenuWindow();
            connecting = false;
        }
    }

    public void OnEnable()
    {
        animator.SetBool("SHOW", true);
        animator.Update(0);
        controls.Enable();
    }
    public void OnDisable()
    {
        controls.Disable();
    }
}
