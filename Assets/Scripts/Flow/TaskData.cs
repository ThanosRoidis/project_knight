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
    [Tooltip("Hidden tasks are omitted from the briefing but revealed in the grade report.")]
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

public readonly struct TaskProgress
{
    public int Completed { get; }
    public int Total { get; }
    public float Fraction => Total == 0 ? 1f : (float)Completed / Total;

    public TaskProgress(int completed, int total)
    {
        if (total < 0 || completed < 0 || completed > total) {
            throw new ArgumentOutOfRangeException(nameof(completed), $"Invalid task progress: {completed} / {total}.");
        }
        Completed = completed;
        Total = total;
    }
}

public class TaskInstance
{
    private readonly Func<int> completedEvaluator;
    private readonly int total;

    public TaskData Data { get; }
    public TaskProgress EvaluateProgress() => new TaskProgress(completedEvaluator(), total);
    public float Progress => EvaluateProgress().Fraction;
    public bool IsComplete => Progress >= 1f;

    public TaskInstance(TaskData data, int total, Func<int> completedEvaluator)
    {
        Data = data;
        this.total = total;
        this.completedEvaluator = completedEvaluator;
    }
}
