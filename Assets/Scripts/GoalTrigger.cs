using UnityEngine;

/// <summary>
/// Put this on the target object (the thing the player must reach).
/// When the Player touches it, the game is won.
/// Works with a trigger collider (Is Trigger ticked) or a normal collider.
/// </summary>
[RequireComponent(typeof(Collider))]
public class GoalTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other) => TryWin(other);

    void OnCollisionEnter(Collision collision) => TryWin(collision.collider);

    void TryWin(Collider other)
    {
        // The collider may be on a child part of the character, so check its Rigidbody's object too.
        bool isPlayer = other.CompareTag("Player")
                     || (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player"));
        if (!isPlayer) return;

        if (GameManager.Instance != null) GameManager.Instance.Win();
    }
}
