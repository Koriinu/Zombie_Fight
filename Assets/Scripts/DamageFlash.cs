using UnityEngine;
using UnityEngine.UI;

// Put this on a full-screen red Image. Call Flash() when the player takes damage.
[RequireComponent(typeof(Image))]
public class DamageFlash : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] float flashAlpha = 0.4f;
    [SerializeField] float fadeSpeed = 1.5f;

    Image image;
    float alpha;

    void Awake()
    {
        image = GetComponent<Image>();
        image.raycastTarget = false; // never block clicks on buttons
        SetAlpha(0f);
    }

    public void Flash()
    {
        alpha = flashAlpha;
        SetAlpha(alpha);
    }

    void Update()
    {
        if (alpha <= 0f) return;

        alpha = Mathf.Max(0f, alpha - fadeSpeed * Time.unscaledDeltaTime);
        SetAlpha(alpha);
    }

    void SetAlpha(float a)
    {
        Color c = image.color;
        c.a = a;
        image.color = c;
    }
}
