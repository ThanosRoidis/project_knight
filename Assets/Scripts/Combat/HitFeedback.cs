using System.Collections;
using System.Linq;
using UnityEngine;
using Game;

[RequireComponent(typeof(Actor))]
public class HitFeedback : MonoBehaviour
{
    [SerializeField] private HitFeedbackProfile profile;
    [SerializeField] private HitFeedbackProfile blockProfile;
    [SerializeField] private Material flashMaterial;
    [SerializeField] private Transform blockParticlesSpawnPosition;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    private AudioSource audioSource;
    private MovementController movementController;
    private Renderer[] renderers;
    private Material[][] originalMaterials;
    private Material flashInstance;
    private bool isFlashing;
    private Coroutine flashRoutine;
    private bool isPlayer;

    public HitFeedbackProfile Profile => profile;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        movementController = GetComponent<MovementController>();
        renderers = GetComponentsInChildren<Renderer>()
            .Where(r => r is MeshRenderer || r is SkinnedMeshRenderer)
            .ToArray();
        originalMaterials = new Material[renderers.Length][];
        flashInstance = CreateFlashMaterial();
        isPlayer = GetComponent<PlayerController>() != null;
    }

    private Material CreateFlashMaterial()
    {
        if (flashMaterial != null) {
            return new Material(flashMaterial);
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
        if (shader == null) {
            Debug.LogWarning($"HitFeedback on {name}: no flash material assigned and no unlit shader found. Hit flash is disabled.", this);
            return null;
        }

        return new Material(shader);
    }

    void OnEnable()
    {
        if (TryGetComponent(out Actor actor)) {
            actor.HitBlocked += PlayBlock;
        }
    }

    public void Play(HitInfo info, bool killed)
    {
        Play(profile, info, killed);
    }

    public void PlayBlock(HitInfo info)
    {
        if(blockParticlesSpawnPosition) {
            info.Point = blockParticlesSpawnPosition.position;
        }
        Play(blockProfile, info, false);
    }

    private void Play(HitFeedbackProfile profile, HitInfo info, bool killed)
    {
        if (profile == null) return;

        float scale = info.ImpactScale <= 0f ? 1f : info.ImpactScale;

        PlayAudio(profile, info, killed);
        SpawnParticles(profile, info, killed);
        ApplyHitstop((killed ? profile.deathHitstopDuration : profile.hitstopDuration) * scale);
        ApplyKnockback(profile, info, (killed ? profile.deathKnockbackForce : profile.knockbackForce) * scale);

        if (!killed) {
            Flash(profile);
        }

        if (isPlayer) {
            if (CameraShake.Instance != null) {
                CameraShake.Instance.Shake(profile.shakeIntensity * scale, profile.shakeDuration);
            }
            if (HurtOverlayUI.Instance != null) {
                HurtOverlayUI.Instance.Flash(profile.screenFlashColor, profile.screenFlashDuration);
            }
        }
    }

    private void PlayAudio(HitFeedbackProfile profile, HitInfo info, bool killed)
    {
        AudioClip[] clips = killed && profile.deathSounds != null && profile.deathSounds.Length > 0
            ? profile.deathSounds
            : profile.hitSounds;
        if (clips == null || clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;

        float pitch = Random.Range(profile.pitchRange.x, profile.pitchRange.y);

        if (killed || audioSource == null) {
            // The actor is about to be destroyed, so the sound needs its own source.
            GameObject go = new GameObject("HitSound");
            go.transform.position = info.Point;
            AudioSource source = go.AddComponent<AudioSource>();
            source.spatialBlend = 1f;
            source.pitch = pitch;
            source.PlayOneShot(clip, profile.volume);
            Destroy(go, clip.length / Mathf.Max(0.1f, pitch) + 0.1f);
        } else {
            audioSource.pitch = pitch;
            audioSource.PlayOneShot(clip, profile.volume);
        }
    }

    private void SpawnParticles(HitFeedbackProfile profile, HitInfo info, bool killed)
    {
        bool deathParticles = killed && profile.deathParticlePrefab != null;
        GameObject prefab = deathParticles ? profile.deathParticlePrefab : profile.hitParticlePrefab;
        if (prefab == null) return;

        Vector3 spawnPosition;
        Quaternion rotation;
        if(deathParticles) {
            spawnPosition = transform.position;
            rotation = transform.rotation * prefab.transform.rotation;
        } else {
            spawnPosition = info.Point;
            Vector3 normal = info.Normal.sqrMagnitude > 0.0001f ? info.Normal : -info.Direction;
            rotation = normal.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(normal) : Quaternion.identity;
        }

        GameObject go = Instantiate(prefab, spawnPosition, rotation);
        Destroy(go, profile.particleLifetime);
    }

    private void ApplyHitstop(float duration)
    {
        if (duration <= 0f) return;

        GameController controller = GameController.Instance;
        if (controller != null) {
            controller.ApplyHitstop(duration);
        }
    }

    private void ApplyKnockback(HitFeedbackProfile profile, HitInfo info, float force)
    {
        if (movementController == null || force <= 0f) return;

        movementController.AddImpulse(info.Direction, force, profile.knockbackDuration);
    }

    private void Flash(HitFeedbackProfile profile)
    {
        if (profile.flashDuration <= 0f || renderers.Length == 0 || flashInstance == null) return;

        if (flashRoutine != null) {
            StopCoroutine(flashRoutine);
        }
        flashRoutine = StartCoroutine(FlashRoutine(profile));
    }

    private IEnumerator FlashRoutine(HitFeedbackProfile profile)
    {
        SetFlash(profile, true);
        yield return new WaitForSecondsRealtime(profile.flashDuration);
        SetFlash(profile, false);
        flashRoutine = null;
    }

    private void SetFlash(HitFeedbackProfile profile, bool on)
    {
        if (on) {
            flashInstance.SetColor(BaseColorId, profile.flashColor);
            flashInstance.SetColor(ColorId, profile.flashColor);
        }

        if (on == isFlashing) return;
        isFlashing = on;

        for (int i = 0; i < renderers.Length; i++) {
            Renderer r = renderers[i];
            if (r == null) continue;

            if (on) {
                Material[] originals = r.sharedMaterials;
                originalMaterials[i] = originals;

                Material[] flashed = new Material[originals.Length];
                for (int m = 0; m < flashed.Length; m++) {
                    flashed[m] = flashInstance;
                }
                r.sharedMaterials = flashed;
            } else if (originalMaterials[i] != null) {
                r.sharedMaterials = originalMaterials[i];
                originalMaterials[i] = null;
            }
        }
    }

    void OnDisable()
    {
        if (TryGetComponent(out Actor actor)) {
            actor.HitBlocked -= PlayBlock;
        }
        if (flashRoutine != null) {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }
        if (isFlashing) {
            SetFlash(profile, false);
        }
    }

    void OnDestroy()
    {
        if (flashInstance != null) {
            Destroy(flashInstance);
        }
    }
}
