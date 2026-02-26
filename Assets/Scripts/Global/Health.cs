using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth = 1f;
    public BarController healthBar;
    [SerializeField] private float currentHealth;
    private PauseMenu pauseMenu;
    private bool isPlayer = false; // NOUVEAU : Indique si cette instance de Health appartient au joueur
    
    public event Action OnDeath;

    void Awake()
    {
        currentHealth = maxHealth;
        // Tenter de trouver le composant PauseMenu dans la scène
        pauseMenu = GetComponent<PauseMenu>();
        if (pauseMenu == null)
        {
            Debug.LogError("PauseMenu component not found in the scene. Make sure it's present and active.");
        }

        // NOUVEAU : Vérifier si ce GameObject est le joueur en cherchant le PlayerController
        if (GetComponent<PlayerController>() != null)
        {
            isPlayer = true;
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        healthBar.SetValue(currentHealth);

        if (currentHealth <= 0)
        {
            OnDeath?.Invoke();
        }
    }

    public void RestoreHealth(float amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        healthBar.SetValue(currentHealth);
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }
}