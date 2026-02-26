using UnityEngine;

public class FireballSpell : MonoBehaviour
{
    [SerializeField] private GameObject fireballPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireballSpeed = 20f;
    [SerializeField] private float fireballCooldown = 4f;
    [SerializeField] private float manaCostPercentage = 0.15f; // Coût en % du mana max

    private float lastFireTime = -Mathf.Infinity;
    private Mana manaComponent; // Référence au composant Mana
    private SpriteRenderer spriteRenderer; // Pour déterminer la direction

    void Awake() // Utiliser Awake pour s'assurer que les références sont prêtes
    {
        manaComponent = GetComponent<Mana>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (manaComponent == null)
        {
            Debug.LogError("Le composant Mana est requis pour FireballAbility sur " + gameObject.name);
        }
        if (spriteRenderer == null)
        {
            Debug.LogError("Le composant SpriteRenderer est requis pour FireballAbility sur " + gameObject.name);
        }
    }

    public bool TryCastFireball()
    {
        if (Time.time - lastFireTime < fireballCooldown)
        {
            return false;
        }

        if (manaComponent == null) return false; // S'assurer que le composant Mana existe

        float manaCost = manaComponent.MaxMana * manaCostPercentage;
        if (!manaComponent.TryConsumeMana(manaCost))
        {
            return false;
        }

        lastFireTime = Time.time;

        // Instanciation de la boule de feu
        Vector2 direction = spriteRenderer.flipX ? Vector2.left : Vector2.right;
        GameObject fireball = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);
        Rigidbody2D rb = fireball.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * fireballSpeed;
        }
        else
        {
            Debug.LogError("Le prefab de la boule de feu n'a pas de Rigidbody2D.");
        }


        // Vous pouvez passer des informations sur les dégâts ici
        // Fireball fb = fireball.GetComponent<Fireball>();
        // if (fb != null)
        // {
        //     // Exemple : Passer une valeur de dégâts fixe ou basée sur le lanceur
        //     // fb.SetDamage(10); // Par exemple, si la boule de feu a sa propre valeur de dégâts
        // }

        return true;
    }
}