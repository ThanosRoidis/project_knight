using Game;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Displays the end-of-shift report independently of the briefing.</summary>
public class ShiftGradeUI : Shared.Singleton<ShiftGradeUI>
{
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text resultsText;
    [SerializeField] private TMP_Text gradeText;
    [SerializeField] private Slider scoreBar;
    [SerializeField, Tooltip("Stars in award order. Thresholds are evenly spaced across the score.")]

    [Header("Stars")]
    private Image[] stars;
    [SerializeField] private Color unearnedStarColor;
    [SerializeField] private Color earnedStarColor;
    [SerializeField, Min(0f)] private float starPopDuration = 0.3f;
    [SerializeField, Min(1f)] private float starPopScale = 1.4f;
    [SerializeField, Min(0f)] private float delayBetweenTasks = 0.5f;
    [SerializeField, Min(0f)] private float scoreAnimationDuration = 0.6f;
    [Header("Sounds")]
    [SerializeField] private AudioClip taskEvaluatedClip;
    [SerializeField, Tooltip("A seamless loop played while the score bar is moving.")]
    private AudioClip barFillClip;
    [SerializeField] private AudioClip starEarnedClip;

    private struct Result
    {
        public string Name;
        public TaskProgress Progress;
        public float Weight;
    }

    private List<Result> results;
    private float totalWeight;
    private float finalScore;
    private Coroutine presentation;
    private bool complete;
    private int earnedStars;
    private Vector3[] starScales;
    private float[] starPopRemaining;
    private AudioSource fillSource;

    protected override void Awake()
    {
        base.Awake();
        if (root != null && !transform.IsChildOf(root.transform)) root.SetActive(false);
        Hide();
    }

    private void OnDisable()
    {
        if (presentation != null) {
            StopCoroutine(presentation);
            presentation = null;
        }
        StopFillSound();
        ResetStarScales();
    }

    private void Update()
    {
        if (starPopRemaining == null) return;
        for (int i = 0; i < starPopRemaining.Length; i++) {
            if (starPopRemaining[i] <= 0f) continue;
            starPopRemaining[i] = Mathf.Max(0f, starPopRemaining[i] - Time.unscaledDeltaTime);
            float progress = 1f - starPopRemaining[i] / starPopDuration;
            float scale = 1f + (starPopScale - 1f) * Mathf.Sin(progress * Mathf.PI);
            stars[i].rectTransform.localScale = starScales[i] * scale;
        }
    }

    public bool Show(IEnumerable<TaskInstance> tasks)
    {
        if (!isActiveAndEnabled || root == null || gradeText == null || resultsText == null || scoreBar == null || transform.IsChildOf(root.transform)) {
            Debug.LogError("ShiftGradeUI: assign all UI references and keep this component active outside the report root.", this);
            return false;
        }
        int day = GameController.Instance.CurrentShift.day;
        dayText.text = $"Day {day}";

        if (presentation != null) StopCoroutine(presentation);
        StopFillSound();
        ResetStarScales();
        if (stars == null || stars.Length == 0 || stars.Any(star => star == null)) {
            Debug.LogError("ShiftGradeUI: assign all star images in award order.", this);
            return false;
        }
        if (stars.Distinct().Count() != stars.Length) {
            Debug.LogError("ShiftGradeUI: each star image must be unique.", this);
            return false;
        }
        if (taskEvaluatedClip == null || barFillClip == null || starEarnedClip == null) {
            Debug.LogWarning("ShiftGradeUI: assign the task, bar fill and star sound clips for full feedback.", this);
        }
        if (Shared.AudioController.Instance == null) {
            Debug.LogWarning("ShiftGradeUI: no AudioController is available for grade sounds.", this);
        }
        starScales = stars.Select(star => star.rectTransform.localScale).ToArray();
        starPopRemaining = new float[stars.Length];
        earnedStars = 0;
        foreach (Image star in stars) star.color = unearnedStarColor;
        complete = false;
        results = tasks.Select(task => new Result {
            Name = task.Data.displayName,
            Progress = task.EvaluateProgress(),
            Weight = task.Data.weight
        }).ToList();
        totalWeight = results.Sum(result => result.Weight);
        finalScore = totalWeight <= 0f ? 1f : results.Sum(result => result.Weight * result.Progress.Fraction) / totalWeight;

        scoreBar.wholeNumbers = false;
        scoreBar.minValue = 0f;
        scoreBar.maxValue = 1f;
        scoreBar.interactable = false;
        resultsText.text = "";
        SetScore(0f);
        root.SetActive(true);
        presentation = StartCoroutine(PresentResults());
        return true;
    }

