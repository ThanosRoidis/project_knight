using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "FixBrokenDoorsTask", menuName = "Scriptable Objects/Tasks/Fix Broken Doors")]
public class FixBrokenDoorsTask : TaskData
{
    public override TaskInstance CreateInstance(SceneContext context)
    {
        List<DoorInteractable> broken = FilterByZone(context.Doors).Where(d => d.IsBroken).ToList();

        return new TaskInstance(this, () => {
            if (broken.Count == 0) return 1f;
            return broken.Count(d => d != null && !d.IsBroken) / (float)broken.Count;
        });
    }
}
