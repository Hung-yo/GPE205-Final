using UnityEngine;

public class Health : MonoBehaviour
{
    public float currentHealth;
    public float maxHealth;
    public Death death;
    public AudioClip takeDamageSound;
    public AudioSource audioSource;
    public event System.Action<float, GameObject> OnDamaged;
    public event System.Action<float, float, GameObject> OnHealthChanged;

    public void TakeDamage(float amount, GameObject damageSource)
    {
        currentHealth -= amount;
        OnDamaged?.Invoke(amount, damageSource);
        OnHealthChanged?.Invoke(currentHealth, maxHealth, gameObject);
        if (currentHealth <= 0)
        {   
            death.Die();
        }

    }

    public void TakeDamage(float amount)
    {
        if (takeDamageSound != null)
        {
            audioSource.PlayOneShot(takeDamageSound);
        }
        currentHealth -= amount;
        OnHealthChanged?.Invoke(currentHealth, maxHealth, gameObject);
        if (currentHealth <= 0)
        {
            death.Die();
        }
        
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        OnHealthChanged?.Invoke(currentHealth, maxHealth, gameObject);
    }
    
}
