using UnityEngine;

/// <summary>
/// Simple pixel-perfect camera follow. Attach to Main Camera.
/// Works correctly with Pixel Perfect Camera  no Cinemachine needed.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3   offset = new Vector3(0f, 0f, -10f);

    void LateUpdate()
    {
        if (target == null) return;

        // Follow in LateUpdate so we read the Rigidbody interpolated position.
        transform.position = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            offset.z   // keep camera Z fixed
        );
    }
}
