using System;
using UnityEngine;

[ExecuteAlways]
public class SimpleHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth = 100;

    public event Action<int, int> HealthChanged;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public float HealthPercent => (float)currentHealth / maxHealth;

    private void OnEnable()
    {
        ClampHealth();
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void OnValidate()
    {
        ClampHealth();
        HealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (amount > 0)
        {
            SetHealth(currentHealth - amount);
        }
    }

    public void Heal(int amount)
    {
        if (amount > 0)
        {
            SetHealth(currentHealth + amount);
        }
    }

    public void SetHealth(int value)
    {
        currentHealth = Mathf.Clamp(value, 0, maxHealth);
        HealthChanged?.Invoke(currentHealth, maxHealth);

        if (Application.isPlaying && currentHealth <= 0)
        {
            OnHealthEmpty();
        }
    }

    protected virtual void OnHealthEmpty()
    {
    }

    private void ClampHealth()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }
}
