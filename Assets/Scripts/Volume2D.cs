using UnityEngine;

/// <summary>
/// Handles audio sources that are affected by distance.
/// </summary>
public class Volume2D : MonoBehaviour {
    [Tooltip("The transform to use while calculting the volume.")]
    public Transform listenerTransform;

    [Tooltip("The target audio source.")]
    public AudioSource audioSource;

    public float minDist = 2;
    public float maxDist = 10;

    void Update()
    {
        float dist = Vector3.Distance(transform.position, listenerTransform.position);

        if (dist < minDist) {
            audioSource.volume = 1;
        }
        else if (dist > maxDist) {
            audioSource.volume = 0;
        }
        else {
            audioSource.volume = 1 - ((dist - minDist) / (maxDist - minDist));
        }
    }
}
