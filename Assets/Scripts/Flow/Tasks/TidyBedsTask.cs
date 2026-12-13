using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "TidyBedsTask", menuName = "Scriptable Objects/Tasks/Tidy Beds")]
public class TidyBedsTask : TaskData
{
    [Header("Beds")]
    [Tooltip("Random accessible beds made messy at shift start; they must be tidied.")]
    [Min(0)] public int bedsToTidy = 3;

    public override TaskInstance CreateInstance(SceneContext context)
    {
        List<BedInteractable> pool = FilterByZone(context.Beds);
        SceneContext.Shuffle(pool);
        if (bedsToTidy > pool.Count) {
            Debug.LogWarning($"{name}: requested {bedsToTidy} beds but only {pool.Count} are available.");
        }

        int count = Mathf.Clamp(bedsToTidy, 0, pool.Count);
        List<BedInteractable> targets = pool.GetRange(0, count);
        foreach (BedInteractable bed in targets) bed.SetMessy(true);

        return new TaskInstance(this, () => {
            if (targets.Count == 0) return 1f;
            return targets.Count(bed => bed != null && !bed.IsMessy) / (float)targets.Count;
        });
    }
}
