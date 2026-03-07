using UnityEngine;

public class LegendaryPulse : MonoBehaviour
{
    public float speed = 2f;
    public float amount = 0.12f;

    Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;
    }

    void Update()
    {
        float scale = 1f + Mathf.Sin(Time.time * speed) * amount;
        transform.localScale = startScale * scale;
    }
}