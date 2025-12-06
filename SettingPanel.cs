using UnityEngine;

public class SettingPanel : MonoBehaviour
{
    [Header("Main pause menu (Resume / Setting / Main Menu / Quit)")]
    [SerializeField] private GameObject pauseOptions;

    [Header("Settings panel with slider + Back button")]
    [SerializeField] private GameObject settingsPanel;

    private void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }


    public void OpenSettings()
    {
        if (pauseOptions != null)
            pauseOptions.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pauseOptions != null)
            pauseOptions.SetActive(true);
    }
}
