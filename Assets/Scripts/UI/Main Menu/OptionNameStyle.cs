using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Name label of an option row. Sets the text and tints it depending on whether the owning
/// selectable is selected. Embed it as a serialized field in any selectable UI element.
/// </summary>
[Serializable]
public class OptionNameStyle
{
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private string text;
    [SerializeField] private Color selectedColor = Color.white;
    [SerializeField] private Color deselectedColor = new Color(0.6f, 0.6f, 0.6f, 1f);

    public void Initialize(Component owner)
    {
        if (label == null)
            label = owner.GetComponentInChildren<TextMeshProUGUI>(true);
        if (label == null)
            return;

        if (!string.IsNullOrEmpty(text))
            label.text = text;

        bool selected = EventSystem.current != null &&
                        EventSystem.current.currentSelectedGameObject == owner.gameObject;
        SetSelected(selected);
    }

    public void SetSelected(bool selected)
    {
        if (label != null)
            label.CrossFadeColor(selected ? selectedColor : deselectedColor, 0f, true, true);
    }
}
