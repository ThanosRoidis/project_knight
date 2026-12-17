using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using Game;

[RequireComponent(typeof(Animator))]
public class Actor : MonoBehaviour, IAimable
{
    [SerializeField] private string actorName;

    [Header("Health")]
    [SerializeField] private int maxHealth;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private GameObject hitEffect;
    [Tooltip("Invoked once when this actor dies, before it is destroyed.")]
    public UnityEvent onDeath;

    [Header("Stamina")]
    [Tooltip("If disabled, the actor has infinite stamina and nothing consumes it.")]
    [SerializeField] private bool useStamina = false;
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaRegenPerSecond = 30f;
    [Tooltip("Seconds to wait before recharging after stamina runs out.")]
    [SerializeField] private float staminaDepletedCooldown = 1.5f;
    [Tooltip("Seconds to wait before recharging after any stamina is spent.")]
    [SerializeField] private float staminaRegenDelay = 0.5f;
    [SerializeField] private float attackStaminaCost = 20f;
    [SerializeField] private float blockStaminaCost = 15f;

    [Header("Body")]
    [SerializeField] private float height = 2f;
    [SerializeField] private bool updateCenter = true;

    [Header("Look")]
    [SerializeField] private Transform lookDirection;
    [SerializeField] private float minLookPitch = -80f;
    [SerializeField] private float maxLookPitch = 80f;


    [Header("Animation")]
    [SerializeField] private float blendDuration = 0.2f;

    private const string IDLE = "IDLE";
    private const string WALK = "WALK";

    private AudioSource audioSource;
    private Animator animator;
    private HitFeedback hitFeedback;
    private int currentHealth;
    private bool dead;

    private string currentAnimationState;
    private float xRotation;
    private bool attacking;
    private bool defending;

    public event Action<Actor> HealthChanged;
    public event Action<HitInfo> HitBlocked;
    public event Action<Actor> StaminaChanged;
    public event Action<Actor> StaminaDepleted;

    private float currentStamina;
    private float staminaCooldownTimer;

    public bool UsesStamina => useStamina;
    public float MaxStamina => maxStamina;
    public float CurrentStamina => useStamina ? currentStamina : Mathf.Infinity;
    public float AttackStaminaCost => attackStaminaCost;
    public float BlockStaminaCost => blockStaminaCost;
    public bool HasStamina => !useStamina || currentStamina > 0f;

    public string ActorName => actorName;

    public void SetAimed(bool aimed)
    {
        if (aimed) {
            EnemyUI.Instance?.Show(this);
        } else {
            EnemyUI.Instance?.Hide(this);
        }
    }
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public Transform LookDirection => lookDirection != null ? lookDirection : transform;

    public float Height
    {
        get => height;
        set {
            height = Mathf.Max(0.01f, value);
            ApplyHeight();
        }
    }

    void OnValidate()
    {
        height = Mathf.Max(0.01f, height);
        ApplyHeight();
    }

    private void ApplyHeight()
    {
        if (TryGetComponent(out CharacterController characterController)) {
            characterController.height = height;

            if (updateCenter) {
                Vector3 center = characterController.center;
                center.y = height * 0.5f;
                characterController.center = center;
            }
        }

        if (TryGetComponent(out NavMeshAgent navMeshAgent)) {
            navMeshAgent.height = height;
        }
    }

    void Awake()
    {
        currentHealth = maxHealth;
        currentStamina = maxStamina;
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        hitFeedback = GetComponent<HitFeedback>();
        ApplyHeight();

        if (lookDirection == null) {
            lookDirection = transform;
        }
    }

    void Update()
    {
        if (!useStamina || dead) return;

        if (staminaCooldownTimer > 0f) {
            staminaCooldownTimer -= Time.deltaTime;
            return;
        }

        if (attacking || defending || currentStamina >= maxStamina) return;

        currentStamina = Mathf.Min(maxStamina, currentStamina + staminaRegenPerSecond * Time.deltaTime);
        StaminaChanged?.Invoke(this);
    }

    public void ConsumeStamina(float amount)
    {
        if (!useStamina || amount <= 0f) return;

        currentStamina = Mathf.Max(0f, currentStamina - amount);
        staminaCooldownTimer = Mathf.Max(staminaCooldownTimer, staminaRegenDelay);
        StaminaChanged?.Invoke(this);

        if (currentStamina <= 0f) {
            staminaCooldownTimer = staminaDepletedCooldown;
            StaminaDepleted?.Invoke(this);
        }
    }

