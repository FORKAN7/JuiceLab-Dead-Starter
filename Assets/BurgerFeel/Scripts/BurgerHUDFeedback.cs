using TMPro;
using UnityEngine;

public class BurgerHUDFeedback : MonoBehaviour
{
    [Header("Text References")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;

    [Header("Timing")]
    [SerializeField, Min(0.05f)]
    private float duration = 0.3f;

    [Header("Score Feedback")]
    [SerializeField]
    private Color scoreFlash =
        new Color(1f, 0.8f, 0.2f);

    [SerializeField, Range(0f, 0.4f)]
    private float scoreScaleBoost = 0.18f;

    [Header("Life Loss Feedback")]
    [SerializeField]
    private Color lossFlash =
        new Color(1f, 0.2f, 0.15f);

    [SerializeField, Range(0f, 0.4f)]
    private float livesScaleBoost = 0.15f;

    private Vector3 scoreNormalScale;
    private Vector3 livesNormalScale;
    private Color scoreNormalColor;
    private Color livesNormalColor;

    private float scoreElapsed = -1f;
    private float livesElapsed = -1f;
    private int previousScore;

    private void Awake()
    {
        if (scoreText != null)
        {
            scoreNormalScale = scoreText.transform.localScale;
            scoreNormalColor = scoreText.color;
        }

        if (livesText != null)
        {
            livesNormalScale = livesText.transform.localScale;
            livesNormalColor = livesText.color;
        }
    }

    private void OnEnable()
    {
        GameEvents.ScoreChanged += OnScoreChanged;
        GameEvents.BallLost += OnBallLost;
    }

    private void OnDisable()
    {
        GameEvents.ScoreChanged -= OnScoreChanged;
        GameEvents.BallLost -= OnBallLost;

        Restore(scoreText, scoreNormalScale, scoreNormalColor);
        Restore(livesText, livesNormalScale, livesNormalColor);

        scoreElapsed = -1f;
        livesElapsed = -1f;
    }

    private void OnScoreChanged(int newScore)
    {
        if (newScore > previousScore)
            scoreElapsed = 0f;

        previousScore = newScore;
    }

    private void OnBallLost()
    {
        livesElapsed = 0f;
    }

    private void Update()
    {
        Animate(
            scoreText, scoreNormalScale, scoreNormalColor,
            scoreFlash, scoreScaleBoost, ref scoreElapsed);

        Animate(
            livesText, livesNormalScale, livesNormalColor,
            lossFlash, livesScaleBoost, ref livesElapsed);
    }

    private void Animate(
        TMP_Text label,
        Vector3 normalScale,
        Color normalColor,
        Color flashColor,
        float scaleBoost,
        ref float elapsed)
    {
        if (label == null || elapsed < 0f)
            return;

        elapsed += Time.unscaledDeltaTime;

        float t = Mathf.Clamp01(elapsed / duration);
        float pulse = Mathf.Sin(t * Mathf.PI);

        label.transform.localScale =
            normalScale * (1f + scaleBoost * pulse);

        label.color = Color.Lerp(normalColor, flashColor, pulse);

        if (t >= 1f)
        {
            Restore(label, normalScale, normalColor);
            elapsed = -1f;
        }
    }

    private void Restore(
        TMP_Text label, Vector3 normalScale, Color normalColor)
    {
        if (label == null)
            return;

        label.transform.localScale = normalScale;
        label.color = normalColor;
    }
}