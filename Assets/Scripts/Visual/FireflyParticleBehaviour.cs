using System.Collections;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// Handles fireflies.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public sealed class FireflyParticleBehaviour : MonoBehaviour
{
    static Vector2 VectorFromAngle(float theta)
    {
        return new Vector2(Mathf.Cos(theta), Mathf.Sin(theta)); // Trig is fun
    }

    SpriteRenderer spriteRenderer;
    Vector2 currentVector;

    [Tooltip("The speed of the particle.")]
    public float speed = 0.5f;

    [Tooltip("The delay between direction changes.")]
    public float directionChangeFrequency = 2f;

    [Tooltip("The lifetime of the particle, in seconds.")]
    public float lifetime = 6f;

    [Tooltip("The maximum amount of randomness that can be applied to the lifetime.")]
    public float lifetimeRandomness = 3f;

    [Tooltip("The duration of the fade in/out animation.")]
    public float fadeDuration = 1f;

    [Tooltip("The color randomizer brightness range.")]
    public float brightnessRandomRange = 0.1f;

    IEnumerator MovementCoroutine()
    {
        while (true) {
            currentVector = VectorFromAngle(Random.Range(0, 360)) * speed;
            yield return new WaitForSeconds(directionChangeFrequency);
        }
    }

    IEnumerator LifetimeCoroutine()
    {
        float actualLifetime = lifetime - (Random.Range(-lifetimeRandomness, lifetimeRandomness)) - fadeDuration;
        
        spriteRenderer.DOFade(1f, fadeDuration);
        yield return new WaitForSeconds(actualLifetime);
        spriteRenderer.DOFade(0f, fadeDuration);
        yield return new WaitForSeconds(fadeDuration);

        Destroy(gameObject);
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        float brightnessDelta = Random.Range(0f, brightnessRandomRange) - (brightnessRandomRange / 2);
        spriteRenderer.color = new Color(
            spriteRenderer.color.r - brightnessDelta,
            spriteRenderer.color.g - brightnessDelta,
            spriteRenderer.color.b - brightnessDelta
        );

        StartCoroutine(MovementCoroutine());
        StartCoroutine(LifetimeCoroutine());
    }

    private void OnDestroy()
    {
        spriteRenderer.DOKill();
    }

    void Update()
    {
        transform.Translate(currentVector * Time.deltaTime);
    }
}