    public void SetLookDirection(Transform lookTarget)
    {
        if (lookTarget != null) {
            lookDirection = lookTarget;
        }
    }

    public void ApplyLookRotation(Vector2 rotationDelta)
    {
        xRotation -= rotationDelta.y;
        xRotation = Mathf.Clamp(xRotation, minLookPitch, maxLookPitch);

        Vector3 lookEuler = lookDirection.localEulerAngles;
        lookEuler.x = xRotation;
        lookDirection.localEulerAngles = lookEuler;

        transform.Rotate(Vector3.up * rotationDelta.x);
    }

    public void SetAttacking(bool isAttacking)
    {
        attacking = isAttacking;

        if (!attacking) {
            currentAnimationState = string.Empty;
        }
    }

    public bool IsDefending => defending;

    public void SetDefending(bool isDefending)
    {
        defending = isDefending;

        if (!defending) {
            currentAnimationState = string.Empty;
        }
    }

    public void PlayAttackAnimation(string stateName)
    {
        ChangeAnimationState(stateName);
    }

    public void UpdateLocomotionAnimation(bool isMoving)
    {
        if (attacking || defending) return;

        ChangeAnimationState(isMoving ? WALK : IDLE);    }

    public void ChangeAnimationState(string newState)
    {
        if (currentAnimationState == newState) return;

        currentAnimationState = newState;
        animator.CrossFadeInFixedTime(currentAnimationState, blendDuration, 0);
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        HealthChanged?.Invoke(this);

        if (currentHealth <= 0) { Die(); }
    }

    public void GetHit(HitInfo info)
    {
        if (dead) return;

        if (defending) {
            ConsumeStamina(blockStaminaCost);
            HitBlocked?.Invoke(info);
            return;
        }

        TakeDamage(info.Damage);
        bool killed = currentHealth <= 0;

        if (hitFeedback != null && hitFeedback.Profile != null) {
            hitFeedback.Play(info, killed);
            return;
        }

        if (audioSource != null && hitSound != null) {
            audioSource.pitch = 1;
            audioSource.PlayOneShot(hitSound);
        }

        if (hitEffect != null) {
            GameObject GO = Instantiate(hitEffect, info.Point, Quaternion.identity);
            Destroy(GO, 20);
        }
    }

    public void Die()
    {
        if (dead) return;

        dead = true;
        if (currentHealth != 0) {
            currentHealth = 0;
            HealthChanged?.Invoke(this);
        }
        onDeath?.Invoke();

        bool hasFeedback = hitFeedback != null && hitFeedback.Profile != null;
        if (GetComponent<PlayerController>() != null && GameController.Instance != null) {
            GameController.Instance.OnPlayerDied();
            DropPlayerCamera();
            Destroy(gameObject);
            return;
        }

        if (!hasFeedback || GetComponent<PlayerController>() != null) {
            Destroy(gameObject);
            return;
        }

        // Stop the dying actor from acting while the death feedback plays out.
        if (TryGetComponent(out AIController ai)) ai.enabled = false;
        if (TryGetComponent(out CombatController combat)) combat.enabled = false;
        if (TryGetComponent(out MovementController movement)) movement.SetMovementInput(Vector2.zero);

        Destroy(gameObject, Mathf.Max(0.05f, hitFeedback.Profile.flashDuration));
    }

    private void DropPlayerCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Transform camTransform = cam.transform;
        camTransform.SetParent(null, true);

        if (!camTransform.TryGetComponent(out BoxCollider col)) {
            col = camTransform.gameObject.AddComponent<BoxCollider>();
        }
        col.size = new Vector3(0.3f, 0.3f, 0.3f);

        Rigidbody rb = camTransform.gameObject.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.AddTorque(UnityEngine.Random.onUnitSphere * 2f, ForceMode.VelocityChange);
    }

    public void Heal(int healAmount)
    {
        if (dead) return;

        currentHealth = Mathf.Min(currentHealth + healAmount, MaxHealth);
        HealthChanged?.Invoke(this);
    }
}
