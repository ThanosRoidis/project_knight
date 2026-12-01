using UnityEngine;

public class CameraShake : Shared.Singleton<CameraShake>
{
    [SerializeField] private float frequency = 30f;
    [SerializeField] private float maxOffset = 0.1f;

    private float intensity;
    private float duration;
    private float elapsed;
    private Vector3 appliedOffset;

    public void Shake(float shakeIntensity, float shakeDuration)
    {
        if (shakeIntensity <= 0f || shakeDuration <= 0f) return;

        float remaining = duration > 0f ? intensity * (1f - elapsed / duration) : 0f;
        if (shakeIntensity < remaining) return;

        intensity = shakeIntensity;
        duration = shakeDuration;
        elapsed = 0f;
    }

    void LateUpdate()
    {
        // Remove last frame's offset so the shake never accumulates or fights other camera movement.
        transform.localPosition -= appliedOffset;
        appliedOffset = Vector3.zero;

        if (duration <= 0f) return;

        elapsed += Time.unscaledDeltaTime;
        if (elapsed >= duration) {
            duration = 0f;
            return;
        }

        float falloff = 1f - elapsed / duration;
        float t = Time.unscaledTime * frequency;
        float amplitude = intensity * maxOffset * falloff;

        appliedOffset = new Vector3(
            (Mathf.PerlinNoise(t, 0f) - 0.5f) * 2f,
            (Mathf.PerlinNoise(0f, t) - 0.5f) * 2f,
            0f) * amplitude;

        transform.localPosition += appliedOffset;
    }
}
