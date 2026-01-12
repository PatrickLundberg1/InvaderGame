using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class GameStateScript : MonoBehaviour
{
    private int enemiesRemaining;
    private int playerLives;
    public static GameStateScript instance;

    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        enemiesRemaining = 0;
        playerLives = 1; // Default to 1 life for testing
        instance = this;

        // Ensure the game runs at normal speed when this object is created
        Time.timeScale = 1f;
    }

    public static void EnemySpawned()
    {
        instance.enemiesRemaining++;
        Debug.Log("Enemy spawned! Total enemies: " + instance.enemiesRemaining);
    }

    public static void EnemyDefeated()
    {
        instance.enemiesRemaining--;
        Debug.Log("Enemy defeated! Remaining enemies: " + instance.enemiesRemaining);
    }

    public static void PlayerHit()
    {
        instance.playerLives--;
        Debug.Log("Player hit! Remaining lives: " + instance.playerLives);
    }

    // To be used as a coroutine, after an event that might end the game
    public static void IsGameOver()
    {
        if (instance.enemiesRemaining <= 0)
        {
            Debug.Log("Game Over! All enemies defeated.");
            // Implement additional game over logic here (e.g., load next stage, show game over screen, etc.)'

            // Display victory UI
            StageUIscript.ShowStageCompleteUI(StageUIscript.StageResult.Victory);
        }
        else if (instance.playerLives <= 0)
        {
            Debug.Log("Game Over! Player has no remaining lives.");
            // Implement additional game over logic here (e.g., reload level, show game over screen, etc.)'

            // Display defeat UI
            StageUIscript.ShowStageCompleteUI(StageUIscript.StageResult.Defeat);
        }

    }
}
