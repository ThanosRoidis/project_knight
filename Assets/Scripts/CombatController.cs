using Shared;
using UnityEngine;

[RequireComponent(typeof(Actor))]
public class CombatController : MonoBehaviour
{
    public struct AttackContext
    {
        public Vector3 Origin;
        public Vector3 Direction;

        public AttackContext(Vector3 origin, Vector3 direction)
        {
            Origin = origin;
            Direction = direction;
        }
    }

    [Header("Attacking")]
    [SerializeField] private float attackDistance = 2f;
    [SerializeField] private float attackDuration = 0.5833333f;
    [SerializeField] private int attackDamage = 1;
    [SerializeField] private float attackDamageDelay = 0.2f;
    [SerializeField] private float attackResetDelay = 0.1f;
    [SerializeField] private float impactScale = 1f;
    [SerializeField] private float attackRadius = 0.1f;
    [SerializeField] private LayerMask attackLayer;

    [Header("References")]
    [SerializeField] private Transform attackOrigin;
    [SerializeField] private Transform attackDirection;
    [SerializeField] private AudioClip swordSwing;

    public bool IsAttacking => attacking;
    public bool IsDefending => defending;

    public float AttackDistance { get => attackDistance;}

    private const string ATTACK1 = "ATTACK_1";
    private const string ATTACK2 = "ATTACK_2";
    private const string DEFEND = "DEFEND";

    private Actor actor;
    private CharacterController characterController;

    private bool attacking = false;
    private bool defending = false;
    private bool readyToAttack = true;
    private int attackCount;

    private float attackResetTimer = 0.1f;
    private AttackContext currentAttackContext;

    void Awake()
    {
        actor = GetComponent<Actor>();
        characterController = GetComponent<CharacterController>();

        if (attackOrigin == null) {
            attackOrigin = actor.LookDirection;
        }

        if (attackDirection == null) {
            attackDirection = actor.LookDirection;
        }
        attackOrigin = actor.LookDirection;
        attackDirection = actor.LookDirection;
    }

    void OnEnable()
    {
        if (actor == null) actor = GetComponent<Actor>();
        actor.StaminaDepleted += OnStaminaDepleted;
    }

    void OnDisable()
    {
        actor.StaminaDepleted -= OnStaminaDepleted;
    }

    private void OnStaminaDepleted(Actor _)
    {
        StopDefend();
    }

    public void TickCombat(float deltaTime)
    {
        attackResetTimer -= deltaTime;
        if (!attacking && attackResetTimer <= 0f) {
            attackCount = 0;
            attackResetTimer = Mathf.Infinity;
        }
    }

    public AttackContext BuildAttackContextFromAimPoint(Vector3 worldAimPoint)
    {
        Vector3 origin = attackOrigin != null ? attackOrigin.position : transform.position;
        Vector3 fallbackDirection = attackDirection != null ? attackDirection.forward : transform.forward;
        Vector3 direction = worldAimPoint - origin;

        if (direction.sqrMagnitude <= 0.0001f) {
            direction = fallbackDirection;
        }

        return new AttackContext(origin, direction.normalized);
    }

    public void Attack()
    {
        Vector3 origin = attackOrigin != null ? attackOrigin.position : transform.position;
        Vector3 direction = attackDirection != null ? attackDirection.forward : transform.forward;
        Attack(new AttackContext(origin, direction));
    }

    public bool CanAttack()
    {
        return readyToAttack && !attacking && characterController.isGrounded && actor.HasStamina;
    }

    public bool CanDefend()
    {
        return !defending && !attacking && characterController.isGrounded && actor.HasStamina;
    }

    public void StartDefend()
    {
        if (!CanDefend()) return;

        defending = true;
        actor.SetDefending(true);
        actor.ChangeAnimationState(DEFEND);
    }

    public void StopDefend()
    {
        if (!defending) return;

        defending = false;
        actor.SetDefending(false);
    }

    public void Attack(AttackContext attackContext)
    {
        StopDefend();
        actor.ConsumeStamina(actor.AttackStaminaCost);

        if (attackContext.Direction.sqrMagnitude <= 0.0001f) {
            attackContext.Direction = attackDirection != null ? attackDirection.forward : transform.forward;
        }

        currentAttackContext = new AttackContext(attackContext.Origin, attackContext.Direction.normalized);

        readyToAttack = false;
        attacking = true;
        actor.SetAttacking(true);

        Invoke(nameof(ResetAttack), attackDuration);
        Invoke(nameof(AttackRaycast), attackDamageDelay);

        if (swordSwing != null) {
            AudioController controller = AudioController.Instance;
            if (controller != null) {
                controller.PlaySFXFollowing(swordSwing, transform, pitch: Random.Range(0.9f, 1.1f));
            } else {
                Debug.LogWarning($"CombatController on {name}: no AudioController found. Sound cannot play.", this);
            }
        }

        if (attackCount == 0) {
            actor.PlayAttackAnimation(ATTACK1);
            attackCount = 1;
        } else {
            actor.PlayAttackAnimation(ATTACK2);
            attackCount = 0;
        }
    }

    void ResetAttack()
    {
        attacking = false;
        readyToAttack = true;
        attackResetTimer = attackResetDelay;
        actor.SetAttacking(false);
    }

    void AttackRaycast()
    {
        RaycastHit[] hits = Physics.SphereCastAll(currentAttackContext.Origin, attackRadius, currentAttackContext.Direction, attackDistance, attackLayer);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits) {
            Actor target = hit.transform.GetComponentInParent<Actor>();
            if (target == null || target == actor) continue;

            Vector3 point = hit.distance > 0f ? hit.point : hit.collider.ClosestPoint(currentAttackContext.Origin);
            target.GetHit(new HitInfo(point, currentAttackContext.Direction, hit.normal, attackDamage, actor, impactScale));
            return;
        }
    }
}
