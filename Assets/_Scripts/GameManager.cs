using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Singleton instance so other scripts can access it easily via GameManager.Instance.
    public static GameManager Instance { get; private set; }

    // Represents the possible states of the game loop and UI behavior.
    public enum GameState
    {
        Playing,
        Paused,
        GameOver,
        LevelCompleted
    }
    
    // Tracks the current state and allows other systems to react via events.
    public GameState CurrentState { get; private set; }
    
    // Event fires whenever the game transitions to a new state.
    public event Action<GameState> OnGameStateChanged;
    
    // initialize variables or states before the application starts.
    private void Awake()
    {
        // Set up the Singleton pattern: ensure only one instance exists per scene.
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            // Prevent duplicate instances from being instantiated via prefabs or runtime spawns.
            Destroy(gameObject);
            return;
        }
        
        // Set the initial game state to Playing.
        CurrentState = GameState.Playing;
        
        // Make cursor visible and unlocked.
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Updates the current game state and safely broadcasts it to listeners.
    private void SetState(GameState newState)
    {
        CurrentState = newState;
        OnGameStateChanged?.Invoke(CurrentState);
    }

    // Pause game function.
    public void TogglePause(bool isPaused)
    {
        // Prevent pausing or resuming when the game is over or the level is completed.
        if (CurrentState != GameState.Playing && CurrentState != GameState.Paused) return;
        
        SetState(isPaused ? GameState.Paused : GameState.Playing);
        
        // Freeze/Unfreeze time based on pause state.
        Time.timeScale = isPaused ? 0f : 1f;

        // Make the cursor visible/invisible.
        Cursor.visible = isPaused;
        
        // Lock or unlock the cursor depending on the pause state.
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        
        // Display pause action status to the console for debugging.
        Debug.Log(isPaused ? "paused" : "unpaused");
    }

    // Level complete function. Transitions UI, cursor, and state appropriately.
    public void CompleteLevel()
    {
        // Prevent completing the level if the game is already over or completed.
        if (CurrentState != GameState.Playing && CurrentState != GameState.Paused) return;
        
        // Ensure timescale is unfrozen for UI interaction.
        Time.timeScale = 1f;
        
        // Make the cursor visible and unlocked for UI interaction.
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
        SetState(GameState.LevelCompleted);
        
        // Display Level Completed message to the console.
        Debug.Log("Level Completed");
    }

    // Game over function.
    public void EndGame()
    {
        // Prevent game over from triggering if the game is already over or the level is completed.
        if (CurrentState != GameState.Playing && CurrentState != GameState.Paused) return;
        
        // Unfreeze time.
        Time.timeScale = 1f;
        
        // Make cursor visible and unlocked.
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
        SetState(GameState.GameOver);
        
        // Display GAME OVER message to the console.
        Debug.Log("Game Over");
    }   

    // Restart last level played function. Loads the current scene again.
    public void Restart()
    {
        // Unfreeze time.
        Time.timeScale = 1f;
        
        // Reload the active scene to restart the level.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Loads a specific scene by name with safe timescale handling.
    public void LoadScene(string sceneName)
    {
        // Unfreeze time.
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
    
    // Called when a GameObject or component is about to be destroyed.
    private void OnDestroy()
    {
        // Prevent a destroyed Game Manager from remaining referenced by Instance.
        if (Instance == this)
            Instance = null;
    }
}
