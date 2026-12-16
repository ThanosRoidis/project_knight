using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Captain's comment and task list at the start of a shift. Display only.</summary>
public class TaskListUI : Shared.Singleton<TaskListUI>
{
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text captainCommentText;
    [SerializeField] private TMP_Text tasksText;

    protected override void Awake()
    {
        base.Awake();
        Hide();
    }

    public void ShowBriefing(string captainComment, IEnumerable<string> taskNames)
    {
        Show("Captain's Orders", captainComment, "- " + string.Join("\n- ", taskNames));
    }

    public void Hide()
    {
        if (root != null) root.SetActive(false);
    }

    private void Show(string title, string comment, string tasks)
    {
        if (titleText != null) titleText.text = title;
        if (captainCommentText != null) captainCommentText.text = comment;
        if (tasksText != null) tasksText.text = tasks;
        if (root != null) root.SetActive(true);
    }
}
