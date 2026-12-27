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

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        moveInput = Vector2.ClampMagnitude(joystick.Direction, 1f);
        animator.SetFloat("Speed", moveInput.magnitude);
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
