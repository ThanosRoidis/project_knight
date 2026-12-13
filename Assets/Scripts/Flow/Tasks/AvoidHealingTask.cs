using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "AvoidHealingTask", menuName = "Scriptable Objects/Tasks/Avoid Healing")]
public class AvoidHealingTask : TaskData
{
    public override TaskInstance CreateInstance(SceneContext context)
    {
        // Heal items destroy themselves when consumed, so a destroyed reference means it was used.
        List<HealInteractable> items = FilterByZone(context.HealItems);

        return new TaskInstance(this, () => {
            if (items.Count == 0) return 1f;
            return items.Count(item => item != null) / (float)items.Count;
        });
    }
}
