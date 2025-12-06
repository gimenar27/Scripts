using UnityEngine;

public class WinScreen : MonoBehaviour
{
    public static WinScreen Instance;

    [Header("UI")]
    public GameObject winCanvas;

    private void Awake()
    {
        Instance = this;

        if (winCanvas != null)
            winCanvas.SetActive(false);
    }

    public void Show()
    {
        if (winCanvas != null)
            winCanvas.SetActive(true);
        else
            Debug.LogError("Win Canvas not assigned!");
    }
}