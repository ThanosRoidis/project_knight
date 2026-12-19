using System.Collections.Generic;
using UnityEngine;

/// <summary>Snapshot of the scene objects that tasks may alter.</summary>
public class SceneContext
{
    public const string RoomKeyword = "Room";

    public ShiftData Shift { get; private set; }
    public List<TorchInteractable> HallTorches { get; } = new List<TorchInteractable>();
    public List<TorchInteractable> RoomTorches { get; } = new List<TorchInteractable>();
    public List<WindowInteractable> Windows { get; } = new List<WindowInteractable>();
    public List<DoorInteractable> Doors { get; } = new List<DoorInteractable>();
    public List<TidyInteractable> TidyInteractables { get; } = new List<TidyInteractable>();
    public List<HealInteractable> HealItems { get; } = new List<HealInteractable>();
    public List<Actor> Enemies { get; } = new List<Actor>();

    public static SceneContext Gather(ShiftData shift)
    {
        SceneContext context = new SceneContext { Shift = shift };
        bool canRepair = shift == null || shift.canRepairDoors;

        DoorInteractable[] allDoors = Object.FindObjectsOfType<DoorInteractable>(true);
        foreach (DoorInteractable door in allDoors) {
            if (door.IsLocked && door.HasRequiredKey(shift)) door.SetNormal();
            if (shift != null && shift.repairAllDoors && door.IsBroken) door.SetNormal();
            door.RefreshState();
            context.Doors.Add(door);
        }

        foreach (TorchInteractable torch in Object.FindObjectsOfType<TorchInteractable>(true)) {
            if (!IsInRoom(torch.transform)) {
                torch.SetState(true, true);
                context.HallTorches.Add(torch);
            }
            else {
                torch.SetState(false, true);
                if (IsRoomAccessible(torch.transform, allDoors, canRepair, shift)) {
                    context.RoomTorches.Add(torch);
                }
            }
        }

        context.Windows.AddRange(Object.FindObjectsOfType<WindowInteractable>(false));

        foreach (TidyInteractable item in Object.FindObjectsOfType<TidyInteractable>(false)) {
            if (item.isActiveAndEnabled && IsRoomAccessible(item.transform, allDoors, canRepair, shift)) {
                context.TidyInteractables.Add(item);
            }
        }

        context.HealItems.AddRange(Object.FindObjectsOfType<HealInteractable>(false));

        // Spawning/despawning is handled by QuestFlagConditional; only enemies still active count.
        foreach (Actor actor in Object.FindObjectsOfType<Actor>(false)) {
            if (actor.GetComponent<PlayerController>() != null) continue;
            context.Enemies.Add(actor);
        }

        return context;
    }

    /// <summary>A room is inaccessible if one of its doors cannot be opened or repaired during the shift.</summary>
    private static bool IsRoomAccessible(Transform transform, DoorInteractable[] allDoors, bool canRepair, ShiftData shift)
    {
        Transform room = null;
        for (Transform t = transform.parent; t != null; t = t.parent) {
            if (t.name.Contains(RoomKeyword)) room = t;
            if (room != null) break;
        }
        if (room == null) return true;

        foreach (DoorInteractable door in allDoors) {
            if (!door.transform.IsChildOf(room)) continue;
            if (door.IsBlocked(canRepair, shift)) return false;
        }
        return true;
    }

    /// <summary>True if any ancestor GameObject has "Room" in its name.</summary>
    public static bool IsInRoom(Transform transform)
    {
        for (Transform t = transform.parent; t != null; t = t.parent) {
            if (t.name.Contains(RoomKeyword)) return true;
        }
        return false;
    }

    public static void Shuffle<T>(IList<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--) {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
