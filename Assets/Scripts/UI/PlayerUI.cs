using TMPro;
using UnityEngine;

public class PlayerUI : Shared.Singleton<PlayerUI>
{
    [SerializeField] private PointBar healthBar;

    private Actor player;

    void Start()
    {
        if (PlayerController.Instance != null) {
            player = PlayerController.Instance.GetComponent<Actor>();
        }

        if (player == null) return;

        player.HealthChanged += OnPlayerHealthChanged;
        RefreshUI();
    }

    private void OnDestroy()
    {
        if (player != null) {
            player.HealthChanged -= OnPlayerHealthChanged;
        }
    }

    private void OnPlayerHealthChanged(Actor actor)
    {
        if (player != actor) return;
        RefreshHealthBar();
    }

    private void RefreshUI()
    {
        if (player == null) return;

        RefreshHealthBar();
    }

    private void RefreshHealthBar()
    {
        if (healthBar == null || player == null) return;

        healthBar.SetMaxPoints(player.MaxHealth);
        healthBar.SetPoints(player.CurrentHealth);
    }
}
