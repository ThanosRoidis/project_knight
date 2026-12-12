using UnityEngine;

/// <summary>A flag asset. A shift lists the flags it contains (see ShiftData.flags); presence in the current shift is what counts.</summary>
[CreateAssetMenu(fileName = "QuestFlag", menuName = "Scriptable Objects/Quests/Quest Flag")]
public class QuestFlag : ScriptableObject
{
    [TextArea(1, 4)] public string description;
}
