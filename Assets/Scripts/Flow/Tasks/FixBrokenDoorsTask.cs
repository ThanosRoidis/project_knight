using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "FixBrokenDoorsTask", menuName = "Scriptable Objects/Tasks/Fix Broken Doors")]
public class FixBrokenDoorsTask : TaskData
{
    [Header("Doors (non-locked only)")]
    [Min(0)] public int doorsToFix = 2;

    public override TaskInstance CreateInstance(SceneContext context)
    {
        List<DoorInteractable> pool = new List<DoorInteractable>(context.Doors);
        SceneContext.Shuffle(pool);

        if (doorsToFix > pool.Count) {
            Debug.LogWarning($"{name}: requested {doorsToFix} doors but only {pool.Count} non-locked doors exist.");
        }
        int n = Mathf.Clamp(doorsToFix, 0, pool.Count);
        List<DoorInteractable> broken = pool.GetRange(0, n);

        for (int i = 0; i < pool.Count; i++) {
            pool[i].SetBroken(i < n);
        }

        return new TaskInstance(this, () => {
            if (broken.Count == 0) return 1f;
            return broken.Count(d => d != null && !d.IsBroken) / (float)broken.Count;
        });
    }
}
