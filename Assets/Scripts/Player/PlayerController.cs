using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputAsset;
    [SerializeField] private int moveSpeed;
    [SerializeField] public float reducDamage;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer; 
    [SerializeField] private LayerMask enemyLayer; 
    [SerializeField] private GameObject feet;
    
    public GameObject uiGameOver;
    
    private Health playerHealth;
    private Mana playerMana;
    private FireballSpell fireballSpell;
    private HealAbility healAbility; 

    public float attackRange = 1f;
    public float attackDamage = 0.1f; 
    private float movement = 0f;
    private Rigidbody2D rb; 
    private bool isMoving = false;
    private float jumpInput = 0f;
    private float jumpSpeed = 8f;
    private bool isJumping = false;
    private float attackInput = 0f;
    private bool isAttacking = false;
    private float spellSlot1Input = 0f;
    private bool isUsingSpellSlot1 = false;
    private float healSlotInput = 0f; 
    private bool isHealing = false; 
    private float paryInput = 0f;
    private bool isDead = false;
    
    private bool isGrounded = false;
    private Animator animator;

    private void Awake() 
    {
        playerHealth = GetComponent<Health>();
        playerMana = GetComponent<Mana>();
        fireballSpell = GetComponent<FireballSpell>();
        healAbility = GetComponent<HealAbility>(); 
        
        if (playerHealth == null) Debug.LogError("Health component missing on PlayerController.");
        if (playerMana == null) Debug.LogError("Mana component missing on PlayerController.");
        if (fireballSpell == null) Debug.LogError("FireballSpell component missing on PlayerController.");
        if (healAbility == null) Debug.LogError("HealAbility component missing on PlayerController."); 
    }

    private void Start()
    {
        inputAsset.Enable();
        InputActionMap m = inputAsset.FindActionMap("Gameplay");

        m.FindAction("Move").started += moveCallback;
        m.FindAction("Move").performed += moveCallback;
        m.FindAction("Move").canceled += moveCallback;

        m.FindAction("Attack").started += attackCallback;
        m.FindAction("Attack").performed += attackCallback;
        m.FindAction("Attack").canceled += attackCallback;

        m.FindAction("SpellSlot1").started += spellSlot1Callback;
        m.FindAction("SpellSlot1").performed += spellSlot1Callback;
        m.FindAction("SpellSlot1").canceled += spellSlot1Callback;

        m.FindAction("Jump").started += jumpCallback;
        m.FindAction("Jump").performed += jumpCallback;
        m.FindAction("Jump").canceled += jumpCallback;
        
        m.FindAction("SpellSlot2").started += healSlotCallback;
        m.FindAction("SpellSlot2").performed += healSlotCallback;
        m.FindAction("SpellSlot2").canceled += healSlotCallback;
        
        m.FindAction("Pary").started += paryCallback;
        m.FindAction("Pary").performed += paryCallback;
        m.FindAction("Pary").canceled += paryCallback;
        
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        playerHealth.OnDeath += HandleDeath;
    }

    private void moveCallback(InputAction.CallbackContext obj)
    {
        movement = obj.ReadValue<float>();
        animator.SetBool("isWalking", movement != 0.0f);
    }

    private void attackCallback(InputAction.CallbackContext obj)
    {
        attackInput = obj.ReadValue<float>();
        isAttacking = attackInput != 0.0f;
        animator.SetBool("isAttacking", isAttacking);
    }

    private void spellSlot1Callback(InputAction.CallbackContext obj)
    {
        spellSlot1Input = obj.ReadValue<float>();
        isUsingSpellSlot1 = spellSlot1Input != 0.0f;
        animator.SetBool("isUsingSpellSlot1", isUsingSpellSlot1);
    }
    

    private void jumpCallback(InputAction.CallbackContext obj)
    {
        jumpInput = obj.ReadValue<float>();
        animator.SetBool("isJumping", jumpInput != 0.0f);
    }
    
    private void paryCallback(InputAction.CallbackContext obj)
    {
        paryInput = obj.ReadValue<float>();
        animator.SetBool("isParying", paryInput != 0.0f);
    }
    
    private void healSlotCallback(InputAction.CallbackContext obj)
    {
        healSlotInput = obj.ReadValue<float>();
        isHealing = healSlotInput != 0.0f;
    }

    private void HandleDeath()
    {
        isDead = true;
        animator.SetBool("isDying", true);
    }
    
    public void OnDeathAnimationEnd()
    {
        uiGameOver.SetActive(!uiGameOver.activeSelf);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & LayerMask.GetMask("Mob")) > 0)
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    private void FixedUpdate()
    {
        if(isDead) return;
        isMoving = animator.GetBool("isWalking");
        isAttacking = animator.GetBool("isAttacking");
        isJumping = animator.GetBool("isJumping");
        isUsingSpellSlot1 = animator.GetBool("isUsingSpellSlot1");
        
        
        isGrounded = Physics2D.OverlapCircle(feet.transform.position, 0.2f, groundLayer);
        animator.SetBool("isGrounded", isGrounded);
        
        if (movement < 0) spriteRenderer.flipX = true;
        if (movement > 0) spriteRenderer.flipX = false;
        
        if (isMoving)
        {
            rb.linearVelocity = new Vector2(movement * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
        }


        if (isAttacking)
        {
            Vector2 direction = spriteRenderer.flipX ? Vector2.left : Vector2.right;
            Vector2 origin = (Vector2)transform.position + direction * (attackRange / 2f);
            float radius = attackRange / 2f;

            Collider2D[] hits = Physics2D.OverlapCircleAll(origin, radius, enemyLayer);
            foreach (Collider2D hit in hits)
            {
                Health enemyHealth = hit.GetComponent<Health>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(attackDamage);
                }
            }
            isAttacking = false;
            animator.SetBool("isAttacking", false);
        }
        
        if (isJumping && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
        }
        
        if (isUsingSpellSlot1)
        {
            if (fireballSpell != null)
            {
                fireballSpell.TryCastFireball();
            }
            isUsingSpellSlot1 = false;
            animator.SetBool("isUsingSpellSlot1", false);
        }
        
        if (isHealing)
        {
            if (healAbility != null)
            {
                healAbility.TryUseHealingItem();
            }
            isHealing = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (spriteRenderer == null) return;
        Vector2 direction = spriteRenderer.flipX ? Vector2.left : Vector2.right;
        Vector2 origin = (Vector2)transform.position + direction * (attackRange / 4f);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(origin, attackRange / 4f);
    }
}