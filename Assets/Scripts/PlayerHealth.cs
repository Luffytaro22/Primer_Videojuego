using System;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)]
    private int maximumHealth = 100;

    public int MaximumHealth => maximumHealth;
    public int CurrentHealth { get; private set; }

    public event Action<int, int> HealthChanged;
    public event Action Died;
    private AudioController audioController;

    public void RestoreFullHealth()
    {
        CurrentHealth = maximumHealth;
        HealthChanged?.Invoke(CurrentHealth, maximumHealth);
    }

    private void Awake()
    {
        maximumHealth = Mathf.Max(1, maximumHealth);
        CurrentHealth = maximumHealth;
        audioController = GetComponent<AudioController>();
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || CurrentHealth <= 0)
        {
            return;
        }

        if (audioController != null)
        {
            audioController.PlayHit();
        }

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        HealthChanged?.Invoke(CurrentHealth, maximumHealth);

        if (CurrentHealth == 0)
        {
            Died?.Invoke();
            if(audioController != null)
            {
                audioController.PlayDefeat();
            }
        }
    }
}
