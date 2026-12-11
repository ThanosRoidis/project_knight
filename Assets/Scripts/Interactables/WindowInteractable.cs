using System.Collections;
using UnityEngine;

public class WindowInteractable : Interactable
{
    [Header("Window Sashes")]
    [SerializeField] private Transform leftSide;
    [SerializeField] private Transform rightSide;
    [SerializeField] private bool startsOpen;

    [Header("Window Rotation")]
    [SerializeField] private float leftOpenAngle = -90f;
    [SerializeField] private float rightOpenAngle = 90f;
    [SerializeField] private float rotationDuration = 0.5f;

    [Header("Window Interaction Text")]
    [SerializeField] private string openWindowText = "Open Window";
    [SerializeField] private string closeWindowText = "Close Window";

    [Header("Window Audio")]
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;

    private bool isOpen;
    private bool isRotating;
    private Quaternion leftClosedRotation;
    private Quaternion rightClosedRotation;
    private Coroutine rotateCoroutine;

    protected override void Awake()
    {
        base.Awake();

        if (leftSide != null) leftClosedRotation = leftSide.localRotation;
        if (rightSide != null) rightClosedRotation = rightSide.localRotation;

        isOpen = startsOpen;
        if (isOpen) {
            if (leftSide != null) leftSide.localRotation = GetOpenRotation(leftClosedRotation, leftOpenAngle);
            if (rightSide != null) rightSide.localRotation = GetOpenRotation(rightClosedRotation, rightOpenAngle);
        }

        interactDuration = 0f;
        UpdateInteractPrompt();
    }

    protected override AudioClip GetInteractClip()
    {
        if (isRotating) return null;
        return isOpen ? closeClip : openClip;
    }

    public override void OnInteract()
    {
        if (isRotating) return;

        if (rotateCoroutine != null) StopCoroutine(rotateCoroutine);
        rotateCoroutine = StartCoroutine(RotateRoutine(!isOpen));
    }

    private IEnumerator RotateRoutine(bool open)
    {
        isRotating = true;

        Quaternion leftTarget = open ? GetOpenRotation(leftClosedRotation, leftOpenAngle) : leftClosedRotation;
        Quaternion rightTarget = open ? GetOpenRotation(rightClosedRotation, rightOpenAngle) : rightClosedRotation;
        Quaternion leftStart = leftSide != null ? leftSide.localRotation : Quaternion.identity;
        Quaternion rightStart = rightSide != null ? rightSide.localRotation : Quaternion.identity;

        float elapsed = 0f;
        while (rotationDuration > 0f && elapsed < rotationDuration) {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / rotationDuration);
            if (leftSide != null) leftSide.localRotation = Quaternion.Slerp(leftStart, leftTarget, t);
            if (rightSide != null) rightSide.localRotation = Quaternion.Slerp(rightStart, rightTarget, t);
            yield return null;
        }

        if (leftSide != null) leftSide.localRotation = leftTarget;
        if (rightSide != null) rightSide.localRotation = rightTarget;

        isOpen = open;
        isRotating = false;
        rotateCoroutine = null;
        UpdateInteractPrompt();
    }

    private static Quaternion GetOpenRotation(Quaternion closed, float angle)
    {
        return closed * Quaternion.Euler(0f, angle, 0f);
    }

    private void UpdateInteractPrompt()
    {
        interactText = isOpen ? closeWindowText : openWindowText;

        if (IsTargeted) {
            InteractableUI.Instance?.Show(this);
        }
    }
}
