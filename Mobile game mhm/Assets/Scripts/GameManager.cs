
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
    [SerializeField] private CanvasGroup personalBestTextGroup;
    [SerializeField] private TMP_Text gameOverTitleText;
    [SerializeField] private GameObject startPanel;
    private bool gameStarted;

    private bool personalBestNotificationShown;

    private bool gameEnded;
    private static bool restartImmediately;

    private void Start()
    {
        if (restartImmediately)
        {
            restartImmediately = false;
            gameStarted = true;
            startPanel.SetActive(false);
            Time.timeScale = 1f;

        }
        else
        {
            Time.timeScale = 0f;
            startPanel.SetActive(true);
        }
        
    }

    public void StartGame()
    {
        gameStarted = true;
        startPanel.SetActive(false);
        Time.timeScale = 1f;
    }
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

        finalScoreText.text = "SCORE: " + scoreManager.CurrentScore +"\n"+ "\nPERSONAL BEST: " + scoreManager.HighScore;

        if (scoreManager.IsNewPersonalBest)
        {
            gameOverTitleText.text = "NEW PERSONAL BEST!";
        }
        else
        {
            gameOverTitleText.text = "GAME OVER";
        }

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
        restartImmediately = true; 
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    private IEnumerator PersonalBestNotification()
    {
        personalBestTextGroup.gameObject.SetActive(true);

        float duration = 0.5f;
        float elapsed = 0f;

        // Fade in
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            personalBestTextGroup.alpha = Mathf.Lerp(0f, 1f, elapsed / duration);
            yield return null;
        }

        personalBestTextGroup.alpha = 1f;

        // Stay visible
        yield return new WaitForSecondsRealtime(2f);

        // Fade out
        elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            personalBestTextGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            yield return null;
        }

        personalBestTextGroup.alpha = 0f;
        personalBestTextGroup.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (scoreManager.IsNewPersonalBest && !personalBestNotificationShown)
        {
            personalBestNotificationShown = true;
            StartCoroutine(PersonalBestNotification());
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (gameEnded)
            return;

        if (pauseStatus)
        {
            Time.timeScale = 0f;
            Debug.Log("Game paused - application backgrounded");
        }
        else if (gameStarted && !pauseStatus)
        {
            Time.timeScale = 1f;
        }
        else
        {
            Time.timeScale = 1f;
            Debug.Log("Game resumed - application foregrounded");
        }
    }

}
