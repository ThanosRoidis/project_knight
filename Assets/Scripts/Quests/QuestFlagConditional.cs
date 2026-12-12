using Game;
using UnityEngine;

/// <summary>
/// Keeps its own GameObject enabled by default, and disables it when the current shift
/// does not contain the required quest flags.
/// </summary>
public class QuestFlagConditional : MonoBehaviour
{
    public enum Mode { All, Any }

    [Tooltip("Flags that must be present in the current shift.")]
    [SerializeField] private QuestFlag[] flags;
    [Tooltip("All: every flag must be present. Any: at least one.")]
    [SerializeField] private Mode mode = Mode.All;

    private void Awake()
    {
        if (!ConditionsMet()) gameObject.SetActive(false);
    }

    public bool ConditionsMet()
    {
        if (flags == null || flags.Length == 0) return true;
        GameController controller = GameController.Instance;
        ShiftData shift = controller != null ? controller.CurrentShift : null;
        foreach (QuestFlag flag in flags) {
            bool present = shift != null && flag != null && shift.flags.Contains(flag);
            if (mode == Mode.Any && present) return true;
            if (mode == Mode.All && !present) return false;
        }
        return mode == Mode.All;
    }
}
