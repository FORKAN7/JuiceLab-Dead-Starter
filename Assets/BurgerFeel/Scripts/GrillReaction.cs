using UnityEngine;

public class GrillReaction : MonoBehaviour
{
    [Header("Reaction")]
    [SerializeField, Range(0.01f, 0.3f)]
    private float squashAmount = 0.12f;

    [SerializeField, Min(0.05f)]
    private float duration = 0.18f;

    private Transform visual;
    private Vector3 normalScale;
    private float elapsed;
    private bool reacting;

    private void OnEnable()
    {
        GameEvents.BallHitPaddle += React;
    }

    private void OnDisable()
    {
        GameEvents.BallHitPaddle -= React;

        if (visual != null)
            visual.localScale = normalScale;

        reacting = false;
    }

    private bool FindVisual()
    {
        if (visual != null)
            return true;

        // Created at runtime by BurgerObjectVisual.
        foreach (Transform child in
                 GetComponentsInChildren<Transform>(true))
        {
            if (child.name != "AppearanceVisual")
                continue;

            visual = child;
            normalScale = visual.localScale;
            return true;
        }

        return false;
    }

    private void React(ImpactInfo info)
    {
        if (!FindVisual())
            return;

        // Restart using the original scale, avoiding accumulated stretch.
        elapsed = 0f;
        reacting = true;
    }

    private void LateUpdate()
    {
        if (!reacting || visual == null)
            return;

        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        float pulse = Mathf.Sin(t * Mathf.PI);

        visual.localScale = Vector3.Scale(
            normalScale,
            new Vector3(
                1f + squashAmount * pulse,
                1f - squashAmount * pulse,
                1f));

        if (t >= 1f)
        {
            visual.localScale = normalScale;
            reacting = false;
        }
    }
}