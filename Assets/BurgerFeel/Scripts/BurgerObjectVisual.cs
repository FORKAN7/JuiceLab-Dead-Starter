using UnityEngine;

[DisallowMultipleComponent]
public class BurgerObjectVisual : MonoBehaviour
{
    [SerializeField] private Sprite appearance;
    [SerializeField] private bool preserveAspect = true;

    private SpriteRenderer originalRenderer;
    private SpriteRenderer visualRenderer;
    private bool previousRenderingOff;

    private void Start()
    {
        if (appearance == null)
        {
            Debug.LogWarning(
                "BurgerObjectVisual: assign Appearance.", this);
            return;
        }

        // Find the actual original visual, including child objects.
        SpriteRenderer[] renderers =
            GetComponentsInChildren<SpriteRenderer>(true);

        foreach (SpriteRenderer candidate in renderers)
        {
            if (candidate.sprite != null)
            {
                originalRenderer = candidate;
                break;
            }
        }

        if (originalRenderer == null)
        {
            Debug.LogWarning(
                "BurgerObjectVisual: no original sprite found.", this);
            return;
        }

        Vector2 targetSize =
            originalRenderer.drawMode == SpriteDrawMode.Simple
            ? (Vector2)originalRenderer.sprite.bounds.size
            : originalRenderer.size;

        Vector2 imageSize = appearance.bounds.size;

        if (imageSize.x <= 0f || imageSize.y <= 0f)
            return;

        GameObject visual = new GameObject("AppearanceVisual");
        visual.layer = originalRenderer.gameObject.layer;

        // Inherit the original visual's position, rotation and scale.
        visual.transform.SetParent(originalRenderer.transform, false);

        visualRenderer = visual.AddComponent<SpriteRenderer>();
        visualRenderer.sprite = appearance;
        visualRenderer.color = Color.white;
        visualRenderer.sharedMaterial = originalRenderer.sharedMaterial;
        visualRenderer.sortingLayerID = originalRenderer.sortingLayerID;
        visualRenderer.sortingOrder = originalRenderer.sortingOrder;
        visualRenderer.flipX = originalRenderer.flipX;
        visualRenderer.flipY = originalRenderer.flipY;

        float scaleX = targetSize.x / imageSize.x;
        float scaleY = targetSize.y / imageSize.y;

        if (preserveAspect)
        {
            float scale = Mathf.Min(scaleX, scaleY);
            scaleX = scale;
            scaleY = scale;
        }

        Vector3 visualScale = new Vector3(scaleX, scaleY, 1f);
        visual.transform.localScale = visualScale;

        Vector3 targetCenter = originalRenderer.sprite.bounds.center;
        Vector3 imageCenter =
            Vector3.Scale(appearance.bounds.center, visualScale);

        visual.transform.localPosition = targetCenter - imageCenter;

        previousRenderingOff = originalRenderer.forceRenderingOff;
        originalRenderer.forceRenderingOff = true;
    }

    private void OnDisable()
    {
        if (visualRenderer == null) return;

        if (originalRenderer != null)
            originalRenderer.forceRenderingOff = previousRenderingOff;

        visualRenderer.enabled = false;
    }

    private void OnEnable()
    {
        if (visualRenderer == null) return;

        if (originalRenderer != null)
            originalRenderer.forceRenderingOff = true;

        visualRenderer.enabled = true;
    }
}