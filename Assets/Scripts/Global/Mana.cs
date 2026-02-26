using UnityEngine;

public class Mana : MonoBehaviour
{
    [SerializeField] private float maxMana = 1f;
    private float currentMana;
    [SerializeField] private float manaRegenRate = 0.1f; // % par tick
    [SerializeField] private float manaRegenDelay = 0.3f;
    [SerializeField] private BarController manaBar;
    private float lastManaRegenTime = 0f;

    public float CurrentMana => currentMana; // Propriété en lecture seule pour le mana actuel
    public float MaxMana => maxMana; // Propriété en lecture seule pour le mana maximum

    void Start()
    {
        currentMana = maxMana;
        lastManaRegenTime = Time.time; // Initialiser le temps de la dernière régénération
    }

    void Update() // Utiliser Update pour la régénération du mana
    {
        if (Time.time - lastManaRegenTime >= manaRegenDelay)
        {
            RegenerateMana();
        }
    }

    private void RegenerateMana()
    {
        currentMana = Mathf.Min(maxMana, currentMana + maxMana * (manaRegenRate / 100f));
        lastManaRegenTime = Time.time;
        manaBar.SetValue(currentMana);
    }

    public bool TryConsumeMana(float amount)
    {
        if (currentMana >= amount)
        {
            currentMana -= amount;
            manaBar.SetValue(currentMana);
            return true;
        };
        return false;
    }

    public void RestoreMana(float amount)
    {
        currentMana = Mathf.Min(maxMana, currentMana + amount);
    }
}