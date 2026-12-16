using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "CloseAllWindowsTask", menuName = "Scriptable Objects/Tasks/Close All Windows")]
public class CloseAllWindowsTask : TaskData
{
    [Header("Windows")]
    [Tooltip("Random accessible windows made messy at shift start; they must be closed.")]
    [Min(0)] public int windowsToClose = 3;
    public override TaskInstance CreateInstance(SceneContext context)
    {
        List<WindowInteractable> pool = FilterByZone(context.Windows);
        SceneContext.Shuffle(pool);
        if (windowsToClose > pool.Count) {
            Debug.LogWarning($"{name}: requested {windowsToClose} windows but only {pool.Count} are available.");
        }

        WindowInteractable[] windows = pool.GetRange(0, Mathf.Clamp(windowsToClose, 0, pool.Count)).ToArray();
        foreach (WindowInteractable window in windows) {
            window.SetState(true, true);
        }

        return new TaskInstance(this, windows.Length, () => windows.Count(window => window != null && !window.IsOpen));
    }
}
