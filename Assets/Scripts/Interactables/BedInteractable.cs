using UnityEngine;

public class BedInteractable : Interactable
{
    private enum BedState
    {
        Tidy,
        Messy,
    }
    [Header("Bed State")]
    [SerializeField] private BedState state = BedState.Tidy;

    [SerializeField] private GameObject messySheets;
    [SerializeField] private GameObject tidySheets;

    public bool IsMessy => state == BedState.Messy;
    protected override bool CanInteract => IsMessy;

    protected override void Awake()
    {
        base.Awake();

        if (messySheets == null || tidySheets == null) {
            Debug.LogError("Both messy and tidy sheets must be assigned.", this);
        }

        ApplyState();
    }

    public override void OnInteract()
    {
        if (IsMessy) SetMessy(false);
    }

    public void SetMessy(bool messy)
    {
        state = messy ? BedState.Messy : BedState.Tidy;
        ApplyState();
    }

    private void ApplyState()
    {
        if (messySheets != null) messySheets.SetActive(IsMessy);
        if (tidySheets != null) tidySheets.SetActive(!IsMessy);
        RefreshInteractionAvailability();
    }
}
