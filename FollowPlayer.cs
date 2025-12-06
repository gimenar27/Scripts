using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 2f;
    [SerializeField] private Transform player;
    [SerializeField] private float followYOffset = 0f;

    private void Update()
    {
        // camera constantly moves to the right
        transform.position += Vector3.right * scrollSpeed * Time.deltaTime;

        // follow player vertically (optional)
        if (player != null)
        {
            transform.position = new Vector3(
                transform.position.x,
                player.position.y + followYOffset,
                transform.position.z
            );
        }
    }
}
