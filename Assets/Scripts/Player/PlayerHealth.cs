using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    private UIManager uiManager;

    void Start()
    {
        currentHealth = maxHealth;
        uiManager = FindObjectOfType<UIManager>();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        
        if (uiManager != null)
            uiManager.UpdateHealthBar(currentHealth / maxHealth);
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        
        if (uiManager != null)
            uiManager.UpdateHealthBar(currentHealth / maxHealth);
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
