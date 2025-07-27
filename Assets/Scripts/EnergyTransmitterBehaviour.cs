using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Handles energy transmitters.
/// </summary>
public class EnergyTransmitterBehaviour : MonoBehaviour
{
    public SpriteRenderer begin;
    public SpriteRenderer end;
    public Sprite disabledSprite;

    [Tooltip("This event will be called when the energy line will be severed.")]
    public UnityEvent onDeactivated;

    [Tooltip("The energy line objects.")]
    public GameObject[] energyLines;

    [Tooltip("The audio source to use.")]
    public AudioSource audioSource;

    [Tooltip("The sound clip to play when the energy line is deactivated.")]
    public AudioClip deactivateSfx;

    public bool shakeCamera;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        onDeactivated.Invoke();
        foreach (var energyLine in energyLines) {
            Destroy(energyLine);
        }

        audioSource.Stop();
        audioSource.PlayOneShot(deactivateSfx);
        begin.sprite = disabledSprite;
        end.sprite = disabledSprite;

        if (shakeCamera) {
            CameraHandler.Main.Shake(0.1f, 0.1f);
        }
    }
}
