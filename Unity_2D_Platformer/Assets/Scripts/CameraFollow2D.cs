using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 2f, -10f);
    public float smoothSpeed = 5f;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 wantedPosition = target.position + offset;
        transform.position = Vector3.Lerp(
            transform.position, wantedPosition, smoothSpeed * Time.deltaTime
        );
    }
}
