using UnityEngine;
using UnityEngine.UI;

public class FlickerArrow : MonoBehaviour
{
    public Image image;
    public float frequency = 10f;
    public float highAlpha = 1f;
    public float lowAlpha = 0.2f;

    void Reset()
    {
        image = GetComponent<Image>();
    }

    void Update()
    {
        if (image == null) return;

        float t = Mathf.Sin(Time.time * frequency * Mathf.PI * 2f);
        float a = t > 0 ? highAlpha : lowAlpha;

        Color c = image.color;
        c.a = a;
        image.color = c;
    }
}