using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelComplete : MonoBehaviour
{
    [Header("Level Settings")]
    
    // Reference the next level in the index.
    [SerializeField] private string nextLevel = "Level02";
    [SerializeField] private int levelToUnlock = 2;

    // Start is called before the first frame update.
    private void Start()
    {
        // Use player prefs to set up progress.
        PlayerPrefs.SetInt("levelReached", levelToUnlock);
    }
    // Called when the player successfully beats the level
    public void LoadNextLevel()
    {
        // Check what level the player has reached.
        var currentLevelReached = PlayerPrefs.GetInt("levelReached", 1);

        // Checks if the next level is higher indexed than current level.
        if (levelToUnlock > currentLevelReached)
        {
            // Only update progress if this level unlocks a higher milestone than before.
            PlayerPrefs.SetInt("levelReached", levelToUnlock);
            
            // Safely save the progress to disk
            PlayerPrefs.Save(); 
        }

        // Proceed to the next level
        SceneManager.LoadScene(nextLevel);
    }

    // Public reference to the GameManager component.
    public void Restart()
    {
        // Call the restart function from GameManager.
        GameManager.Instance.Restart();
    }

    // This is a public reference to the GameManager component called.
    public void LoadMenu()
    {
        // Call the LoadMenu function from GameManager.
        GameManager.Instance.LoadScene("Menu");
    }
}