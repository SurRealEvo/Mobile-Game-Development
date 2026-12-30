using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float attackRange = 0.8f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackCooldown = 1f;

    private PlayerHealth playerHealth;
    private float attackTimer;

    private GameObject player;

    private Transform playerTransform;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
        playerTransform = player.transform;
        playerHealth = player.GetComponent<PlayerHealth>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        float distance = Vector2.Distance(transform.position, playerTransform.position);

        if (distance <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;

            attackTimer -= Time.fixedDeltaTime;

            if (attackTimer <= 0f)
            {
                Debug.Log("Enemy attack");
                playerHealth.TakeDamage(damage, transform.position);
                attackTimer = attackCooldown;
            }
        }
        else
        {
            Vector2 direction = (playerTransform.position - transform.position).normalized;
            if (direction.x > 0.1f)
            {
                spriteRenderer.flipX = false;
            }
            else if (direction.x < -0.1f)
            {
                spriteRenderer.flipX = true;
            }

            rb.linearVelocity = direction * moveSpeed;
            animator.SetFloat("Speed", rb.linearVelocity.magnitude);
        }

        
    }
}
