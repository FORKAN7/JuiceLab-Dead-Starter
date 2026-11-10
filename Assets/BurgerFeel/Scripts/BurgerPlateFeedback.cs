using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BurgerPlateFeedback : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private Canvas targetCanvas;
    [SerializeField] private Camera gameCamera;
    [SerializeField] private Transform levelBuilder;

    [Header("Sprites")]
    [SerializeField] private Sprite plateSprite;
    [SerializeField] private Sprite completedBurger;

    [Tooltip("Top to bottom: Meat, Bread, Cheese, Lettuce")]
    [SerializeField] private Sprite[] rowSprites = new Sprite[4];

    [Header("Layout")]
    [SerializeField] private float bottomMargin = 35f;
    [SerializeField] private float plateWidth = 100f;

    [Header("Animation")]
    [SerializeField, Min(0.1f)]
    private float travelDuration = 0.55f;

    private const int Columns = 7;
    private const int Rows = 4;

    private class BrickData
    {
        public Vector2 center;
        public int row;
        public int column;
    }

    private readonly List<BrickData> bricks = new List<BrickData>();

    private RectTransform root;
    private readonly RectTransform[] plates =
        new RectTransform[Columns];

    private bool[,] collected = new bool[Columns, Rows];
    private int[] arrived = new int[Columns];

    private bool ready;

    private Camera UICamera =>
        targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay
        ? null
        : targetCanvas.worldCamera;

    private void OnEnable()
    {
        GameEvents.BrickDestroyed += OnBrickDestroyed;
        StartCoroutine(Initialize());
    }

    private IEnumerator Initialize()
    {
        // Wait until LevelBuilder has created the bricks.
        yield return null;
        Setup();
    }

    private bool Setup()
    {
        if (ready) return true;

        if (targetCanvas == null || gameCamera == null ||
            levelBuilder == null || plateSprite == null ||
            completedBurger == null)
        {
            Debug.LogWarning(
                "BurgerPlateFeedback: assign all references.", this);
            return false;
        }

        if (rowSprites == null || rowSprites.Length != Rows)
            return false;

        foreach (Sprite sprite in rowSprites)
        {
            if (sprite == null)
            {
                Debug.LogWarning(
                    "Assign all four ingredient sprites.", this);
                return false;
            }
        }

        bricks.Clear();
        Vector2[] columnCenters = new Vector2[Columns];
        bool[] found = new bool[Columns];

        foreach (Brick brick in
                 levelBuilder.GetComponentsInChildren<Brick>())
        {
            string[] parts = brick.name.Split('_');

            if (parts.Length != 3 ||
                !parts[1].StartsWith("r") ||
                !parts[2].StartsWith("c") ||
                !int.TryParse(parts[1].Substring(1), out int row) ||
                !int.TryParse(parts[2].Substring(1), out int column))
                continue;

            if (row < 0 || row >= Rows ||
                column < 0 || column >= Columns)
                continue;

            Vector2 center = brick.transform.position;

            bricks.Add(new BrickData
            {
                center = center,
                row = row,
                column = column
            });

            columnCenters[column] = center;
            found[column] = true;
        }

        for (int i = 0; i < Columns; i++)
        {
            if (!found[i])
            {
                Debug.LogWarning(
                    "Could not find all seven brick columns.", this);
                return false;
            }
        }

        GameObject container = new GameObject(
            "BurgerPlatesUI", typeof(RectTransform));

        root = container.GetComponent<RectTransform>();
        root.SetParent(targetCanvas.transform, false);
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.offsetMin = Vector2.zero;
        root.offsetMax = Vector2.zero;
        root.pivot = new Vector2(0.5f, 0.5f);

        Canvas.ForceUpdateCanvases();

        float y = -root.rect.height * 0.5f + bottomMargin;

        for (int column = 0; column < Columns; column++)
        {
            Image plate = MakeImage(
                "Plate_" + (column + 1), plateSprite, root);

            plate.preserveAspect = true;

            RectTransform rect = plate.rectTransform;
            rect.sizeDelta =
                new Vector2(plateWidth, plateWidth * 0.4f);

            float x = WorldToUI(columnCenters[column]).x;
            rect.anchoredPosition = new Vector2(x, y);

            plates[column] = rect;
        }

        ready = true;
        return true;
    }

    private Image MakeImage(
        string objectName, Sprite sprite, Transform parent)
    {
        GameObject obj = new GameObject(
            objectName, typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));

        obj.transform.SetParent(parent, false);

        Image image = obj.GetComponent<Image>();
        image.sprite = sprite;
        image.color = Color.white;
        image.raycastTarget = false;

        RectTransform rect = image.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);

        return image;
    }

    private Vector2 WorldToUI(Vector2 worldPoint)
    {
        Vector3 screenPoint = gameCamera.WorldToScreenPoint(
            new Vector3(worldPoint.x, worldPoint.y, 0f));

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            root, screenPoint, UICamera, out Vector2 localPoint);

        return localPoint;
    }

    private void OnBrickDestroyed(ImpactInfo info)
    {
        if (!Setup()) return;

        BrickData match = null;
        float closest = float.PositiveInfinity;

        foreach (BrickData brick in bricks)
        {
            float distance =
                (brick.center - info.Center).sqrMagnitude;

            if (distance < closest)
            {
                closest = distance;
                match = brick;
            }
        }

        if (match == null || closest > 0.01f)
            return;

        if (collected[match.column, match.row])
            return;

        collected[match.column, match.row] = true;
        StartCoroutine(FlyIngredient(info, match.row, match.column));
    }

    private IEnumerator FlyIngredient(
        ImpactInfo info, int row, int column)
    {
        Image ingredient = MakeImage(
            "Ingredient_" + row, rowSprites[row], root);

        RectTransform rect = ingredient.rectTransform;

        Vector2 start = WorldToUI(info.Center);

        Vector2 cornerA = WorldToUI(info.Center - info.Size * 0.5f);
        Vector2 cornerB = WorldToUI(info.Center + info.Size * 0.5f);

        Vector2 startSize = new Vector2(
            Mathf.Abs(cornerB.x - cornerA.x),
            Mathf.Abs(cornerB.y - cornerA.y));

        Vector2 finalSize =
            new Vector2(plateWidth * 0.6f, plateWidth * 0.13f);

        // Bottom to top: bread, meat, cheese, lettuce.
        int slot = row == 1 ? 0 : row == 0 ? 1 : row;

        Vector2 stackOffset = new Vector2(
            0f, plateWidth * (0.12f + slot * 0.13f));

        Vector2 destination =
            plates[column].anchoredPosition + stackOffset;

        float elapsed = 0f;

        while (elapsed < travelDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / travelDuration);
            float eased = t * t * (3f - 2f * t);

            rect.anchoredPosition =
                Vector2.Lerp(start, destination, eased);

            rect.sizeDelta =
                Vector2.Lerp(startSize, finalSize, eased);

            yield return null;
        }

        rect.SetParent(plates[column], false);
        rect.anchoredPosition = stackOffset;
        rect.sizeDelta = finalSize;

        arrived[column]++;

        if (arrived[column] == Rows)
            yield return CompleteBurger(column);
    }

    private IEnumerator CompleteBurger(int column)
    {
        // Briefly show the four assembled ingredients.
        yield return new WaitForSeconds(0.15f);

        RectTransform plate = plates[column];

        for (int i = plate.childCount - 1; i >= 0; i--)
            Destroy(plate.GetChild(i).gameObject);

        Image burger = MakeImage(
            "CompletedBurger", completedBurger, plate);

        burger.preserveAspect = true;

        RectTransform rect = burger.rectTransform;
        rect.sizeDelta =
            new Vector2(plateWidth * 0.9f, plateWidth * 0.8f);

        rect.anchoredPosition =
            new Vector2(0f, plateWidth * 0.38f);

        float elapsed = 0f;
        const float popDuration = 0.2f;

        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / popDuration);
            float scale = 1f + 0.15f * Mathf.Sin(t * Mathf.PI);

            rect.localScale = Vector3.one * scale;
            yield return null;
        }

        rect.localScale = Vector3.one;
    }

    private void OnDisable()
    {
        GameEvents.BrickDestroyed -= OnBrickDestroyed;
        StopAllCoroutines();

        if (root != null)
            Destroy(root.gameObject);

        ready = false;
        bricks.Clear();
        collected = new bool[Columns, Rows];
        arrived = new int[Columns];
    }
}