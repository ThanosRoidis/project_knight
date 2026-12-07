using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>A Unity Toggle whose option name changes color when selected.</summary>
public class MenuToggle : Toggle
{
    [SerializeField] private OptionNameStyle optionName = new OptionNameStyle();

    protected override void OnEnable()
    {
        base.OnEnable();
        optionName.Initialize(this);
        if (Application.isPlaying)
            onValueChanged.AddListener(ValueChanged);
    }

    protected override void OnDisable()
    {
        onValueChanged.RemoveListener(ValueChanged);
        base.OnDisable();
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

    /// <summary>Override to define behavior from code when the value changes.</summary>
    protected virtual void ValueChanged(bool value) { }
}
