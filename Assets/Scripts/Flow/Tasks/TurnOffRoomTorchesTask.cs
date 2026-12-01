using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TurnOffRoomTorchesTask", menuName = "Scriptable Objects/Tasks/Turn Off Room Torches")]
public class TurnOffRoomTorchesTask : TorchTaskData
{
    [Header("Room Torches (under a 'Room' object)")]
    [Tooltip("Random accessible room torches turned ON at shift start (all room torches start off); the player must turn them off.")]
    [Min(0)] public int torchesToTurnOff = 3;

    public override TaskInstance CreateInstance(SceneContext context)
    {
        List<TorchInteractable> pool = new List<TorchInteractable>(context.RoomTorches);
        SceneContext.Shuffle(pool);

        List<TorchInteractable> toTurnOff = Take(pool, torchesToTurnOff, name);

        foreach (TorchInteractable t in toTurnOff) t.SetState(true, true);

        return TrackTorches(this, new List<TorchInteractable>(), toTurnOff);
    }
}
