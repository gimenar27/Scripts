using System.Collections;
using UnityEngine;

public class Chaser : MonoBehaviour
{
    [Header("Chase Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float chaseRange = 15f;

    [Header("Damage Settings")]
    [SerializeField] private float damage = 1f;
    [SerializeField] private float hitCooldown = 0.5f;

    [Header("Respawn Settings")]
    [SerializeField] private float respawnDelay = 3f;

    [Header("Effects")]
    [SerializeField] private float deathFlashTime = 0.2f;   // how long it stays red

    private Vector3 originalScale;
    private Vector3 spawnPosition;
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;
    private Collider2D myCollider;

    private float lastHitTime;
    private bool isAlive = true;
    private Color originalColor;

    private void Start()
    {
        originalScale = transform.localScale;
        spawnPosition = transform.position;

        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        myCollider = GetComponent<Collider2D>();

        originalColor = spriteRenderer.color;  // store the bee’s normal color
    }

    private void Update()
    {
        if (!isAlive || player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < chaseRange)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;

            if (direction.x > 0)
                transform.localScale = originalScale;
            else if (direction.x < 0)
                transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && Time.time - lastHitTime >= hitCooldown && isAlive)
        {
            collision.GetComponent<Health>()?.TakeDamage(damage);

            if (audioSource != null && audioSource.clip != null)
            {
                audioSource.pitch = Random.Range(0.9f, 1.2f);
                audioSource.Play();
            }

            lastHitTime = Time.time;
        }
    }

    // Called by projectile to kill the bee
    public void Die()
    {
        if (!isAlive) return;
        StartCoroutine(DieAndRespawn());
    }

    private IEnumerator DieAndRespawn()
    {
        isAlive = false;


        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(deathFlashTime);


        spriteRenderer.enabled = false;
        myCollider.enabled = false;


        if (audioSource != null)
            audioSource.Stop();


        yield return new WaitForSeconds(respawnDelay);


        transform.position = spawnPosition;

        spriteRenderer.color = originalColor;
        spriteRenderer.enabled = true;
        myCollider.enabled = true;

        isAlive = true;
        Debug.Log("Bee respawned!");
    }
}
