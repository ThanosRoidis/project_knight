using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Shift", menuName = "Scriptable Objects/Shift")]
public class ShiftData : ScriptableObject
{
    public int day = 1;
    [TextArea(3, 10)] public string diaryEntry;
    [TextArea(3, 10)] public string captainComment;
    [Header("Door Abilities")]
    [Tooltip("Broken doors can be repaired during this shift.")]
    public bool canRepairDoors;
    [Tooltip("Locked doors can be opened during this shift.")]
    public bool canOpenLockedDoors;
    [Tooltip("All doors will be repaired during this shift.")]
    public bool repairAllDoors;
    [Header("Quest Flags")]
    [Tooltip("Flags that are present during this shift.")]
    public List<QuestFlag> flags = new List<QuestFlag>();
    [Header("Tasks")]
    [Tooltip("Visible and hidden tasks. Hidden ones are flagged on the task asset.")]
    public List<TaskData> tasks = new List<TaskData>();
}
