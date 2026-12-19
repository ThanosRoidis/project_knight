using Shared;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>Captain's comment and task list for the current shift.</summary>
public class TaskListUI : Shared.Window
{
    [SerializeField] private GameObject root;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text captainCommentText;
    [SerializeField] private TMP_Text tasksText;

    public override void InitializeWindow(bool inGameplayScene)
    {
        base.InitializeWindow(inGameplayScene);
        if (root != null) root.SetActive(false);
    }

    public void SetBriefing(string captainComment, IEnumerable<string> taskNames)
    {
        if (titleText != null) titleText.text = "Captain's Orders";
        if (captainCommentText != null) captainCommentText.text = captainComment;
        if (tasksText != null) tasksText.text = "- " + string.Join("\n- ", taskNames);
    }

    protected override void OnOpen()
    {
        if (root != null) root.SetActive(true);
    }

    protected override void OnClose()
    {
        if (root != null) root.SetActive(false);
        Game.GameController.Instance.OnBriefingClosed();
    }

    public override void UnfocusChild(GameObject childGO)
    {
        Close();
    }
}
