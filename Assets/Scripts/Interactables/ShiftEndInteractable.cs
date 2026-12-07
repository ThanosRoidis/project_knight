using UnityEngine;
using Game;

/// <summary>Place on the captain's room door (or any object) to end the current shift when interacted with.</summary>
public class ShiftEndInteractable : Interactable
{
    protected override void Awake()
    {
        base.Awake();
        if (interactText == "Interact") interactText = "End Shift";
    }

    public override void OnInteract()
    {
        GameController.Instance?.FinishShift();
    }
}
