using Unity.VisualScripting;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private float dashSpeed = 24f;
    [SerializeField] private float dashDuration = 0.16f;

    [SerializeField] private AttackHitbox attackHitbox;
  

    private Rigidbody2D rb;
    private PlayerMovement playerMovement;

    private PlayerHealth playerHealth;


    private bool isAttacking;
    private float dashTimer;
    private Vector2 dashDirection;
    private Animator animator;

    private SpriteRenderer spriteRenderer;
    
    [SerializeField] private float parryDuration = 0.25f;
    [SerializeField] private float parryCooldown = 0.7f;
    private float parryTimer;
    private float parryCooldownTimer;

    public bool isParrying => parryTimer > 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerMovement = GetComponent<PlayerMovement>();
        playerHealth = GetComponent<PlayerHealth>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (parryTimer > 0f)
            parryTimer -= Time.deltaTime;

        if (parryCooldownTimer > 0f)
            parryCooldownTimer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (!isAttacking)
            return;

        rb.linearVelocity = dashDirection * dashSpeed;

        dashTimer -= Time.fixedDeltaTime;

        if (dashTimer <= 0f)
        {
            EndDash();
        }
    }

    public void TryStartDash(Vector2 direction)
    {
        if (isAttacking)
            return;

        StartDash(direction);
    }

    public void TryParry()
    {
        if (isAttacking || parryTimer > 0f)
            return;
        parryTimer = parryDuration;
        parryCooldownTimer = parryCooldown;

        animator.SetTrigger("Parry");

        Debug.Log("parrryyyyyyyy");
    }
    private void StartDash(Vector2 direction)
    {
        isAttacking = true;
        animator.SetTrigger("Attack");
        dashTimer = dashDuration;
        dashDirection = direction.normalized;
        if (dashDirection.x > 0.1f)
        {
            spriteRenderer.flipX = false;
        }
        else if (dashDirection.x < -0.1f)
        {
            spriteRenderer.flipX = true;
        }
        attackHitbox.transform.position =
            transform.position + (Vector3)(dashDirection * 0.7f);
        attackHitbox.EnableHitbox();
        playerHealth.SetDashInvincible(true);

        playerMovement.SetAttackMovementOverride(true);
    }

    private void EndDash()
    {
        isAttacking = false;
        rb.linearVelocity = Vector2.zero;
        attackHitbox.DisableHitbox();
        playerHealth.SetDashInvincible(false);

        playerMovement.SetAttackMovementOverride(false);

    }
}
