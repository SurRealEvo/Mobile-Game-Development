
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private CanvasGroup gameOverTextGroup;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text ScoreText;
    [SerializeField] private ScoreManager scoreManager;


    private bool gameEnded;

    public void EndGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        gameOverPanel.SetActive(true);
        ScoreText.alpha = 0;

        finalScoreText.text = "SCORE: " + scoreManager.CurrentScore;

        Time.timeScale = 0f;

        
        float elapsed = 0f;
        float fadeDuration = 0.8f;

        Color backgroundColor = backgroundImage.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            backgroundColor.a = Mathf.Lerp(0f, 0.75f, elapsed / fadeDuration);
            backgroundImage.color = backgroundColor;
            yield return null;
        }

        backgroundColor.a = 0.75f;
        backgroundImage.color = backgroundColor;

        
        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            gameOverTextGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / fadeDuration);
            yield return null;
        }

        gameOverTextGroup.alpha = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
