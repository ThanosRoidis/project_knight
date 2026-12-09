using TMPro;
using UnityEngine;

public class PlayerUI : Shared.Singleton<PlayerUI>
{
    [SerializeField] private PointBar healthBar;
    [SerializeField] private PointBar staminaBar;

    private Actor player;

    void Start()
    {
        if (PlayerController.Instance != null) {
            player = PlayerController.Instance.GetComponent<Actor>();
        }

        if (player == null) return;

        player.HealthChanged += OnPlayerHealthChanged;
        player.StaminaChanged += OnPlayerStaminaChanged;
        RefreshUI();
    }

    private void OnDestroy()
    {
        if (player != null) {
            player.HealthChanged -= OnPlayerHealthChanged;
            player.StaminaChanged -= OnPlayerStaminaChanged;
        }
    }

    private void OnPlayerStaminaChanged(Actor actor)
    {
        if (player != actor) return;
        RefreshStaminaBar();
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
        RefreshStaminaBar();
    }

    private void RefreshStaminaBar()
    {
        if (staminaBar == null || player == null) return;

        staminaBar.gameObject.SetActive(player.UsesStamina);
        if (!player.UsesStamina) return;

        staminaBar.SetMaxPoints(Mathf.RoundToInt(player.MaxStamina));
        staminaBar.SetPoints(Mathf.RoundToInt(player.CurrentStamina));
    }

    private void RefreshHealthBar()
    {
        if (healthBar == null || player == null) return;

        healthBar.SetMaxPoints(player.MaxHealth);
        healthBar.SetPoints(player.CurrentHealth);
    }
}
