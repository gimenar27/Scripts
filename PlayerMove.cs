using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float jumpPower;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask wallLayer;
    
    [Header("Mouse Movement")]
    [SerializeField] private float mouseMovementThreshold = 0.5f;
    
    private Rigidbody2D body;
    private Vector3 originalScale;
    private BoxCollider2D boxCollider;
    private float wallJumpCooldown;
    private float horizontalInput;
    private AudioSource audioSource;
    
    private Vector3 lastMousePosition;
    
    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        originalScale = transform.localScale;
        boxCollider = GetComponent<BoxCollider2D>();
        lastMousePosition = Input.mousePosition;
    }
    
    private void Update()
    {

        float keyboardInput = Input.GetAxis("Horizontal");
        

        Vector3 currentMousePosition = Input.mousePosition;
        float mouseDelta = currentMousePosition.x - lastMousePosition.x;
        float mouseInput = 0;
        
        if (Mathf.Abs(mouseDelta) > mouseMovementThreshold)
        {
            mouseInput = Mathf.Clamp(mouseDelta / 10f, -1f, 1f);
        }
        
        lastMousePosition = currentMousePosition;
        
        horizontalInput = Mathf.Clamp(keyboardInput + mouseInput, -1f, 1f);
        
        if (horizontalInput > 0.01f)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        
        if (wallJumpCooldown > 0.2f)
        {
            body.linearVelocity = new Vector2(horizontalInput * speed, body.linearVelocity.y);
            
            if (onWall() && !isGrounded())
            {
                body.gravityScale = 1;
                body.linearVelocity = new Vector2(0, Mathf.Max(body.linearVelocity.y, -2f));
            }
            else
                body.gravityScale = 7;
            
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space))
                Jump();
        }
        else
            wallJumpCooldown += Time.deltaTime;
    }
    
    private void Jump()
    {
        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpPower);
        if (audioSource != null) audioSource.Play();
    }
    
    private bool isGrounded()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0f, Vector2.down, 0.1f, groundLayer);
        return raycastHit.collider != null;
    }
    
    private bool onWall()
    {
        RaycastHit2D raycastHit = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size, 0f, new Vector2(transform.localScale.x, 0), 0.1f, wallLayer);
        return raycastHit.collider != null;
    }
    
    public bool canAttack()
    {
        return horizontalInput == 0 && isGrounded() && !onWall();
    }
}