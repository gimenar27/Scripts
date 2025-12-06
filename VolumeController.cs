using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    [Header("Optional UI slider (Settings menu)")]
    [SerializeField] private Slider volumeSlider;

    [Header("Optional music source for this scene")]
    [SerializeField] private AudioSource musicSource;

    private const string VolumeKey = "MasterVolume";

    private void Start()
    {

        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);

        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
            volumeSlider.onValueChanged.AddListener(OnSliderValueChanged);
        }

        ApplyVolume(savedVolume);
    }

    private void OnDestroy()
    {
        // Clean up listener if this object is destroyed
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(OnSliderValueChanged);
    }

    private void OnSliderValueChanged(float value)
    {
        ApplyVolume(value);
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    private void ApplyVolume(float value)
    {

        AudioListener.volume = value;

        if (musicSource != null)
            musicSource.volume = value;
    }
}
