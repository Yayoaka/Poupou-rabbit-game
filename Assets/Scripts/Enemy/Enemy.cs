using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyAI : MonoBehaviour
{
    [Header("Déplacement")] 
    [SerializeField] private float speed = 5f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float detectionRange = 2f;

    [Header("Attaque")]
    [SerializeField] private float attackCooldown = 2.5f;
    [SerializeField] private float DealDamage = 0.1f;

    [Header("Stats")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("Références")]
    [SerializeField] private Transform player;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private LayerMask playerMask;
    [SerializeField] private Animator playerAnimator;
    private bool isPlayerParying;
    public GameObject uiWinGame;


    private Rigidbody2D rb;
    private Animator animator;
    
    private Health playerHealth;
    private Health enemyHealth;

    private bool isAttacking = false;
    private bool isDead = false;

    private void Awake()
    {
         enemyHealth = GetComponent<Health>();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        currentHealth = maxHealth;
        enemyHealth.OnDeath += HandleDeath;
    }

    void Update()
    {
        if (isDead || player == null) return;
        
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer > detectionRange)
        {
            SetIdle();
            return;
        }

        if (isAttacking)
        {
            return;
        }

        if (distanceToPlayer <= attackRange)
        {
            StartAttack();
        }
        else
        {
            ChasePlayer();
        }
    }

    private void ChasePlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity  = new Vector2(direction.x * speed, rb.linearVelocity.y);

        animator.SetBool("IsWalk", true);
        animator.SetBool("IfAttack", false);
        animator.SetBool("IfCharge", false);

        if (direction.x > 0.01f)
            spriteRenderer.flipX = false;
        else if (direction.x < -0.01f)
            spriteRenderer.flipX = true;
    }

    private void SetIdle()
    {
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("IsWalk", false);
        animator.SetBool("IfAttack", false);
        animator.SetBool("IfCharge", false);
    }

    private void StartAttack()
    {
        if (isAttacking) return;
        
        StartCoroutine(AttackSequence());
    }

    private IEnumerator AttackSequence()
    {
        isAttacking = true;
        rb.linearVelocity = Vector2.zero;

        int attackType = Random.Range(0, 2);
        
        if (attackType == 0)
        {
            yield return StartCoroutine(MeleeAttackSequence());
        }
        else
        {
            yield return StartCoroutine(ChargeAttackSequence());
        }
        
        yield return new WaitForSeconds(attackCooldown);
        
        isAttacking = false;
    }

    private IEnumerator MeleeAttackSequence()
    {
        animator.SetBool("IsWalk", false);
        animator.SetBool("IfAttack", true);
        
        yield return new WaitForSeconds(0.3f);
        
        //PerformMeleeAttack();
        
        yield return new WaitForSeconds(0.4f);

        animator.SetBool("IfAttack", false);
        
    }
    
    private void HandleDeath()
    {
        animator.SetTrigger("IsDeath");
        isDead = true;
    }
    
    public void OnDeathAnimationEnd()
    {
        //SceneManager.LoadScene("MainMenu");
        uiWinGame.SetActive(!uiWinGame.activeSelf);
    }

    private IEnumerator ChargeAttackSequence()
    {
        animator.SetBool("IfCharge", true);
        
        Vector2 chargeDirection = (player.position - transform.position).normalized;
        rb.AddForce(chargeDirection * speed * 500f);
        
        //StartCoroutine(ChargeDetection());
        
        yield return new WaitForSeconds(0.4f);

        
        animator.SetBool("IfCharge", false);
        rb.linearVelocity = Vector2.zero;
    }

    private void PerformMeleeAttack()
    {
        isPlayerParying = playerAnimator.GetBool("isParying");
        if (player == null || isDead) return;
        
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        if (distanceToPlayer <= attackRange)
        {
            Collider2D[] hitTargets = Physics2D.OverlapCircleAll(transform.position, attackRange, playerMask);
            
            foreach (Collider2D target in hitTargets)
            {
                Health playerHealth = target.GetComponent<Health>();
                if (playerHealth != null)
                {
                    if (isPlayerParying == false)
                    {
                        playerHealth.TakeDamage(DealDamage);
                    }
                    
                    playerHealth.TakeDamage(DealDamage * 0.5f);
                   
                }
            }
        }
    }

    private void ChargeDetection()
    {
        isPlayerParying = playerAnimator.GetBool("isParying");
        float chargeDuration = 0.8f;
        float timer = 0f;
        bool hasDealtDamage = false;

        while (timer < chargeDuration)
        {
            if (!hasDealtDamage)
            {
                Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange * 0.8f, playerMask);

                foreach (Collider2D playerHit in hits)
                {
                    Health playerHealth = playerHit.GetComponent<Health>();
                    if (playerHealth != null)
                    {
                        if (isPlayerParying == false)
                        {
                            playerHealth.TakeDamage(DealDamage);
                        }
                    
                        playerHealth.TakeDamage(DealDamage * 0.5f);

                        // Knockback du player
                        Rigidbody2D playerRb = playerHit.GetComponent<Rigidbody2D>();
                        if (playerRb != null)
                        {
                            Vector2 knockbackDirection = new Vector2(
                                (playerHit.transform.position.x - transform.position.x) * 0.7f, 0.3f).normalized;

                            playerRb.linearVelocity = Vector2.zero;
                            playerRb.AddForce(knockbackDirection * 1000f);
                        }

                        hasDealtDamage = true;
                        rb.linearVelocity = Vector2.zero;
                        break;
                    }
                }
            }

            timer += Time.deltaTime;
        }
    }
}