using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float attackRange = 0.8f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackCooldown = 0.3f;

    private PlayerHealth playerHealth;
    private float attackTimer;

    private GameObject player;

    private Transform playerTransform;
    private PlayerCombat playerCombat;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private float attackWindup = 0.5f;
    private bool isAttacking;
    [SerializeField] private float hurtDuration = 0.5f;

    private bool isHurt;
    private Coroutine hurtCoroutine;
    private Coroutine attackCoroutine;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
        playerTransform = player.transform;
        playerHealth = player.GetComponent<PlayerHealth>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCombat = player.GetComponent<PlayerCombat>();
    }
    
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        
        if (isHurt)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetFloat("Speed", 0f);
            return;
        }

       
        if (isAttacking)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            playerTransform.position
        );

        if (distance <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetFloat("Speed", 0f);

            attackTimer -= Time.fixedDeltaTime;

            if (attackTimer <= 0f)
            {
                attackCoroutine = StartCoroutine(AttackRoutine());
            }
        }
        else
        {
            Vector2 direction =
                (playerTransform.position - transform.position).normalized;

            if (direction.x > 0.1f)
                spriteRenderer.flipX = false;
            else if (direction.x < -0.1f)
                spriteRenderer.flipX = true;

            rb.linearVelocity = direction * moveSpeed;
            animator.SetFloat("Speed", rb.linearVelocity.magnitude);
        }
    }
    public void TakeHit()
    {
        if (hurtCoroutine != null)
        {
            StopCoroutine(hurtCoroutine);
        }

        // Cancel an attack if the enemy gets hit
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        isAttacking = false;
        isHurt = true;

        rb.linearVelocity = Vector2.zero;

        animator.SetFloat("Speed", 0f);
        animator.SetTrigger("Hurt");

        hurtCoroutine = StartCoroutine(HurtRoutine());
    }

    private IEnumerator HurtRoutine()
    {
        yield return new WaitForSeconds(hurtDuration);

        isHurt = false;
        hurtCoroutine = null;
    }
    private IEnumerator AttackRoutine()
    {
        isAttacking = true;

        rb.linearVelocity = Vector2.zero;

        animator.SetTrigger("Attack");

        attackTimer = attackCooldown;

        yield return new WaitForSeconds(attackWindup);

        if (!isHurt)
        {
            float distance = Vector2.Distance(
                transform.position,
                playerTransform.position
            );

            if (distance <= attackRange )
            {
                if (playerCombat.isParrying)
                {
                    Debug.Log("ENEMY PARRIED X");
                    TakeHit();
                }
                else
                {
                    playerHealth.TakeDamage(damage, transform.position);
                }
            }
            
            
        }

        isAttacking = false;
        attackCoroutine = null;
    }
}
