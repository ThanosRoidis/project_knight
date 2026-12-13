using UnityEngine;

/// <summary>Marks this object and all of its descendants as part of a zone. Zones can be nested (e.g. room inside floor).</summary>
public class TaskZone : MonoBehaviour
{
    [SerializeField] private TaskZoneId zoneId;

    public TaskZoneId ZoneId => zoneId;
}
