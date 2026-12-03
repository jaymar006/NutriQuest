using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class CreativeButtons : MonoBehaviour
{
    [Range(0f, 1f)]
    [SerializeField] private float alphaThreshold = 0.5f;

    // left, bottom, right, top (in pixels). Positive values shrink the hit area
    [SerializeField] private Vector4 hitPadding = new Vector4(20, 10, 20, 10);

    void Start()
    {
        Image img = GetComponent<Image>();
        img.alphaHitTestMinimumThreshold = alphaThreshold;
        img.raycastPadding = hitPadding;

        foreach (Graphic g in GetComponentsInChildren<Graphic>(true))
        {
            if (g != img)
                g.raycastTarget = false;
        }
    }
}