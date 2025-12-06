using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerRespawn : MonoBehaviour
{
    private Health playerHealth;
    private UIManager uiManager;

    private void Awake()
    {
        playerHealth = GetComponent<Health>();
        uiManager = FindFirstObjectByType<UIManager>();
    }

    private void Update()
    {
        // Check if the player's health is 0 (dead)
        if (playerHealth.currentHealth <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        // Call Game Over logic (UI, menu, etc.)
        if (uiManager != null)
            uiManager.GameOver();
        else
            SceneManager.LoadScene("GameOver"); // Fallback in case UIManager isn't found
    }
}
