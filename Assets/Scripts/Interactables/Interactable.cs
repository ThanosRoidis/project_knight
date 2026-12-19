using UnityEngine;

public abstract class Interactable : MonoBehaviour, IAimable
{
    [Header("Interaction")]
    [SerializeField, InspectorName("Name")] private string aimName;
    [SerializeField] protected string interactText = "Interact";
    [SerializeField] private Color interactTextColor = Color.white;
    [SerializeField] protected float interactDuration;
    [SerializeField] protected bool resetProgressOnStop = true;

    [Header("Audio")]
    [SerializeField] protected AudioClip interactClip;

    private bool isTargeted;
    private bool isInteracting;
    private float interactionElapsed;

    public string AimName => aimName;
    public string InteractText => interactText;
    public virtual Color InteractTextColor => interactTextColor;
    public bool HasInteractDuration => interactDuration > 0f;
    public bool IsTargeted => isTargeted;
    public bool IsInteracting => isInteracting;
    public float ProgressNormalized => interactDuration <= 0f ? 1f : Mathf.Clamp01(interactionElapsed / interactDuration);

    protected virtual bool CanInteract => true;

    protected virtual void Awake()
    {
    }

    protected virtual void Update()
    {
        if (!isInteracting) return;

        if (interactDuration <= 0f) {
            CompleteInteraction();
            return;
        }

        interactionElapsed += Time.deltaTime;
        UpdateProgressUI(ProgressNormalized);

        if (interactionElapsed >= interactDuration) {
            CompleteInteraction();
        }
    }

    protected virtual void OnDisable()
    {
        isTargeted = false;
        isInteracting = false;
        interactionElapsed = 0f;

        InteractableUI ui = InteractableUI.Instance;
        if (ui == null) return;

        ui.Hide(this);
        ui.SetProgress(this, 0f);
    }

    public void SetAimed(bool aimed)
    {
        SetTargeted(aimed);
    }

    public void SetTargeted(bool targeted)
    {
        isTargeted = targeted;

        if (!isTargeted) {
            StopInteraction();
            InteractableUI.Instance?.Hide(this);
            return;
        }

        RefreshInteractionAvailability();
    }

    protected void RefreshInteractionAvailability()
    {
        if (!CanInteract) {
            StopInteraction();
            InteractableUI.Instance?.Hide(this);
            return;
        }

        if (!isTargeted) return;

        InteractableUI ui = InteractableUI.Instance;
        if (ui == null) return;

        ui.Show(this);
        ui.SetProgress(this, ProgressNormalized);
    }

    public void Interact()
    {
        StartInteraction();
    }

    public void StartInteraction()
    {
        if (!isTargeted || isInteracting || !CanInteract) return;

        isInteracting = true;

        if (interactDuration <= 0f) {
            CompleteInteraction();
        }
    }

    public void StopInteraction()
    {
        if (!isInteracting && !resetProgressOnStop) return;

        isInteracting = false;

        if (resetProgressOnStop) {
            interactionElapsed = 0f;
            UpdateProgressUI(0f);
        }
    }

    public abstract void OnInteract();

    protected virtual AudioClip GetInteractClip()
    {
        return interactClip;
    }

    private void CompleteInteraction()
    {
        isInteracting = false;
        interactionElapsed = 0f;
        UpdateProgressUI(1f);
        Shared.AudioController.Instance?.PlaySFXAt(GetInteractClip(), transform.position);
        OnInteract();

        if (isTargeted && CanInteract) {
            UpdateProgressUI(0f);
        }
    }

    private void UpdateProgressUI(float normalized)
    {
        if (CanInteract) InteractableUI.Instance?.SetProgress(this, normalized);
    }
}
