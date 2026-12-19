using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class TidyInteractable : Interactable
{
    private enum TidyState
    {
        Tidy,
        Messy,
    }

    [Header("Tidy Group")]
    [Tooltip("Tasks assigned this group can select this object.")]
    [SerializeField] private TidyGroup group;

    [Header("Tidy State")]
    [SerializeField] private TidyState state = TidyState.Tidy;
    [Tooltip("Optional visual or group shown when untidy. Keep this component outside the group.")]
    [FormerlySerializedAs("messySheets")]
    [SerializeField] private GameObject messyObject;
    [Tooltip("Optional visual or group shown when tidy. Keep this component outside the group.")]
    [FormerlySerializedAs("tidySheets")]
    [SerializeField] private GameObject tidyObject;
    [Tooltip("Optional scene actions applied whenever the object is made untidy.")]
    [SerializeField] private UnityEvent onMessy;
    [Tooltip("Optional scene actions applied whenever the object is made tidy.")]
    [SerializeField] private UnityEvent onTidy;

    public bool IsMessy => state == TidyState.Messy;
    protected override bool CanInteract => IsMessy;

    public bool BelongsTo(TidyGroup tidyGroup) => tidyGroup != null && group == tidyGroup;

    protected override void Awake()
    {
        base.Awake();
        if (group == null) Debug.LogWarning("Assign a tidy group so tasks can select this object.", this);
        ApplyState();
    }

    public override void OnInteract()
    {
        if (IsMessy) SetMessy(false);
    }

    public void SetMessy(bool messy)
    {
        state = messy ? TidyState.Messy : TidyState.Tidy;
        ApplyState();
    }

    private void ApplyState()
    {
        if (messyObject != null) messyObject.SetActive(IsMessy);
        if (tidyObject != null) tidyObject.SetActive(!IsMessy);
        if (IsMessy) onMessy?.Invoke();
        else onTidy?.Invoke();
        RefreshInteractionAvailability();
    }
}
