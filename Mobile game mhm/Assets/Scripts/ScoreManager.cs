using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    private int score = 0;
    public int CurrentScore => score;
    [SerializeField] private TMP_Text scoreText;
    

    public void IncreaseScore()
    {
        score++;
        scoreText.text = "Score: " + score;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
