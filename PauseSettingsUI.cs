using UnityEngine;

public class PauseSettingsUI : MonoBehaviour
{
    public GameObject settingsOptions;
    public GameObject settingsPanel;

    public void OpenSettings()
    {
        settingsOptions.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        settingsOptions.SetActive(true);
    }
}
