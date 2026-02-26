using UnityEngine;

public class HealAbility : MonoBehaviour
{
    [SerializeField] private float healPercentage = 0.15f; // % de vie max à restaurer
    [SerializeField] private int maxHealingItems = 3; // Nombre maximum d'items de soin que l'entité peut porter
    private int currentHealingItems; // Nombre actuel d'items de soin

    private Health healthComponent; // Référence au composant Health
    [SerializeField] private ObjectUIController healObjectUI;

    void Awake()
    {
        healthComponent = GetComponent<Health>();
        if (healthComponent == null)
        {
            Debug.LogError("Le composant Health est requis pour HealAbility sur " + gameObject.name);
        }
        currentHealingItems = maxHealingItems; // Initialiser le nombre d'items au maximum au démarrage
        healObjectUI.SetNbObject(currentHealingItems);
    }

    /// <summary>
    /// Tente d'utiliser un item de soin pour restaurer de la vie.
    /// </summary>
    /// <returns>True si l'item a été utilisé et que la vie a été restaurée, False sinon.</returns>
    public bool TryUseHealingItem()
    {
        if (healthComponent == null)
        {
            return false;
        }

        if (currentHealingItems <= 0)
        {
            return false;
        }

        if (healthComponent.GetCurrentHealth() >= healthComponent.GetMaxHealth())
        {
            return false;
        }

        float healAmount = healthComponent.GetMaxHealth() * healPercentage; // Calcul du montant de soin
        healthComponent.RestoreHealth(healAmount); // Supposons que Health.cs ait une méthode RestoreHealth
        currentHealingItems--; // Consommer un item
        healObjectUI.SetNbObject(currentHealingItems);
        return true;
    }
    
    public void AddHealingItems(int amount)
    {
        currentHealingItems = Mathf.Min(maxHealingItems, currentHealingItems + amount);
    }

    public int GetCurrentHealingItems()
    {
        return currentHealingItems;
    }

    public int GetMaxHealingItems()
    {
        return maxHealingItems;
    }
}