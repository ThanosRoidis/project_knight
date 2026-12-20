using System;
using System.Collections;
using System.Collections.Generic;
using Shared;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows the days between shifts before the diary is opened.</summary>
public class ShiftTimelapseUI : Singleton<ShiftTimelapseUI>
{
    [SerializeField] private GameObject root;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform daysParent;
    [SerializeField] private TMP_Text dayTemplate;
    [SerializeField] private RectTransform selectionFrame;
    [SerializeField] private AudioClip dayChangeClip;
    [SerializeField, Min(0f)] private float fadeInDuration = 1.2f;
    [SerializeField, Min(0f)] private float initialHold = 1.5f;
    [SerializeField, Min(0f)] private float finalHold = 0.8f;
    [SerializeField, Min(0.01f)] private float secondsPerDay = 0.18f;
    [SerializeField, Min(0.01f)] private float minimumScrollDuration = 1.2f;

    private readonly List<TMP_Text> days = new List<TMP_Text>();
    private Coroutine presentation;

    protected override void Awake()
    {
        base.Awake();
        if (root != null && !transform.IsChildOf(root.transform)) root.SetActive(false);
    }

    public bool Show(int firstDay, int lastDay, Action onComplete)
    {
        if (presentation != null) StopCoroutine(presentation);
        dayTemplate.gameObject.SetActive(false);
        ClearDays();
        for (int day = firstDay; day <= lastDay; day++) {
            TMP_Text label = Instantiate(dayTemplate, daysParent, false);
            label.text = day.ToString("D2");
            label.gameObject.SetActive(true);
            days.Add(label);
        }
        canvasGroup.alpha = 0f;
        root.SetActive(true);
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(daysParent);
        presentation = StartCoroutine(Present(onComplete));
        return true;
    }

    private IEnumerator Present(Action onComplete)
    {
        SetPosition(0f);
        float fadeElapsed = 0f;
        while (fadeElapsed < fadeInDuration) {
            yield return null;
            fadeElapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Clamp01(fadeElapsed / fadeInDuration);
        }
        canvasGroup.alpha = 1f;
        yield return new WaitForSecondsRealtime(initialHold);

        int lastIndex = days.Count - 1;
        float duration = Mathf.Max(minimumScrollDuration, lastIndex * secondsPerDay);
        float elapsed = 0f;
        int selectedIndex = 0;
        while (lastIndex > 0 && elapsed < duration) {
            elapsed = Mathf.Min(duration, elapsed + Time.unscaledDeltaTime);
            float t = elapsed / duration;
            float position = lastIndex * t * t * (3f - 2f * t);
            SetPosition(position);
            int newIndex = Mathf.Clamp(Mathf.FloorToInt(position + 0.5f), 0, lastIndex);
            while (selectedIndex < newIndex) {
                selectedIndex++;
                if (dayChangeClip != null && AudioController.Instance != null) {
                    AudioController.Instance.PlaySFX2D(dayChangeClip, exclusive: false);
                }
            }
            yield return null;
        }

        SetPosition(lastIndex);
        yield return new WaitForSecondsRealtime(finalHold);
        root.SetActive(false);
        presentation = null;
        onComplete?.Invoke();
    }

    private void SetPosition(float position)
    {
        int left = Mathf.FloorToInt(position);
        int right = Mathf.Min(left + 1, days.Count - 1);
        RectTransform parent = (RectTransform)daysParent.parent;
        Vector3 leftCenter = days[left].rectTransform.TransformPoint(days[left].rectTransform.rect.center);
        Vector3 rightCenter = days[right].rectTransform.TransformPoint(days[right].rectTransform.rect.center);
        Vector3 dayCenter = Vector3.Lerp(leftCenter, rightCenter, position - left);
        Vector3 frameCenter = selectionFrame.TransformPoint(selectionFrame.rect.center);
        float offset = parent.InverseTransformPoint(frameCenter).x - parent.InverseTransformPoint(dayCenter).x;
        daysParent.anchoredPosition += new Vector2(offset, 0f);
    }

    private void ClearDays()
    {
        foreach (TMP_Text day in days) {
            if (day == null) continue;
            day.transform.SetParent(null, false);
            Destroy(day.gameObject);
        }
        days.Clear();
    }

    private void OnDisable()
    {
        if (presentation != null) StopCoroutine(presentation);
        presentation = null;
        if (root != null && !transform.IsChildOf(root.transform)) root.SetActive(false);
    }
}
