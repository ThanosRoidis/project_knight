using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Shift", menuName = "Scriptable Objects/Shift")]
public class ShiftData : ScriptableObject
{
    public int day = 1;
    [TextArea(3, 10)] public string diaryEntry;
    [TextArea(3, 10)] public string captainComment;
    [Tooltip("Visible and hidden tasks. Hidden ones are flagged on the task asset.")]
    public List<TaskData> tasks = new List<TaskData>();
}
