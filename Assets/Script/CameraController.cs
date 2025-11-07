using UnityEngine;

public class CameraController : MonoBehaviour
{
    private Transform playerTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(playerTransform == null)
        {
            var player = FindFirstObjectByType<PlayerController>();
            if (player != null) playerTransform = player.transform;
            else return;
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = new Vector3(playerTransform.position.x, playerTransform.position.y, transform.position.z);
    }
}
