using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float speed = 2f;

    [Header("Damage Settings")]
    [SerializeField] private float damage = 1f;

    [Header("Win / Kill Settings")]
    [SerializeField] private int hitsToWin = 1;

    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Death Effect")]
    [SerializeField] private float deathDelay = 0.3f;

    private int hitCount = 0;
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    [HideInInspector] public EnemySpawner spawner;
    [HideInInspector] public bool moveLeft = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                target = playerObj.transform;
        }
    }

    private void OnEnable()
    {
        hitCount = 0;
        
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void Update()
    {
        MoveTowardPlayer();
    }

    private void MoveTowardPlayer()
    {
        Vector3 pos = transform.position;


        float dirX = moveLeft ? -1f : 1f;

        pos.x += dirX * speed * Time.deltaTime;
        transform.position = pos;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<Health>()?.TakeDamage(damage);
            return;
        }


        if (collision.CompareTag("Projectile"))
        {
            hitCount++;
            Debug.Log($"{name}: hit {hitCount}/{hitsToWin}");

            if (hitCount >= hitsToWin)
            {

                if (spawner != null)
                    spawner.OnEnemyKilled();

                if (GameManager.Instance != null)
                    GameManager.Instance.ChocolateDefeated(this);

                if (audioSource != null && audioSource.clip != null)
                {
                    AudioSource tempSource = new GameObject("TempAudio").AddComponent<AudioSource>();
                    tempSource.clip = audioSource.clip;
                    tempSource.volume = audioSource.volume;
                    tempSource.Play();
                    Destroy(tempSource.gameObject, tempSource.clip.length);
                }


                if (spriteRenderer != null)
                {
                    spriteRenderer.color = Color.red;
                }

                Invoke(nameof(DisableEnemy), deathDelay);
            }
        }
    }

    private void DisableEnemy()
    {
        gameObject.SetActive(false);
    }
}