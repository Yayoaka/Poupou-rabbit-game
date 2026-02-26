using UnityEngine;

public class Fireball : MonoBehaviour
{
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float damageAmount = 10f; // Dégâts que cette boule de feu inflige
    [SerializeField] private float lifetime = 2f; 

    
    void Start() {
        Destroy(gameObject, lifetime);
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Vérifier si la collision est avec une entité de la couche "enemyLayer"
        if (((1 << collision.gameObject.layer) & enemyLayer) != 0)
        {
            Health health = collision.GetComponent<Health>();
            if (health != null)
            {
                health.TakeDamage(damageAmount);
            }
        }

        Destroy(gameObject); // La boule disparaît à l’impact
    }

    // Optionnel : permettre au lanceur de définir les dégâts
    public void SetDamage(float damage)
    {
        damageAmount = damage;
    }
}