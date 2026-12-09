using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    private int score = 0;
    public int CurrentScore => score;
    private int highScore;
    private bool isNewPersonalBest;

    public int HighScore => highScore;
    public bool IsNewPersonalBest => isNewPersonalBest;
    [SerializeField] private TMP_Text scoreText;

    private void Awake()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }
    public void IncreaseScore()
    {
        score++;

        scoreText.text = "Score: " + score;

        if (score > highScore)
        {
            highScore = score;
            isNewPersonalBest = true;

            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();

            Debug.Log("NEW PERSONAL BEST!");
        }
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
