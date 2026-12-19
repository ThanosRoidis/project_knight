using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "TidyTask", menuName = "Scriptable Objects/Tasks/Tidy")]
public class TidyTask : TaskData
{
    [Header("Tidy Targets")]
    [Tooltip("Only interactables assigned this group can be selected.")]
    [SerializeField] private TidyGroup group;
    [Tooltip("Number of linked, accessible objects randomly made untidy at shift start.")]
    [FormerlySerializedAs("bedsToTidy")]
    [Min(0)] public int objectsToTidy = 3;

    public override TaskInstance CreateInstance(SceneContext context)
    {
        if (group == null) {
            throw new InvalidOperationException($"{name}: assign a tidy group before starting the shift.");
        }

        List<TidyInteractable> pool = FilterByZone(context.TidyInteractables.Where(item => item != null && item.BelongsTo(group)));
        SceneContext.Shuffle(pool);
        if (objectsToTidy > pool.Count) {
            Debug.LogWarning($"{name}: requested {objectsToTidy} tidy objects but only {pool.Count} are available.", this);
        }

        int count = Mathf.Clamp(objectsToTidy, 0, pool.Count);
        List<TidyInteractable> targets = pool.GetRange(0, count);
        foreach (TidyInteractable target in targets) target.SetMessy(true);

        return new TaskInstance(this, targets.Count, () => targets.Count(target => target != null && !target.IsMessy));
    }
}
