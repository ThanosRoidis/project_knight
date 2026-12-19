using System.Collections;
using UnityEngine;
using Game;

public class DoorInteractable : Interactable
{
    private enum DoorState
    {
        Normal,
        Locked,
        Broken
    }

    [Header("Door State")]
    [SerializeField] private DoorState state = DoorState.Normal;
    [SerializeField] private bool startsOpen;
    [Tooltip("Key required when this door is locked.")]
    [SerializeField] private Key requiredKey;

    [Header("Door Rotation")]
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float rotationDuration = 0.35f;

    [Header("Door Interaction Text")]
    [SerializeField] private string openDoorText = "Open Door";
    [SerializeField] private string closeDoorText = "Close Door";
    [SerializeField] private string lockedDoorText = "Locked Door";
    [SerializeField] private string repairDoorText = "Repair Door";
    [SerializeField] private string brokenDoorText = "Broken Door";
    [SerializeField] private Color lockedOrBrokenTextColor = Color.gray;

    [Header("Door Audio (interactClip is used for repair)")]
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;

    [Header("Door Repair")]
    [SerializeField] private float repairDuration = 1.5f;

    private bool isOpen;
    private bool isRotating;
    private Quaternion closedRotation;
    private Coroutine rotateCoroutine;

    public bool IsLocked => state == DoorState.Locked;
    public bool IsBroken => state == DoorState.Broken;
    public bool IsClosed => !isOpen && !isRotating;
    public override Color InteractTextColor => IsLocked || IsBroken ? lockedOrBrokenTextColor : base.InteractTextColor;
    public event System.Action<DoorInteractable> StateChanged;

    private static bool CanRepair => GameController.Instance == null || GameController.Instance.CanRepairDoors;
    private bool CanOpenLocked => HasRequiredKey(GameController.Instance != null ? GameController.Instance.CurrentShift : null);

    /// <summary>Without a shift, configured locked doors remain accessible.</summary>
    public bool HasRequiredKey(ShiftData shift)
    {
        return requiredKey != null && (shift == null || (shift.keys != null && shift.keys.Contains(requiredKey)));
    }

    /// <summary>True if the door state blocks passage under the given shift abilities.</summary>
    public bool IsBlocked(bool canRepair, ShiftData shift)
    {
        return (IsLocked && !HasRequiredKey(shift)) || (IsBroken && !canRepair);
    }

    public void RefreshState()
    {
        ApplyState();
    }

    public void SetNormal()
    {
        if (state != DoorState.Normal) SetState(DoorState.Normal);
    }

    public void SetBroken(bool broken)
    {
        if (IsLocked) return;
        SetState(broken ? DoorState.Broken : DoorState.Normal);
    }

    protected override void Awake()
    {
        base.Awake();

        closedRotation = transform.localRotation;
        isOpen = startsOpen;

        if (IsLocked && requiredKey == null) {
            Debug.LogWarning("DoorInteractable: locked door has no required key assigned.", this);
        }

        if (isOpen) {
            transform.localRotation = GetOpenRotation();
        }

        ApplyState();
    }

    protected override AudioClip GetInteractClip()
    {
        if (isRotating) return null;

        switch (state) {
            case DoorState.Normal:
                return isOpen ? closeClip : openClip;
            case DoorState.Locked:
                return CanOpenLocked ? (isOpen ? closeClip : openClip) : null;
            default:
                return base.GetInteractClip();
        }
    }

    public override void OnInteract()
    {
        if (isRotating) return;

        switch (state) {
            case DoorState.Locked:
                if (CanOpenLocked) ToggleDoor();
                return;
            case DoorState.Broken:
                if (CanRepair) SetState(DoorState.Normal);
                return;
            case DoorState.Normal:
                ToggleDoor();
                return;
        }
    }

    private void ToggleDoor()
    {
        Quaternion targetRotation = isOpen ? closedRotation : GetOpenRotation();

        if (rotateCoroutine != null) {
            StopCoroutine(rotateCoroutine);
        }

        rotateCoroutine = StartCoroutine(RotateDoorRoutine(targetRotation));
    }

    private IEnumerator RotateDoorRoutine(Quaternion targetRotation)
    {
        isRotating = true;

        Quaternion startRotation = transform.localRotation;

        if (rotationDuration <= 0f) {
            transform.localRotation = targetRotation;
        }
        else {
            float elapsed = 0f;

            while (elapsed < rotationDuration) {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / rotationDuration);
                transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, t);
                yield return null;
            }

            transform.localRotation = targetRotation;
        }

        isOpen = !isOpen;
        isRotating = false;
        rotateCoroutine = null;
        UpdateInteractPrompt();
    }

    private Quaternion GetOpenRotation()
    {
        return closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }

    private void SetState(DoorState newState)
    {
        state = newState;
        ApplyState();
        StateChanged?.Invoke(this);
    }

    private void ApplyState()
    {
        switch (state) {
            case DoorState.Normal:
                interactDuration = 0f;
                break;
            case DoorState.Locked:
                interactDuration = 0f;
                break;
            case DoorState.Broken:
                interactDuration = CanRepair ? Mathf.Max(0f, repairDuration) : 0f;
                break;
        }

        UpdateInteractPrompt();
    }

    private void UpdateInteractPrompt()
    {
        switch (state) {
            case DoorState.Normal:
                interactText = isOpen ? closeDoorText : openDoorText;
                break;
            case DoorState.Locked:
                interactText = CanOpenLocked ? (isOpen ? closeDoorText : openDoorText) :
                    requiredKey != null ? $"{lockedDoorText} (Requires {requiredKey.name})" : lockedDoorText;
                break;
            case DoorState.Broken:
                interactText = CanRepair ? repairDoorText : brokenDoorText;
                break;
        }

        if (IsTargeted) {
            InteractableUI.Instance?.Show(this);
        }
    }
}
