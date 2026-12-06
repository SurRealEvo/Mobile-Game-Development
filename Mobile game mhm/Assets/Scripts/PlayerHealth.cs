using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    private int maxLives = 3;
    private int currentLives;
    private bool isInvincible;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        currentLives = maxLives;
    }

    public void TakeDamage(int damage, Vector2 enemyPosition)
    {
        if (isInvincible)
            return;

        currentLives -= damage;

        Debug.Log("Player health:" + currentLives);

        Vector2 knockbackDirection = ((Vector2)transform.position - enemyPosition).normalized;

        StartCoroutine(KnockbackRoutine(knockbackDirection));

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

    public void SetInvincible()
    {
        isInvincible = true;
    }

    public void DisableInvincible()
    {
        isInvincible = false;
    }

    // Update is called once per frame
    void Update()
    {
       
            
    }
}
