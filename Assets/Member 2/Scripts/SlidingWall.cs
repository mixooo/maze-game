using UnityEngine;

public class SlidingWall : MonoBehaviour
{
    public Vector3 direction = Vector3.right;
    public float distance = 2f;
    public float speed = 1.5f;
    Vector3 startPos;

    void Start() { startPos = transform.position; }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;
        float t = Mathf.PingPong(Time.time * speed, distance);
        transform.position = startPos + direction.normalized * t;
    }
}