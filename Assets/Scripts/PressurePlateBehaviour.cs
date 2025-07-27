using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PressurePlateBehaviour : MonoBehaviour
{
    public AudioSource audioSource;
    public SpriteRenderer spriteRenderer;

    public Sprite pressedSprite;
    public Sprite unpressedSprite;

    public AudioClip activateSfx;
    public AudioClip deactivateSfx;

    public UnityEvent onActivation;
    public UnityEvent onDeactivation;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        spriteRenderer.sprite = pressedSprite;
        audioSource.PlayOneShot(activateSfx);
        onActivation.Invoke();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        spriteRenderer.sprite = unpressedSprite;
        audioSource.PlayOneShot(deactivateSfx);
        onDeactivation.Invoke();
    }
}
