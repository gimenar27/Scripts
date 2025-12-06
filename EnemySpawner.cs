using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Setup")]
    public GameObject enemyPrefab;
    public Transform leftSpawnPoint;
    public Transform rightSpawnPoint;
    
    [Header("Spawning")]
    public float initialSpawnInterval = 3f;
    public float minSpawnInterval = 0.5f;
    
    [Tooltip("Base kills per level step. Actual required = baseKillsPerLevel * Level")]
    public int baseKillsPerLevel = 3;
    
    [SerializeField] private int maxLevels = 10;
    
    private float currentSpawnInterval;
    private float spawnTimer;
    private int totalKills = 0;
    private int level = 1;
    private int killsThisLevel = 0;
    private bool finishedAllLevels = false;
    

    public int TotalKills => totalKills;
    public int Level => level;
    public int KillsThisLevel => killsThisLevel;
    public int RequiredKillsThisLevel => level * baseKillsPerLevel;
    public int MaxLevels => maxLevels;
    
    private void Start()
    {
        currentSpawnInterval = initialSpawnInterval;
        SpawnEnemy();
    }
    
    private void Update()
    {
        if (finishedAllLevels)
            return;
        
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= currentSpawnInterval)
        {
            SpawnEnemy();
            spawnTimer = 0f;
        }
    }
    
    private void SpawnEnemy()
    {
        bool fromLeft = Random.value < 0.5f;
        Transform spawnPoint = fromLeft ? leftSpawnPoint : rightSpawnPoint;
        GameObject enemyObj = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        
        if (fromLeft)
        {
            Vector3 scale = enemyObj.transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            enemyObj.transform.localScale = scale;
        }
        
        Enemy enemy = enemyObj.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.spawner = this;
            enemy.moveLeft = !fromLeft;
        }
    }
    
    public void OnEnemyKilled()
    {
        if (finishedAllLevels)
            return;
        
        totalKills++;
        killsThisLevel++;
        
        Debug.Log($"Kill! Total: {totalKills} | Level: {level}/{maxLevels} | This Level: {killsThisLevel}/{RequiredKillsThisLevel}");
        

        if (killsThisLevel >= RequiredKillsThisLevel)
        {
            if (level < maxLevels)
            {
                level++;
                killsThisLevel = 0;
                currentSpawnInterval = Mathf.Max(minSpawnInterval, currentSpawnInterval * 0.8f);
                Debug.Log($"✅ Level {level-1} Complete! Now Level {level}/{maxLevels}");
            }
            else
            {

                finishedAllLevels = true;
                Debug.Log("🎉 LEVEL 10 COMPLETE WITH 30 KILLS - YOU WIN!");
                
                UIManager uiManager = FindFirstObjectByType<UIManager>();
                if (uiManager != null)
                    uiManager.Win();
                else
                    Debug.LogError("UIManager not found! Cannot show win screen.");
            }
        }
    }
}