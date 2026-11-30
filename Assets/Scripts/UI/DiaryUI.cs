using TMPro;
using UnityEngine;

/// <summary>Diary screen shown at the start of a shift. Display only.</summary>
public class DiaryUI : Shared.Singleton<DiaryUI>
{
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text entryText;

    protected override void Awake()
    {
        base.Awake();
        Hide();
    }

    public void Show(int day, string diaryEntry)
    {
        if (dayText != null) dayText.text = $"Day {day}";
        if (entryText != null) entryText.text = diaryEntry;
        if (root != null) root.SetActive(true);
    }

    public void Hide()
    {
        if (root != null) root.SetActive(false);
    }
}
