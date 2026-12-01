using UnityEngine;

[CreateAssetMenu(fileName = "HitFeedbackProfile", menuName = "Scriptable Objects/Combat/Hit Feedback Profile")]
public class HitFeedbackProfile : ScriptableObject
{
    [Header("Audio")]
    public AudioClip[] hitSounds;
    public AudioClip[] deathSounds;
    public Vector2 pitchRange = new Vector2(0.9f, 1.1f);
    [Range(0f, 1f)] public float volume = 1f;

    [Header("Particles")]
    public GameObject hitParticlePrefab;
    public GameObject deathParticlePrefab;
    public float particleLifetime = 3f;

    [Header("Hitstop")]
    public float hitstopDuration = 0.05f;
    public float deathHitstopDuration = 0.1f;

    [Header("Knockback")]
    public float knockbackForce = 4f;
    public float deathKnockbackForce = 6f;
    public float knockbackDuration = 0.2f;

    [Header("Flash")]
    [ColorUsage(false, true)] public Color flashColor = Color.white;
    public float flashDuration = 0.08f;

    [Header("Camera Shake")]
    public float shakeIntensity = 0f;
    public float shakeDuration = 0.15f;

    [Header("Screen Flash (player only)")]
    public Color screenFlashColor = new Color(1f, 0f, 0f, 0.4f);
    public float screenFlashDuration = 0.25f;
}
