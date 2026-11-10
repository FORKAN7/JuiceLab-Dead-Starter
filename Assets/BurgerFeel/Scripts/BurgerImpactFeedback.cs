using UnityEngine;

public class BurgerImpactFeedback : MonoBehaviour
{
    [SerializeField] private ParticleSystem ketchupPrefab;
    [SerializeField] private ParticleSystem steamPrefab;

    private void OnEnable()
    {
        GameEvents.BrickDestroyed += ShowKetchup;
        GameEvents.BallHitPaddle += ShowSteam;
    }

    private void OnDisable()
    {
        GameEvents.BrickDestroyed -= ShowKetchup;
        GameEvents.BallHitPaddle -= ShowSteam;
    }

    private void ShowKetchup(ImpactInfo info)
    {
        SpawnEffect(ketchupPrefab, info.Point);
    }

    private void ShowSteam(ImpactInfo info)
    {
        SpawnEffect(steamPrefab, info.Point);
    }

    private void SpawnEffect(ParticleSystem prefab, Vector2 point)
    {
        if (prefab == null) return;

        ParticleSystem effect = Instantiate(
            prefab,
            new Vector3(point.x, point.y, 0f),
            Quaternion.identity);

        var main = effect.main;
        main.loop = false;
        main.stopAction = ParticleSystemStopAction.Destroy;

        effect.Play(true);
    }
}