using UnityEngine;

public class FallingCage : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool triggered = false;
    public float dropDelay = 0.5f;
    public float fallSpeed = 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!triggered && collision.CompareTag("Player"))
        {
            triggered = true;
            Invoke(nameof(DropCage), dropDelay);
        }
    }

    private void DropCage()
    {
        rb.bodyType = RigidbodyType2D.Dynamic; // makes gravity act on the cage
        rb.gravityScale = 1.5f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            Debug.Log("Player trapped!");
            collision.collider.GetComponent<Health>()?.TakeDamage(999); // instantly kill or cause game over
        }
    }
}
