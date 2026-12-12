using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DefeatEnemiesTask", menuName = "Scriptable Objects/Tasks/Defeat Enemies")]
public class DefeatEnemiesTask : TaskData
{
    public override TaskInstance CreateInstance(SceneContext context)
    {
        List<Actor> targets = new List<Actor>(context.Enemies);

        if (targets.Count == 0) {
            Debug.LogWarning($"DefeatEnemiesTask '{name}': no enemies in the scene.");
            return new TaskInstance(this, () => 1f);
        }

        return new TaskInstance(this, () => {
            int defeated = 0;
            foreach (Actor enemy in targets) {
                if (enemy == null || enemy.CurrentHealth <= 0) defeated++;
            }
            return defeated / (float)targets.Count;
        });
    }
}
