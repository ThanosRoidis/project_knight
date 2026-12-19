using UnityEngine;

public class NamedAimable : MonoBehaviour, IAimable
{
    [SerializeField, InspectorName("Name")] private string aimName;

    public string AimName => aimName;

    public void SetAimed(bool aimed)
    {
        if (aimed) {
            InteractableUI.Instance?.ShowName(this);
        } else {
            InteractableUI.Instance?.Hide(this);
        }
    }

    private void OnDisable()
    {
        InteractableUI.Instance?.Hide(this);
    }
}
