using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    // Singleton - lets other scripts access GameManager easily
    public static GameManager instance;

    [Header("UI Elements")]
    public TextMeshProUGUI enemyCountText;
    public GameObject winScreen;

    [Header("Settings")]
    public int totalEnemies = 5;

    private int enemiesRemaining;

    void Awake()
    {
        // Set up singleton
        instance = this;
    }

    void Start()
    {
        StartGame();
    }

    void StartGame()
    {
        enemiesRemaining = totalEnemies;
        winScreen.SetActive(false);
        UpdateUI();
    }

    public void OnEnemyDestroyed()
    {
        enemiesRemaining--;
        Debug.Log("Enemy destroyed! Remaining: " + enemiesRemaining);
        UpdateUI();
        CheckWinCondition();
    }

    void UpdateUI()
    {
        if (enemyCountText != null)
        {
            enemyCountText.text = "Enemies: " + enemiesRemaining;
        }
    }

    void CheckWinCondition()
    {
        if (enemiesRemaining <= 0)
        {
            ShowWinScreen();
        }
    }

    void ShowWinScreen()
    {
        Debug.Log("YOU WIN!");
        winScreen.SetActive(true);
        Time.timeScale = 0f; // Pause the game
    }

    public void ResetGame()
    {
        Time.timeScale = 1f; // Unpause
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}