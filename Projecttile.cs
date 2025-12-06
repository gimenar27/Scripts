using UnityEngine;

public class Projecttile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 5f;

    private Vector2 directionVector = Vector2.right;
    private bool hit;
    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private float timer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void OnEnable()
    {
        hit = false;
        timer = 0f;
        boxCollider.enabled = true;
        rb.linearVelocity = directionVector * speed;
    }

    private void Update()
    {
        if (hit) return;

        rb.linearVelocity = directionVector * speed;

        timer += Time.deltaTime;
        if (timer >= lifetime)
            gameObject.SetActive(false);
    }

    public void SetDirection(float _direction)
    {
        directionVector = new Vector2(_direction, 0f).normalized;
        gameObject.SetActive(true);

        Vector3 scale = transform.localScale;
        if (Mathf.Sign(scale.x) != _direction)
            scale.x *= -1f;
        transform.localScale = scale;

        rb.linearVelocity = directionVector * speed;
    }

    public void SetAimDirection(Vector2 dir)
    {
        if (dir.sqrMagnitude < 0.0001f)
            dir = Vector2.right;

        directionVector = dir.normalized;
        gameObject.SetActive(true);

        float angle = Mathf.Atan2(directionVector.y, directionVector.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        rb.linearVelocity = directionVector * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Projectile") || collision.CompareTag("Player"))
            return;

        Debug.Log("Projectile hit: " + collision.name);

        Chaser bee = collision.GetComponent<Chaser>();
        if (bee != null)
        {
            bee.Die();
            HitProjectile();
            return;
        }

        Debug.Log("Ignored collision with: " + collision.name);
    }

    private void HitProjectile()
    {
        hit = true;
        rb.linearVelocity = Vector2.zero;
        boxCollider.enabled = false;
        gameObject.SetActive(false);
    }
}
