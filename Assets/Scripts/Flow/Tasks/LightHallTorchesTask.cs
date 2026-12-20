using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

[CreateAssetMenu(fileName = "LightHallTorchesTask", menuName = "Scriptable Objects/Tasks/Light Hall Torches")]
public class LightHallTorchesTask : TorchTaskData
{
    [Header("Hall Torches (not under a 'Room' object)")]
    [Tooltip("Hall torches set OFF at shift start; they must be lit.")]
    [Min(0)] public int torchesToLight = 3;

    public override TaskInstance CreateInstance(SceneContext context)
    {
        List<TorchInteractable> pool = FilterByZone(context.HallTorches);
        SceneContext.Shuffle(pool);

        List<TorchInteractable> toLight = Take(pool, torchesToLight, name);

        foreach (TorchInteractable t in toLight) {
            t.SetState(false, true);
            //Debug.Log(t.transform.parent.parent.name + " - " + t.transform.parent.name);
        }

        return TrackTorches(this, toLight, new List<TorchInteractable>());
    }
}
