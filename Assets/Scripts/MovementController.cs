using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Actor))]
public class MovementController : MonoBehaviour
{
    [System.Serializable]
    private struct MovementParams
    {
        public float speed;
        public float acceleration;
        public float deceleration;
    }

    [Header("Movement")]
    [SerializeField] private MovementParams forwardMovementParams = new MovementParams { speed = 5f, acceleration = 18f, deceleration = 22f };
    [SerializeField] private MovementParams backwardMovementParams = new MovementParams { speed = 4f, acceleration = 16f, deceleration = 20f };
    [SerializeField] private MovementParams strafeMovementParams = new MovementParams { speed = 4.5f, acceleration = 17f, deceleration = 21f };
    [SerializeField] private MovementParams attackingMovementParams = new MovementParams { speed = 2.75f, acceleration = 12f, deceleration = 16f };
    [SerializeField] private MovementParams defendingMovementParams = new MovementParams { speed = 2.75f, acceleration = 12f, deceleration = 16f };

    [Header("Controller")]
    [SerializeField] private float gravity = -9.8f;
    [SerializeField] private float jumpHeight = 1.2f;

    private CharacterController characterController;
    private Actor actor;
    private CombatController combatController;
    private Vector3 playerVelocity;
    private Vector3 movementInput;
    private Vector3 currentLocalVelocity;
    private Vector3 impulseVelocity;
    private float impulseDecay;

    public bool IsMoving => currentLocalVelocity.sqrMagnitude > 0.001f;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        actor = GetComponent<Actor>();
        combatController = GetComponent<CombatController>();
    }

    public void AddImpulse(Vector3 direction, float force, float duration)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude <= 0.0001f || force <= 0f) return;

        impulseVelocity = direction.normalized * force;
        impulseDecay = force / Mathf.Max(0.01f, duration);
    }

    public void SetMovementInput(Vector2 input)
    {
        movementInput.x = input.x;
        movementInput.y = 0f;
        movementInput.z = input.y;
    }

    public bool CanJump()
    {
        return characterController.isGrounded && !combatController.IsAttacking;
    }

    public void Jump()
    {
        playerVelocity.y = Mathf.Sqrt(jumpHeight * -3.0f * gravity);

    }

    public void TickMovement(float deltaTime)
    {
        bool isGrounded = characterController.isGrounded;

        if (isGrounded && playerVelocity.y < 0f) {
            playerVelocity.y = -2f;
        }

        MovementParams activeMovementParams = GetActiveMovementParams();
        Vector3 targetLocalVelocity = GetTargetLocalVelocity(activeMovementParams);

        float movementDelta = movementInput.sqrMagnitude > 0.0001f
            ? activeMovementParams.acceleration
            : activeMovementParams.deceleration;

        currentLocalVelocity = Vector3.MoveTowards(currentLocalVelocity, targetLocalVelocity, movementDelta * deltaTime);
        impulseVelocity = Vector3.MoveTowards(impulseVelocity, Vector3.zero, impulseDecay * deltaTime);
        characterController.Move((transform.TransformDirection(currentLocalVelocity) + impulseVelocity) * deltaTime);

        playerVelocity.y += gravity * deltaTime;
        characterController.Move(playerVelocity * deltaTime);

        actor.UpdateLocomotionAnimation(IsMoving);
    }

    private MovementParams GetActiveMovementParams()
    {
        if (combatController != null && combatController.IsAttacking) {
            return attackingMovementParams;
        }
        if (combatController != null && combatController.IsDefending) {
            return defendingMovementParams;
        }


        float absForward = Mathf.Abs(movementInput.z);
        float absStrafe = Mathf.Abs(movementInput.x);

        if (absForward >= absStrafe && movementInput.z > 0f) {
            return forwardMovementParams;
        }

        if (absForward >= absStrafe && movementInput.z < 0f) {
            return backwardMovementParams;
        }

        return strafeMovementParams;
    }

    private Vector3 GetTargetLocalVelocity(MovementParams activeMovementParams)
    {
        if (activeMovementParams.speed <= 0f) {
            return Vector3.zero;
        }

        float targetX = movementInput.x * activeMovementParams.speed;
        float targetZ = movementInput.z * activeMovementParams.speed;

        return new Vector3(targetX, 0f, targetZ);
    }
}
