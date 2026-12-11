using UnityEngine;

public class TargetPulse : MonoBehaviour
{
    public float speed = 3f;
    public float amount = 0.2f;
    Vector3 baseScale;

    void Start() { baseScale = transform.localScale; }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;
        float s = 1f + Mathf.Sin(Time.time * speed) * amount;
        transform.localScale = baseScale * s;
    }
}