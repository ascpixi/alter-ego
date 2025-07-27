using System.Collections;
using UnityEngine;

/// <summary>
/// Responsible for handling camera behaviour.
/// </summary>
public class CameraHandler : MonoBehaviour
{
    [Tooltip("The target transform to track.")]
    public Transform target;

    [Tooltip("A child transform that contains the camera itself.")]
    public Transform cameraTransform;

    [Tooltip("Determines how long before the camera reaches its target destination.")]
    public float smoothSpeed = 0.125f;

    [Tooltip("The offset of the camera.")]
    public Vector3 offset;

    [Tooltip("Is this camera the main camera?")]
    public bool mainCamera;

    [Tooltip("The curve to use for camera shakes.")]
    public AnimationCurve shakeCurve;

    [Tooltip("The maximum distance the camera can have between the target.")]
    public float maximumDistanceFromCamera;

    /// <summary>
    /// The camera handler attached to the main camera.
    /// </summary>
    public static CameraHandler Main { get; private set; }

    /// <summary>
    /// Gets or sets whether or not the camera should track the target.
    /// </summary>
    public bool IsTracking { get; set; } = true;

    private float shakeMagnitude;
    private Vector3 currentVelocity;
    private Coroutine shakeCoroutine;

    /// <summary>
    /// Starts shaking the camera.
    /// </summary>
    /// <param name="duration">For how long, in seconds, should the camera shake?</param>
    /// <param name="magnitude">The magnitude of the shake - the higher the values, the more apparent the shake will be.</param>
    public void Shake(float duration, float magnitude)
    {
        if (shakeCoroutine != null && shakeMagnitude > magnitude) return; // Only stop shaking if the requested magnitude is higher than the current one
        StopShake();
        shakeCoroutine = StartCoroutine(ShakeCoroutine(duration, magnitude));
        shakeMagnitude = magnitude;
    }

    /// <summary>
    /// Stops shaking the camera.
    /// </summary>
    public void StopShake()
    {
        if(shakeCoroutine != null) {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }
    }

    IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        Vector3 originalPos = cameraTransform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration) {
            var curveMagnitude = magnitude * shakeCurve.Evaluate(elapsed / duration);
            float x = Random.Range(-1f, 1f) * curveMagnitude;
            float y = Random.Range(-1f, 1f) * curveMagnitude;

            cameraTransform.localPosition = new Vector3(x, y, originalPos.z);
            elapsed += Time.deltaTime;

            yield return null;
        }

        shakeCoroutine = null;
    }

    void Start()
    {
        if(cameraTransform == null) {
            Debug.LogWarning("cameraTransform is null!");
            cameraTransform = transform;
        }

        if(mainCamera) {
            if(Main != null) {
                Debug.LogWarning("More than one camera is set to be a main camera in the CameraHandler!");
            }
            else {
                Main = this;
            }
        }
    }

    void FixedUpdate()
    {
        if (IsTracking && target != null) {
            Vector3 desiredPosition = target.position + offset;

            Vector3 smoothedPosition = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref currentVelocity,
                smoothSpeed
            );

            transform.position = smoothedPosition;
        }
    }
}
