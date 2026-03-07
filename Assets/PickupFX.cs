using System.Collections;
using UnityEngine;

public class PickupFX : MonoBehaviour
{
    public float duration = 0.15f;
    public float popScale = 1.4f;
    public AudioClip sfx;

    public void PlayAndDestroy()
    {
        StartCoroutine(Co());
    }

    IEnumerator Co()
    {
        var sr = GetComponent<SpriteRenderer>();
        Vector3 startScale = transform.localScale;
        Vector3 endScale = startScale * popScale;

        if (sfx != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(sfx, Camera.main.transform.position, 0.7f);

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Clamp01(t / duration);

            transform.localScale = Vector3.Lerp(startScale, endScale, a);

            if (sr != null)
            {
                Color c = sr.color;
                c.a = 1f - a;
                sr.color = c;
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}