using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class ScoreUIController : MonoBehaviour
{
    [Header("Positioning")]
    public Vector2 topRightOffset = new Vector2(-10f, -10f); // pixels from top-right corner

    private RectTransform rt;

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        if (rt == null)
        {
            Debug.LogWarning("ScoreUIController: RectTransform no encontrado.");
            return;
        }

        // Anchor to top-right
        rt.anchorMin = new Vector2(1f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(1f, 1f);

        // Set final position immediately (no animation)
        rt.anchoredPosition = topRightOffset;
    }

    void Start()
    {
        // Ensure position is correct after layout
        if (rt != null) rt.anchoredPosition = topRightOffset;
    }
}
