using UnityEngine;

public class InstructionsScreen : MonoBehaviour
{
    [SerializeField] private GameObject instructionsPanel;

    void Start()
    {
        instructionsPanel.SetActive(true);
        Time.timeScale = 0f; // pause game until player closes instructions
    }

    public void CloseInstructions()
    {
        instructionsPanel.SetActive(false);
        Time.timeScale = 1f; // resume game
    }
}

