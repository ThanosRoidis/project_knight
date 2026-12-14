using UnityEngine;

public class MoveInteractable : Interactable
{
    [Header("Movement")]
    [Tooltip("World-space displacement from the position when interaction completes.")]
    [SerializeField] private Vector3 displacement;
    [Min(0f)] [SerializeField] private float movementDuration = 1f;

    private bool hasInteracted;
    private bool isMoving;
    private float movementElapsed;
    private Vector3 startPosition;
    private Vector3 targetPosition;

    protected override bool CanInteract => !hasInteracted;

    public override void OnInteract()
    {
        if (hasInteracted) return;

        hasInteracted = true;
        startPosition = transform.position;
        targetPosition = startPosition + displacement;
        RefreshInteractionAvailability();

        if (movementDuration <= 0f) {
            transform.position = targetPosition;
            return;
        }

        isMoving = true;
    }

    protected override void Update()
    {
        base.Update();

        if (!isMoving) return;

        movementElapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(movementElapsed / movementDuration);
        transform.position = Vector3.Lerp(startPosition, targetPosition, progress);
        if (progress >= 1f) isMoving = false;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = Application.isPlaying && hasInteracted ? startPosition : transform.position;
        Vector3 target = Application.isPlaying && hasInteracted ? targetPosition : origin + displacement;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(origin, target);
        Gizmos.DrawWireSphere(target, 0.1f);
    }
}
