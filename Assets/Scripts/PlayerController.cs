using UnityEngine;

/// <summary>
/// Moves the character across the maze floor with the arrow keys and turns it
/// to face the direction it is moving. Uses a Rigidbody so wall colliders block it.
///
/// Put this on the ROOT object of the character (the parent of all the primitive
/// parts), together with a Rigidbody and one collider (a CapsuleCollider works best).
/// Tag the root "Player".
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [Tooltip("Degrees per second the character turns toward its movement direction.")]
    [SerializeField] float turnSpeed = 720f;
    [Tooltip("On: Up moves away from the camera (best with an orbiting camera). " +
             "Off: Up always moves along world +Z.")]
    [SerializeField] bool cameraRelative = true;
    [Tooltip("Camera used for camera-relative movement. Empty = Camera.main.")]
    [SerializeField] Transform cameraTransform;

    Rigidbody rb;
    Vector3 moveDir;

    /// <summary>Current movement direction on the floor (zero when standing still).</summary>
    public Vector3 MoveDirection => moveDir;
    public bool IsMoving => moveDir.sqrMagnitude > 0.0001f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // Stay upright; we steer the Y rotation ourselves.
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        // No friction, so the character slides along walls instead of sticking to them.
        var col = GetComponent<Collider>();
        if (col != null && col.sharedMaterial == null)
        {
#if UNITY_6000_0_OR_NEWER
            col.sharedMaterial = new PhysicsMaterial("PlayerNoFriction")
            {
                dynamicFriction = 0f,
                staticFriction = 0f,
                frictionCombine = PhysicsMaterialCombine.Minimum
            };
#else
            col.sharedMaterial = new PhysicMaterial("PlayerNoFriction")
            {
                dynamicFriction = 0f,
                staticFriction = 0f,
                frictionCombine = PhysicMaterialCombine.Minimum
            };
#endif
        }
    }

    void Update()
    {
        bool canMove = GameManager.Instance == null || GameManager.Instance.IsPlaying;
        Vector2 input = canMove ? GameInput.Move() : Vector2.zero;
        moveDir = ToWorldDirection(input);
    }

    void FixedUpdate()
    {
        Vector3 v = GetVelocity();
        Vector3 target = moveDir * moveSpeed;
        SetVelocity(new Vector3(target.x, v.y, target.z)); // keep gravity on Y

        // Stop collisions from spinning the character.
        rb.angularVelocity = Vector3.zero;

        if (IsMoving)
        {
            Quaternion look = Quaternion.LookRotation(moveDir, Vector3.up);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, look, turnSpeed * Time.fixedDeltaTime));
        }
    }

    Vector3 ToWorldDirection(Vector2 input)
    {
        if (input.sqrMagnitude < 0.0001f) return Vector3.zero;

        Vector3 forward = Vector3.forward, right = Vector3.right;
        if (cameraRelative)
        {
            Transform cam = cameraTransform != null ? cameraTransform
                          : (Camera.main != null ? Camera.main.transform : null);
            if (cam != null)
            {
                forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up);
                if (forward.sqrMagnitude < 0.0001f) // camera looking straight down
                    forward = Vector3.ProjectOnPlane(cam.up, Vector3.up);
                forward.Normalize();
                right = Vector3.Cross(Vector3.up, forward);
            }
        }

        Vector3 dir = forward * input.y + right * input.x;
        return dir.sqrMagnitude > 1f ? dir.normalized : dir;
    }

    Vector3 GetVelocity()
    {
#if UNITY_6000_0_OR_NEWER
        return rb.linearVelocity;
#else
        return rb.velocity;
#endif
    }

    void SetVelocity(Vector3 v)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = v;
#else
        rb.velocity = v;
#endif
    }
}
