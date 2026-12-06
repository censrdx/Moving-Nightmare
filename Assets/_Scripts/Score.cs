using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    // Reference to the player's transform component.
    [SerializeField] private Transform player;
    
    // Reference to the TextMeshPro UI component.
    [SerializeField] private TextMeshProUGUI scoreText;

    // Store player's current score.
    public int CurrentScore {get; private set;}
    
    // Update is called once per frame
    private void Update()
    {
        // Get player's z position and round the value to an integer.
        CurrentScore = Mathf.FloorToInt(player.position.z);
        
        // Convert the integer to string.
        scoreText.text = player.position.z.ToString("0");
    }
}
