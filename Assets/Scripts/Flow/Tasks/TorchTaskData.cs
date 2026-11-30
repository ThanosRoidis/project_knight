using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Shared helper for tasks that require torches to reach a target state.</summary>
public abstract class TorchTaskData : TaskData
{
    protected static TaskInstance TrackTorches(TaskData data, List<TorchInteractable> lightTargets, List<TorchInteractable> extinguishTargets)
    {
        int total = lightTargets.Count + extinguishTargets.Count;
        return new TaskInstance(data, () => {
            if (total == 0) return 1f;
            int done = lightTargets.Count(t => t != null && t.IsOn) + extinguishTargets.Count(t => t != null && !t.IsOn);
            return done / (float)total;
        });
    }

    protected static List<TorchInteractable> Take(List<TorchInteractable> pool, int count, string taskName)
    {
        if (count > pool.Count) {
            Debug.LogWarning($"{taskName}: requested {count} torches but only {pool.Count} are available.");
        }
        int n = Mathf.Clamp(count, 0, pool.Count);
        List<TorchInteractable> taken = pool.GetRange(0, n);
        pool.RemoveRange(0, n);
        return taken;
    }
}
