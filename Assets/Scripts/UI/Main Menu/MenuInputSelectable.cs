using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuInputSelectable : MenuSelectable, ISubmitHandler
{
    [Header("Input")]
    [SerializeField] private TMP_InputField inputField;

    private bool isEditing;

    protected override void OnEnable()
    {
        base.OnEnable();

        inputField.interactable = false;
        isEditing = false;

        inputField.onEndEdit.AddListener(ExitEditMode);
    }

    protected override void OnDisable()
    {
        inputField.onEndEdit.RemoveListener(ExitEditMode);

        base.OnDisable();
    }

    public void OnSubmit(BaseEventData eventData)
    {
        if (isEditing)
            return;

        EnterEditMode();
    }

    private void EnterEditMode()
    {
        isEditing = true;

        inputField.interactable = true;

        EventSystem.current.SetSelectedGameObject(inputField.gameObject);

        inputField.Select();
        inputField.ActivateInputField();
    }

    private void ExitEditMode(string value)
    {
        if (!isEditing)
            return;

        isEditing = false;

        inputField.interactable = false;

        // Return selection to this row.
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public string GetValue()
    {
        return inputField.text;
    }

    public void SetValue(string value)
    {
        inputField.text = value;
    }
}