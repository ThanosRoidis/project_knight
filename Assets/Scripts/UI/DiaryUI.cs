using TMPro;
using UnityEngine;

/// <summary>Diary screen shown at the start of a shift. Display only.</summary>
public class DiaryUI : Shared.Singleton<DiaryUI>
{
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private LineByLineFader entryFader;

    protected override void Awake()
    {
        base.Awake();
        Hide();
    }

    public void Show(int day, string diaryEntry)
    {
        string dayStr= $"Day {day}";
        Show(dayStr, diaryEntry);
    }

    public void Show(string dayStr, string diaryEntry)
    {
        if (root != null) root.SetActive(true);
        if (dayText != null) dayText.text = dayStr;
        if (entryFader != null) {
            entryFader.ShowText(diaryEntry);
        }
    }

    /// <summary>
    /// Called on the progress input. Reveals the full text if it is still fading in,
    /// otherwise closes the diary. Returns true if the diary was closed.
    /// </summary>
    public bool Advance()
    {
        if (entryFader != null && entryFader.IsPlaying) {
            entryFader.ShowAllImmediately();
            return false;
        }

        Hide();
        return true;
    }

    public void Hide()
    {
        if (root != null) root.SetActive(false);
    }
}
