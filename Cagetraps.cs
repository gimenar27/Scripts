using UnityEngine;

public class CageTrap : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveDistance = 3f;  // how far it moves up/down
    [SerializeField] private float speed = 2f;         // movement speed

    [Header("Damage Settings")]
    [SerializeField] private float damage = 1f;        // same as enemy damage

    private Vector3 startPosition;
    private bool movingDown = true;

    private void Start()
    {
        startPosition = transform.position;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 0;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    private void Update()
    {
        MoveUpDown();
    }

    private void MoveUpDown()
    {
        if (movingDown)
        {
            transform.position = Vector3.MoveTowards(transform.position,
                startPosition - new Vector3(0, moveDistance, 0),
                speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, startPosition - new Vector3(0, moveDistance, 0)) < 0.05f)
                movingDown = false;
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position,
                startPosition,
                speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, startPosition) < 0.05f)
                movingDown = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<Health>()?.TakeDamage(damage);
            Debug.Log("Player hit by cage!");
        }
    }
}
