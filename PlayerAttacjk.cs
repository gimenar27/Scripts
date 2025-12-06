using UnityEngine;

public class PlayerAttacjk : MonoBehaviour
{
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private Projecttile bonePrefab;

    private PlayerMove playerMovement;
    private float cooldownTimer = Mathf.Infinity;
    private AudioSource audioSource;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMove>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        cooldownTimer += Time.deltaTime;


        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.E)) &&
            cooldownTimer > attackCooldown)
        {
            Attack();
        }
    }

    private void Attack()
    {
        cooldownTimer = 0f;


        Projecttile newBone = Instantiate(bonePrefab, throwPoint.position, Quaternion.identity);

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        Vector2 aimDirection = (mouseWorldPos - throwPoint.position).normalized;

        if (aimDirection.sqrMagnitude < 0.0001f)
        {
            float facingDirX = Mathf.Sign(transform.localScale.x);
            aimDirection = new Vector2(facingDirX, 0f);
        }

        newBone.SetAimDirection(aimDirection);

        if (audioSource != null)
            audioSource.Play();

        Debug.Log("Player aimed and threw a bone!");
    }
}
