using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "CloseAllWindowsTask", menuName = "Scriptable Objects/Tasks/Close All Windows")]
public class CloseAllWindowsTask : TaskData
{
    public override TaskInstance CreateInstance(SceneContext context)
    {
        WindowInteractable[] windows = FilterByZone(context.Windows).ToArray();
        foreach (WindowInteractable window in windows) {
            window.SetState(true, true);
        }

        return new TaskInstance(this, windows.Length, () => windows.Count(window => window != null && !window.IsOpen));
    }
}
