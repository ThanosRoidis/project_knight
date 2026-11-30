using System.Collections.Generic;
using UnityEngine;

/// <summary>Snapshot of the scene objects that tasks may alter.</summary>
public class SceneContext
{
    public const string RoomKeyword = "Room";

    public List<TorchInteractable> HallTorches { get; } = new List<TorchInteractable>();
    public List<TorchInteractable> RoomTorches { get; } = new List<TorchInteractable>();
    public List<DoorInteractable> Doors { get; } = new List<DoorInteractable>();

    public static SceneContext Gather()
    {
        SceneContext context = new SceneContext();

        foreach (TorchInteractable torch in Object.FindObjectsOfType<TorchInteractable>(true)) {
            if (IsInRoom(torch.transform)) context.RoomTorches.Add(torch);
            else context.HallTorches.Add(torch);
        }

        foreach (DoorInteractable door in Object.FindObjectsOfType<DoorInteractable>(true)) {
            if (!door.IsLocked) context.Doors.Add(door);
        }

        return context;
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
