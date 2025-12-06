using UnityEngine;

public class CameraFollowHelper : MonoBehaviour
{
    [SerializeField] private CameraController cameraController;
    [SerializeField] private Transform player;

    private void Update()
    {
        if (cameraController != null && player != null)
        {
            cameraController.MoveToNewRoom(player);
        }
    }
}
