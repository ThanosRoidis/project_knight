using System.Collections.Generic;
using UnityEngine;
using Game;

[CreateAssetMenu(fileName = "DefeatEnemiesTask", menuName = "Scriptable Objects/Tasks/Defeat Enemies")]
public class DefeatEnemiesTask : TaskData
{
    [Tooltip("Unity tag (must exist in the Tag Manager) of a parent GameObject. All direct children of every active object with this tag are enabled and must be defeated.")]
    public string enemyTag;

    public override TaskInstance CreateInstance(SceneContext context)
    {
        List<Actor> targets = new List<Actor>();
        GameObject enemyGroup = GameController.Instance.GetEnemyGroup(enemyTag);
        enemyGroup.SetActive(true);
        if (enemyGroup != null) {
            foreach (Transform child in enemyGroup.transform) {
                if (child.TryGetComponent(out Actor enemy)) targets.Add(enemy);
            }
        }

        if (targets.Count == 0) {
            Debug.LogWarning($"DefeatEnemiesTask '{name}': no enemies found under objects with tag '{enemyTag}'.");
            return new TaskInstance(this, () => 1f);
        }

        foreach (Actor enemy in targets) enemy.gameObject.SetActive(true);

        return new TaskInstance(this, () => {
            int defeated = 0;
            foreach (Actor enemy in targets) {
                if (enemy == null || enemy.CurrentHealth <= 0) defeated++;
            }
            return defeated / (float)targets.Count;
        });
    }
}
