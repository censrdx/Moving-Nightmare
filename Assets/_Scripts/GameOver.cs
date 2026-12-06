using UnityEngine;

public class GameOver : MonoBehaviour
{
    // Retry the current level.
    public void Retry()
    {
        GameManager.Instance.Restart();
    }
    
    // Load the main menu.
    public void LoadMenu()
    {
        GameManager.Instance.LoadScene("Menu");
    }
}
