using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public class BurgerBrickVisual : MonoBehaviour
{
    [Header("Textures: top row to bottom row")]
    [SerializeField] private Sprite meatTexture;
    [SerializeField] private Sprite breadTexture;
    [SerializeField] private Sprite cheeseTexture;
    [SerializeField] private Sprite lettuceTexture;

    public int Row { get; private set; }
    public int Column { get; private set; }
    public Sprite IngredientSprite { get; private set; }

    private SpriteRenderer originalRenderer;
    private SpriteRenderer visualRenderer;
    private bool originalRenderingOff;
    private bool initialized;

    private void Start()
    {
        // Example name from LevelBuilder: Brick_r0_c3
        string[] parts = gameObject.name.Split('_');

        if (parts.Length != 3 ||
            !parts[1].StartsWith("r") ||
            !parts[2].StartsWith("c") ||
            !int.TryParse(parts[1].Substring(1), out int row) ||
            !int.TryParse(parts[2].Substring(1), out int column))
        {
            Debug.LogWarning(
                "BurgerBrickVisual: unexpected brick name.", this);
            return;
        }

        Row = row;
        Column = column;

        switch (Row)
        {
            case 0: IngredientSprite = meatTexture; break;
            case 1: IngredientSprite = breadTexture; break;
            case 2: IngredientSprite = cheeseTexture; break;
            case 3: IngredientSprite = lettuceTexture; break;
            default: return;
        }

        if (IngredientSprite == null)
        {
            Debug.LogWarning(
                $"Missing ingredient texture for row {Row}.", this);
            return;
        }

        originalRenderer = GetComponent<SpriteRenderer>();

        if (originalRenderer.sprite == null)
            return;

        // Preserve the original brick's visual dimensions.
        Vector2 targetSize =
            originalRenderer.drawMode == SpriteDrawMode.Simple
            ? (Vector2)originalRenderer.sprite.bounds.size
            : originalRenderer.size;

        Vector2 imageSize = IngredientSprite.bounds.size;

        if (imageSize.x <= 0f || imageSize.y <= 0f)
            return;

        GameObject visual = new GameObject("IngredientVisual");
        visual.layer = gameObject.layer;
        visual.transform.SetParent(transform, false);

        visualRenderer = visual.AddComponent<SpriteRenderer>();
        visualRenderer.sprite = IngredientSprite;
        visualRenderer.color = Color.white;
        visualRenderer.sharedMaterial = originalRenderer.sharedMaterial;
        visualRenderer.sortingLayerID = originalRenderer.sortingLayerID;
        visualRenderer.sortingOrder = originalRenderer.sortingOrder;
        visualRenderer.flipX = originalRenderer.flipX;
        visualRenderer.flipY = originalRenderer.flipY;

        visual.transform.localScale = new Vector3(
            targetSize.x / imageSize.x,
            targetSize.y / imageSize.y,
            1f);

        originalRenderingOff = originalRenderer.forceRenderingOff;
        initialized = true;

        originalRenderer.forceRenderingOff = true;
    }

    private void OnDisable()
    {
        if (!initialized) return;

        if (originalRenderer != null)
            originalRenderer.forceRenderingOff = originalRenderingOff;

        if (visualRenderer != null)
            visualRenderer.enabled = false;
    }

    private void OnEnable()
    {
        if (!initialized) return;

        originalRenderer.forceRenderingOff = true;
        visualRenderer.enabled = true;
    }
}