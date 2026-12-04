using UnityEngine;
using UnityEngine.InputSystem;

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

    public void TakeDamage(int damage)
    {
        if (isInvincible)
            return;

        currentLives -= damage;

        Debug.Log("Player health:" + currentLives);

        if (currentLives <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player died");
        Destroy(this);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            TakeDamage(1);
        }
            
    }
}
