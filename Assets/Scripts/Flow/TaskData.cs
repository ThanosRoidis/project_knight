using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Base class for a shift task. Assets hold only configuration; runtime state lives in TaskInstance.
/// </summary>
public abstract class TaskData : ScriptableObject
{
    [Header("Task")]
    [Tooltip("Text shown in the UI for this task.")]
    public string displayName = "Task";
    [Tooltip("Hidden tasks are not shown in the briefing but still count towards the grade.")]
    public bool hidden;
    [Min(0f)] public float weight = 1f;

    [Header("Eligible Zones")]
    [Tooltip("Only objects inside at least one of these zones are affected. Empty means no restriction.")]
    public List<TaskZoneId> eligibleZones = new List<TaskZoneId>();

    /// <summary>Alters the scene for this task and returns the runtime instance tracking its completion.</summary>
    public abstract TaskInstance CreateInstance(SceneContext context);

    /// <summary>Keeps candidates inside any eligible zone, considering every ancestor zone (nested zones included).</summary>
    protected List<T> FilterByZone<T>(IEnumerable<T> candidates) where T : Component
    {
        if (eligibleZones.Count == 0) return candidates.Where(c => c != null).ToList();

        if (eligibleZones.Any(zone => zone == null)) {
            Debug.LogWarning($"{name}: eligible zones contains an unassigned entry.", this);
        }

        HashSet<TaskZoneId> allowed = new HashSet<TaskZoneId>(eligibleZones.Where(zone => zone != null));
        return candidates
            .Where(c => c != null && c.GetComponentsInParent<TaskZone>(true).Any(z => z.ZoneId != null && allowed.Contains(z.ZoneId)))
            .ToList();
    }
}

public class TaskInstance
{
    private readonly Func<float> progressEvaluator;

    public TaskData Data { get; }
    public float Progress => Mathf.Clamp01(progressEvaluator());
    public bool IsComplete => Progress >= 1f;

    public TaskInstance(TaskData data, Func<float> progressEvaluator)
    {
        Data = data;
        this.progressEvaluator = progressEvaluator;
    }
}
