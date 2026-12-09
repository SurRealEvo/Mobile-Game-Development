using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    private int maxLives = 3;
    private int currentLives;
    public int CurrentLives => currentLives;
    private bool isDashing;
    private bool isTakingDamage;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        currentLives = maxLives;
        spriteRenderer = GetComponent<SpriteRenderer>(); 
    }

    public void TakeDamage(int damage, Vector2 enemyPosition)
    {

        if (isDashing || isTakingDamage)
            return;

        Debug.Log("TAKE DAMAGE CALLED");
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
        gameManager.EndGame();
    }

    private IEnumerator KnockbackRoutine(Vector2 direction)
    {
        Debug.Log("KNOCKBACK STARTED");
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

        float elapsedTime = 0f;
        float blinkInterval = 0.1f;

        while (elapsedTime < 1.2f)
        {
            spriteRenderer.enabled = false;

            yield return new WaitForSeconds(blinkInterval);

            spriteRenderer.enabled = true;

            yield return new WaitForSeconds(blinkInterval);

            elapsedTime += blinkInterval * 2f;
        }

        yield return new WaitForSeconds(1.2f);

        SetDamageInvincible(false);
    }


    // Update is called once per frame
    void Update()
    {
       
            
    }
}
