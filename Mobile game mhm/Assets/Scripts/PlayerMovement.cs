using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;



public class PlayerMovement : MonoBehaviour
{

    [UnitHeaderInspectable("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    
    [SerializeField] private FloatingJoystick joystick;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    private bool attackMovementOverride;
    private bool knockbackMovementOverride;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        moveInput = Vector2.ClampMagnitude(joystick.Direction, 1f);
        animator.SetFloat("Speed", moveInput.magnitude);

        if (moveInput.x > 0.1f)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput.x < -0.1f)
        {
            spriteRenderer.flipX = true;
        }
    }

    private void FixedUpdate()
    {
        if (attackMovementOverride || knockbackMovementOverride)
            return;


        rb.linearVelocity = moveInput * moveSpeed;
    }

    public void SetAttackMovementOverride(bool isActive)
    {
        attackMovementOverride = isActive;
        rb.linearVelocity = Vector2.zero;
    }
    public void ApplyKnockback(Vector2 velocity)
    {
        knockbackMovementOverride = true;
        rb.linearVelocity = velocity;
    }

    public void EndKnockback()
    {
        knockbackMovementOverride = false;
    }
}
