using UnityEngine;

// Put this on the target. Spins and bobs (Animation) and pulses (Scaling).
public class TargetAnimation : MonoBehaviour
{
    public float spinSpeed = 90f;     // degrees per second
    public float bobHeight = 0.25f;
    public float pulseAmount = 0.2f;  // 0.2 = 20% bigger and smaller
    public float speed = 3f;

    Vector3 startPosition, startScale;

    void Start()
    {
        startPosition = transform.position;
        startScale = transform.localScale;
    }

    void Update()
    {
        float wave = Mathf.Sin(Time.time * speed);        // smooth -1 -> 1
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        transform.position = startPosition + Vector3.up * wave * bobHeight;
        transform.localScale = startScale * (1f + wave * pulseAmount);
    }
}
