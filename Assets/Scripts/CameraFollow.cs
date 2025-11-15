
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Transform enemy;
    public Vector3 offset = new Vector3(0, 2, -5);
    public float smoothSpeed = 0.125f;

    void LateUpdate()
    {
        Vector3 centerPoint = (player.position + enemy.position) / 2;
        Vector3 desiredPosition = centerPoint + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        transform.LookAt(centerPoint);
    }
}