    /// <summary>Reveals the remaining results, or returns true when the report can be closed.</summary>
    public bool Advance()
    {
        if (complete) return true;

        if (presentation != null) StopCoroutine(presentation);
        StopFillSound();
        resultsText.text = FormatResults(results.Count);
        SetScore(finalScore, playStarSounds: false);
        FinishPresentation();
        return false;
    }

    private IEnumerator PresentResults()
    {
        float earned = 0f;
        float displayedScore = 0f;
        for (int i = 0; i < results.Count; i++) {
            yield return new WaitForSecondsRealtime(delayBetweenTasks);
            Result result = results[i];
            resultsText.text = FormatResults(i + 1);
            PlaySound(taskEvaluatedClip);
            earned += result.Weight * result.Progress.Fraction;
            float nextScore = totalWeight <= 0f ? 0f : earned / totalWeight;
            yield return AnimateScore(displayedScore, nextScore);
            displayedScore = nextScore;
        }

        if (totalWeight <= 0f) {
            yield return AnimateScore(displayedScore, finalScore);
        }
        SetScore(finalScore);
        FinishPresentation();
    }

    private IEnumerator AnimateScore(float from, float to)
    {
        if (scoreAnimationDuration > 0f && !Mathf.Approximately(from, to)) {
            StartFillSound();
            float elapsed = 0f;
            while (elapsed < scoreAnimationDuration) {
                elapsed += Time.unscaledDeltaTime;
                SetScore(Mathf.Lerp(from, to, elapsed / scoreAnimationDuration));
                yield return null;
            }
            StopFillSound();
        }
        SetScore(to);
    }

    private void SetScore(float score, bool playStarSounds = true)
    {
        score = Mathf.Clamp01(score);
        int percentage = Mathf.RoundToInt(score * 100f);
        gradeText.text = $"{percentage}%";
        scoreBar.normalizedValue = score;
        while (earnedStars < stars.Length && percentage >= (earnedStars + 1f) * 100f / stars.Length) {
            stars[earnedStars].color = earnedStarColor;
            starPopRemaining[earnedStars] = starPopDuration;
            earnedStars++;
            if (playStarSounds) PlaySound(starEarnedClip);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && Shared.AudioController.Instance != null) {
            Shared.AudioController.Instance.PlaySFX(clip, exclusive: false);
        }
    }

    private void StartFillSound()
    {
        if (barFillClip == null || Shared.AudioController.Instance == null) return;
        if (fillSource == null) fillSource = gameObject.AddComponent<AudioSource>();
        Shared.AudioController.Instance.ConfigureSFXSource(fillSource);
        fillSource.clip = barFillClip;
        fillSource.loop = true;
        fillSource.Play();
    }

    private void StopFillSound()
    {
        if (fillSource != null) fillSource.Stop();
    }

    private void ResetStarScales()
    {
        if (starScales == null || stars == null) return;
        for (int i = 0; i < starScales.Length && i < stars.Length; i++) {
            if (stars[i] != null) stars[i].rectTransform.localScale = starScales[i];
        }
        starPopRemaining = null;
        starScales = null;
    }

    private string FormatResults(int count)
    {
        StringBuilder text = new StringBuilder();
        for (int i = 0; i < count; i++) {
            if (i > 0) text.Append('\n');
            Result result = results[i];
            text.Append($"{result.Name}: {result.Progress.Completed} / {result.Progress.Total}");
        }
        return text.ToString();
    }

    private void FinishPresentation()
    {
        complete = true;
        presentation = null;
    }
    public void Hide()
    {
        if (root != null) root.SetActive(false);
    }
}
