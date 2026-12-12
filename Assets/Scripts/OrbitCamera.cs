using UnityEngine;
using UnityEngine.InputSystem;

// Third-person camera: follows the player, drag to orbit, scroll to zoom,
// and a SphereCast keeps it out of walls.
public class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 8f, minDistance = 3f, maxDistance = 12f;
    public float rotateSpeed = 0.2f, zoomStep = 1f, radius = 0.25f;

    float yaw = 0f, pitch = 55f;

    void LateUpdate()
    {
        if (target == null) return;
        bool playing = GameManager.Instance == null || GameManager.Instance.IsPlaying;
        Mouse mouse = Mouse.current;

        if (playing && mouse != null)
        {
            if (mouse.leftButton.isPressed)
            {
                Vector2 drag = mouse.delta.ReadValue();
                yaw += drag.x * rotateSpeed;
                pitch = Mathf.Clamp(pitch - drag.y * rotateSpeed, 25f, 80f);
            }
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0f)
                distance = Mathf.Clamp(distance - Mathf.Sign(scroll) * zoomStep, minDistance, maxDistance);
        }

        Vector3 pivot = target.position + Vector3.up * 1.5f;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 direction = rotation * Vector3.back;

        // Find the closest thing between the player and the camera (ignoring the player)
        float finalDistance = distance;
        foreach (RaycastHit hit in Physics.SphereCastAll(pivot, radius, direction, distance,
                     Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform.IsChildOf(target) || hit.distance <= 0f) continue;
            finalDistance = Mathf.Min(finalDistance, hit.distance);
        }

        transform.position = pivot + direction * finalDistance;
        transform.rotation = rotation;
    }
}
