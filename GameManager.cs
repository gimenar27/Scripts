using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Enemies")]
    public Enemy[] chocolates;

    private int currentChocolate = 0;

    private void Awake()
    {
        Instance = this;


        for (int i = 0; i < chocolates.Length; i++)
        {
            if (chocolates[i] != null)
                chocolates[i].gameObject.SetActive(i == 0);
        }

        if (chocolates.Length > 0 && chocolates[0] != null)
            Debug.Log($"GM: Registered chocolates = {chocolates.Length}. Active = {chocolates[currentChocolate].name}");
        else
            Debug.Log("GM: No chocolates assigned in inspector.");
    }

    public void ChocolateDefeated(Enemy chocolate)
    {
        int index = System.Array.IndexOf(chocolates, chocolate);
        Debug.Log($"GM: {chocolate.name} defeated at index {index}");


        if (index == -1)
        {
            return;
        }


        chocolate.gameObject.SetActive(false);

        if (index + 1 < chocolates.Length && chocolates[index + 1] != null)
        {
            chocolates[index + 1].gameObject.SetActive(true);
            Debug.Log($"GM: Next active = {chocolates[index + 1].name} (index {index + 1})");
        }
        else
        {
            Debug.Log("YOU WIN!");
        }
    }

    private void LoadNextLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == "Level1")
            SceneManager.LoadScene("Level2");
        else if (currentScene == "Level2")
            SceneManager.LoadScene("Level3");
        else
            Debug.Log(" No more levels. Game complete!");
    }
}
