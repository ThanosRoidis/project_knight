using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>A generic Selectable whose option name changes color when selected.</summary>
public class MenuSelectable : Selectable, ISubmitHandler
{
    [SerializeField] private OptionNameStyle optionName = new OptionNameStyle();

    protected override void OnEnable()
    {
        base.OnEnable();
        optionName.Initialize(this);
    }

    public override void OnSelect(BaseEventData eventData)
    {
        base.OnSelect(eventData);
        optionName.SetSelected(true);
    }

    public override void OnDeselect(BaseEventData eventData)
    {
        base.OnDeselect(eventData);
        optionName.SetSelected(false);
    }

    public virtual void OnSubmit(BaseEventData eventData) { }
}