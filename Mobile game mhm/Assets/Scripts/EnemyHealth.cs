using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
     private ScoreManager scoreManager;
    private int currentHealth;
    private Animator animator;
    [SerializeField] private EnemyAI enemyAI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        currentHealth = maxHealth;
        scoreManager = FindFirstObjectByType<ScoreManager>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    private void Update()
    {
      
        
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
       

        if (currentHealth <= 0)
        {
            scoreManager.IncreaseScore();
            Destroy(gameObject);
        }

        enemyAI.TakeHit();
    }
}
