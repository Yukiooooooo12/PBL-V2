using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(4f, 1.5f, -10f);

    private void Start()
    {
        if (target == null)
        {
            var player = FindFirstObjectByType<PlayerController2D>();
            if (player != null) target = player.transform;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        transform.position = new Vector3(
            target.position.x + offset.x,
            offset.y,
            offset.z
        );
    }
}