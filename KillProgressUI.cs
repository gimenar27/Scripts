using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KillProgressUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private TMP_Text progressText;  // "x / y"
    [SerializeField] private TMP_Text levelText;     // "Level X / 10"

    private void Start()
    {
        if (spawner == null)
        {
            spawner = FindFirstObjectByType<EnemySpawner>();
        }

        if (progressSlider != null && spawner != null)
        {
            progressSlider.minValue = 0;
            progressSlider.maxValue = spawner.RequiredKillsThisLevel;
        }

        UpdateUI();
    }

    private void Update()
    {
        if (spawner == null || progressSlider == null)
            return;

        UpdateUI();
    }

    private void UpdateUI()
    {
        int current = spawner.KillsThisLevel;
        int required = spawner.RequiredKillsThisLevel;


        progressSlider.maxValue = required;
        progressSlider.value = current;


        if (progressText != null)
        {
            progressText.text = $"{current} / {required}";
        }

        if (levelText != null)
        {
            levelText.text = $"Level {spawner.Level}";
        }
    }
}
