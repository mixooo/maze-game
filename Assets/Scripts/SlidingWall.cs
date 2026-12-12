using UnityEngine;

// Put this on a wall. It slides back and forth (Translation).
[RequireComponent(typeof(Rigidbody))]
public class SlidingWall : MonoBehaviour
{
    public Vector3 moveOffset = new Vector3(3f, 0f, 0f);  // how far it slides
    public float speed = 1f;

    Rigidbody body;
    Vector3 start;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;      // moved by code, not by gravity or hits
        start = transform.position;
    }

    void FixedUpdate()                // physics step
    {
        float t = Mathf.PingPong(Time.time * speed, 1f);  // goes 0 -> 1 -> 0
        body.MovePosition(start + moveOffset * t);
    }
}
