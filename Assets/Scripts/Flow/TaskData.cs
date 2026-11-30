using System;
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

    /// <summary>Alters the scene for this task and returns the runtime instance tracking its completion.</summary>
    public abstract TaskInstance CreateInstance(SceneContext context);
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
