
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    public bool IsDead => currentHealth <= 0f;

    public void TakeDamage(float damage)
    {
        if (IsDead) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        Debug.Log("GILLA Health: " + currentHealth);

        if (IsDead)
            Die();
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    private void Die()
    {
        Debug.Log("Player eliminated!");
    }

    public void Respawn()
    {
        currentHealth = maxHealth;
    }
}
