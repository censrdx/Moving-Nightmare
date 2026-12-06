using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI")]

    // Reference to the Score UI GameObject.
    [SerializeField] private GameObject scoreTextUI;

    // Reference to the Pause Menu UI.
    [SerializeField] private GameObject pauseMenuUI;

    // Reference to the Complete Level UI.
    [SerializeField] private GameObject levelCompleteUI;

    // Reference to the Game Over UI.
    [SerializeField] private GameObject gameOverUI;

    [Header("Score")]

    // Reference to the Score Script.
    [SerializeField] private Score score;

    // Reference to the TMP component that displays the final score.
    [SerializeField] private TMP_Text finalScoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created.
    private void Start()
    {
        // Subscribe to the GameManager state change event.
        GameManager.Instance.OnGameStateChanged += UpdateUI;

        // Unsubscribe from the event to prevent unwanted callbacks.
        UpdateUI(GameManager.Instance.CurrentState);
    }

    // Handles UI visibility based on game state.
    private void UpdateUI(GameManager.GameState state)
    {
        // Display the Score UI only while playing.
        scoreTextUI.SetActive(state == GameManager.GameState.Playing);

        // Display the Pause Menu only while game is paused.
        pauseMenuUI.SetActive(state == GameManager.GameState.Paused);

        // Display the Level Complete UI when the level is completed.
        levelCompleteUI.SetActive(state == GameManager.GameState.LevelCompleted);

        // Display the Game Over UI when the game is over.
        gameOverUI.SetActive(state == GameManager.GameState.GameOver);

        // Update the final score when the level is completed.
        if (state == GameManager.GameState.LevelCompleted)
        {
            finalScoreText.text = score.CurrentScore.ToString();
        }
    }

    // Called when a GameObject or component is about to be destroyed.
    private void OnDestroy()
    {
        // Unsubscribe when the canvas is destroyed.
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameStateChanged -= UpdateUI;
    }
}