using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuSelectable : Selectable
{
    [Header("Visuals")]
    [SerializeField] private GameObject selectedVisual;

    protected bool IsSelected =>
        EventSystem.current != null &&
        EventSystem.current.currentSelectedGameObject == gameObject;

    protected override void OnEnable()
    {
        base.OnEnable();
        UpdateVisual();
    }

    public override void OnSelect(BaseEventData eventData)
    {
        base.OnSelect(eventData);
        UpdateVisual();
    }

    public override void OnDeselect(BaseEventData eventData)
    {
        base.OnDeselect(eventData);
        UpdateVisual();
    }

    protected virtual void UpdateVisual()
    {
        if (selectedVisual != null)
            selectedVisual.SetActive(IsSelected);
    }
}