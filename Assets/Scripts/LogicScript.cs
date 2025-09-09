using UnityEngine;
using TMPro; // Add this namespace

public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public TextMeshProUGUI scoreText; // Change the type from Text to TextMeshProUGUI

    [ContextMenu("Increase Score")]
    public void addScore()
    {
        playerScore++;
        scoreText.text = "Score: " + playerScore.ToString();
    }
}