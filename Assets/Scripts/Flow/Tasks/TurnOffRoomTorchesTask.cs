using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TurnOffRoomTorchesTask", menuName = "Scriptable Objects/Tasks/Turn Off Room Torches")]
public class TurnOffRoomTorchesTask : TorchTaskData
{
    [Header("Room Torches (under a 'Room' object)")]
    [Tooltip("Room torches set ON at shift start; they must be turned off.")]
    [Min(0)] public int torchesToTurnOff = 3;

    public override TaskInstance CreateInstance(SceneContext context)
    {
        List<TorchInteractable> pool = new List<TorchInteractable>(context.RoomTorches);
        SceneContext.Shuffle(pool);

        List<TorchInteractable> toTurnOff = Take(pool, torchesToTurnOff, name);

        foreach (TorchInteractable t in toTurnOff) t.SetState(true, true);
        // Remaining room torches start off so they do not affect the task.
        foreach (TorchInteractable t in pool) t.SetState(false, true);

        return TrackTorches(this, new List<TorchInteractable>(), toTurnOff);
    }
}
