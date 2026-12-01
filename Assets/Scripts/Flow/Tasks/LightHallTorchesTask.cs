using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LightHallTorchesTask", menuName = "Scriptable Objects/Tasks/Light Hall Torches")]
public class LightHallTorchesTask : TorchTaskData
{
    [Header("Hall Torches (not under a 'Room' object)")]
    [Tooltip("Hall torches set OFF at shift start; they must be lit.")]
    [Min(0)] public int torchesToLight = 3;
    [Tooltip("Hall torches set ON at shift start; they must be turned off.")]
    [Min(0)] public int torchesToTurnOff = 0;

    public override TaskInstance CreateInstance(SceneContext context)
    {
        List<TorchInteractable> pool = new List<TorchInteractable>(context.HallTorches);
        SceneContext.Shuffle(pool);

        List<TorchInteractable> toLight = Take(pool, torchesToLight, name);
        List<TorchInteractable> toTurnOff = Take(pool, torchesToTurnOff, name);

        foreach (TorchInteractable t in toLight) t.SetState(false, true);
        foreach (TorchInteractable t in toTurnOff) t.SetState(true, true);
        // Remaining hall torches start lit so they do not affect the task.
        foreach (TorchInteractable t in pool) t.SetState(true, true);

        return TrackTorches(this, toLight, toTurnOff);
    }
}
