using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class HurtOverlayUI : Shared.Singleton<HurtOverlayUI>
{
    private Image overlay;
    private Color startColor;
    private float duration;
    private float elapsed;

    protected override void Awake()
    {
        base.Awake();
        overlay = GetComponent<Image>();
        overlay.raycastTarget = false;
        SetAlpha(0f);
    }

    public void Flash(Color color, float flashDuration)
    {
        if (flashDuration <= 0f) return;

        startColor = color;
        duration = flashDuration;
        elapsed = 0f;
        overlay.color = color;
    }

    void Update()
    {
        if (duration <= 0f) return;

        elapsed += Time.unscaledDeltaTime;
        if (elapsed >= duration) {
            duration = 0f;
            SetAlpha(0f);
            return;
        }

        SetAlpha(startColor.a * (1f - elapsed / duration));
    }

    private void SetAlpha(float alpha)
    {
        Color c = overlay.color;
        c.a = alpha;
        overlay.color = c;
    }
}
