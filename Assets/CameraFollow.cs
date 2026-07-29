using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    public float distance = 8f;
    public float hight = 4f;
    public float followSpeed = 10f;
    public float rotationSpeed = 90f;
    public float screenEdge = 0.2f;
    public float yaw;
    public float pitch;

    void LateUpdate()
    {
        if (!target) return;

        float mouseSensitivity = 0.15f;

        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            yaw += mouseDelta.x * mouseSensitivity;
            pitch -= mouseDelta.y * mouseSensitivity;
        }
        Quaternion rot = Quaternion.Euler(0f, yaw, 0f);

        Vector3 offset = new Vector3(0f, hight, -distance);

        Vector3 desiredPos = target.position + rot * offset;

        transform.position = Vector3.Lerp(
                transform.position,
                desiredPos,
                followSpeed * Time.deltaTime
            );

        transform.LookAt(target.position + Vector3.up);
    }
}
