using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    // Expose pauseAction in the Unity Inspector to drag an Input Action asset into it.
    [SerializeField] private InputActionReference pauseAction;
    
    // Called when a component of an active GameObject is first enabled.
    private void OnEnable()
    {
        pauseAction.action.performed += OnPausePerformed;
        pauseAction.action.Enable();
    }

    // Called when a component itself is disabled or its parent GameObject is deactivated.
    private void OnDisable()
    {
        pauseAction.action.performed -= OnPausePerformed;
        pauseAction.action.Disable();
    }

    // Called when the Pause Input Action is performed.
    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        // Reads the pause state directly from GameManager.
        var currentState = GameManager.Instance.CurrentState;
        
        // Checks if pausing/unpausing is allowed.
        var isValidToggle = currentState is GameManager.GameState.Playing or GameManager.GameState.Paused;
        
        // Stops execution in terminal state.
        if (!isValidToggle) return;
        
        // Inverts the current state to determine the next pause state.
        var nextIsPaused = currentState != GameManager.GameState.Paused;
        
        // Call function from GameManager to determine current game state.
        GameManager.Instance.TogglePause(nextIsPaused);
    }

    // Resume Button.
    public void Resume()
    {
        // Prevent potential crashes if PauseController initializes before GameManager script.
        if (GameManager.Instance ==  null)  return;
        
        // Resume state only if game is currently paused.
        if (GameManager.Instance.CurrentState != GameManager.GameState.Paused)  return;
        
        // Call function from GameManager to determine current game state.
        GameManager.Instance.TogglePause(false);
    }

    // Load the main menu.
    public void LoadMenu()
    {
        GameManager.Instance?.LoadScene("Menu");
    }

    // Restart current level.
    public void Restart()
    {
        GameManager.Instance?.Restart();
    }
}