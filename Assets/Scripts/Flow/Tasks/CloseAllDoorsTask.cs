using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "CloseAllDoorsTask", menuName = "Scriptable Objects/Tasks/Close All Doors")]
public class CloseAllDoorsTask : TaskData
{
    public override TaskInstance CreateInstance(SceneContext context)
    {
        ShiftData shift = context.Shift;
        bool canRepair = shift == null || shift.canRepairDoors;
        List<DoorInteractable> doors = FilterByZone(context.Doors)
            .Where(door => door.isActiveAndEnabled && !door.IsBlocked(canRepair, shift))
            .ToList();

        return new TaskInstance(this, doors.Count, () => doors.Count(door => door != null && door.IsClosed));
    }
}
