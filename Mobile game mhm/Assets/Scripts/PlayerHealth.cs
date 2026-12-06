using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    private int maxLives = 3;
    private int currentLives;
    private bool isDashing;
    private bool isTakingDamage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        currentLives = maxLives;
    }

    public void TakeDamage(int damage, Vector2 enemyPosition)
    {
        if (isDashing || isTakingDamage)
            return;

        currentLives -= damage;

        Debug.Log("Player health:" + currentLives);

        Vector2 knockbackDirection = ((Vector2)transform.position - enemyPosition).normalized;

        StartCoroutine(KnockbackRoutine(knockbackDirection));
        StartCoroutine(DamageInvincibilityRoutine());

        if (currentLives <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player died");
        Destroy(gameObject);
    }

    private IEnumerator KnockbackRoutine(Vector2 direction)
    {
        GetComponent<PlayerMovement>().ApplyKnockback(direction * 8f);
       

        yield return new WaitForSeconds(0.2f);

        GetComponent<PlayerMovement>().EndKnockback();
       
    }

    public void SetDashInvincible(bool value)
    {
        isDashing = value;
    }
    public void SetDamageInvincible(bool value)
    {
        isTakingDamage = value;
    }

    private IEnumerator DamageInvincibilityRoutine()
    {
        SetDamageInvincible(true);

        yield return new WaitForSeconds(1.2f);

        SetDamageInvincible(false);
    }


    // Update is called once per frame
    void Update()
    {
       
            
    }
}
