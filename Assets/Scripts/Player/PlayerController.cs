using UnityEngine;
using UnityEngine.Rendering.Universal;
using DG.Tweening;

/// <summary>
/// Handles players.
/// </summary>
[DisallowMultipleComponent, RequireComponent(typeof(MovementController2D))]
public class PlayerController : PlayerLikeBehaviour
{
    [Header("Components")]
    public SpriteRenderer spriteRenderer;
    public AudioSource audioSource;
    public Animator animator;

    [Header("Prefabs")]
    public GameObject cloneModePlayerPrefab;

    [Header("Animation")]
    public string cloningParameterName = "Cloning";
    public string hurtParameterName = "Hurt";
    public float hurtAnimationDuration = .7f;
    public float winAnimationDuration = 1f;

    [Header("Audio")]
    public AudioClip cloningSfx;
    public AudioClip hurtSfx;
    public AudioClip levelPassSfx;

    [Header("Misc.")]
    [Tooltip("Is this the main player?")]
    public bool mainPlayer = true;

    [Tooltip("The strength of the vignette that appears while in clone mode."), Range(0f, 1f)]
    public float cloneVignetteStrength = 0.15f;

    [Tooltip("How fast the vignette should appear.")]
    public float cloneVignetteTransitionTime = 0.2f;

    MovementController2D movement;
    GameObject cloneModePlayer;
    CloneBehaviour clone;

    /// <summary>
    /// The movement controller of the player.
    /// </summary>
    public MovementController2D Movement => movement;

    /// <summary>
    /// The main player controller.
    /// </summary>
    public static PlayerController Main { get; private set; }

    /// <summary>
    /// Whether the player is in clone mode or not.
    /// </summary>
    public bool IsCloning { get; private set; }

    /// <summary>
    /// Whether the player is dead (or currently playing the death animation).
    /// </summary>
    public bool IsDead { get; private set; }

    private void Start()
    {
        movement = GetComponent<MovementController2D>();

        if (mainPlayer) {
            if (Main != null)
                Debug.LogWarning("More than one player was marked with being the main player!");
            else
                Main = this;
        }
    }

    void Update()
    {
        if (Global.Frozen) return;

        if(transform.position.y <= -200f) {
            // how do you even go that far down...
            Debug.LogWarning("The player fell out of the map!");
            Damage();
        }

        if(clone != null) {
            if (Input.GetButtonDown("Clone")) {
                clone.DestroyClone();
                clone = null;
            }
        } else {
            if (!movement.Airborne && !movement.Moving && Input.GetButton("Clone") && !IsCloning) {
                // Enter cloning mode
                IsCloning = true;
                movement.Controllable = false;
                animator.SetBool(cloningParameterName, true);
                cloneModePlayer = Instantiate(cloneModePlayerPrefab, transform.position, cloneModePlayerPrefab.transform.rotation);

                audioSource.clip = cloningSfx;
                audioSource.loop = true;
                audioSource.Play();

                if(Global.PostProcessing.profile.TryGet<Vignette>(out var vignette)) {
                    DOTween.To(
                        () => vignette.intensity.value,
                        x => vignette.intensity.value = x,
                        cloneVignetteStrength,
                        cloneVignetteTransitionTime
                    );
                }
            }
            else if (!Input.GetButton("Clone") && IsCloning) {
                // Exit cloning mode
                IsCloning = false;
                movement.Controllable = true;

                if (cloneModePlayer != null) {
                    clone = cloneModePlayer.GetComponent<CloneModeController>().ExitCloneMode(transform.position);
                    cloneModePlayer = null;
                    animator.SetBool(cloningParameterName, false);
                }
                else {
                    Debug.LogWarning("Attempted to get out of clone mode while there is no clone mode player controller! The state of the controller may be corrupt!");
                }

                audioSource.Stop();
                audioSource.clip = null;
                audioSource.loop = false;

                if (Global.PostProcessing.profile.TryGet<Vignette>(out var vignette)) {
                    DOTween.To(
                        () => vignette.intensity.value,
                        x => vignette.intensity.value = x,
                        0f,
                        cloneVignetteTransitionTime
                    );
                }
            }
        }
    }

    public override void Damage()
    {
        if (IsDead) return;

        animator.SetBool(cloningParameterName, false);
        animator.SetBool(movement.groundedParameterName, true);
        animator.SetBool(movement.jumpingParameterName, false);
        animator.SetTrigger(hurtParameterName);
        audioSource.Stop();
        Movement.Freeze();
        IsCloning = false;
        IsDead = true;

        // Cancel clone mode
        Destroy(cloneModePlayer);
        cloneModePlayer = null;
        CameraHandler.Main.target = transform;

        Global.Frozen = true;

        audioSource.PlayOneShot(hurtSfx);
        this.RunAfter(hurtAnimationDuration, () => Global.RestartCurrentScene());
    }

    protected override void OnAnyCollision2D(Collider2D other)
    {
        base.OnAnyCollision2D(other);

        if (other.gameObject.CompareTag("WinCheckpoint")) {
            Movement.Freeze();
            Global.Frozen = true;

            SaveState.Main.currentLevel = LevelData.Current.levelIndex + 1;
            SaveState.Main.Save();

            audioSource.PlayOneShot(levelPassSfx);

            float actualDuration = winAnimationDuration * 1.25f;

            transform.DOMove(other.transform.position, actualDuration);
            transform.DORotate(new Vector3(0f, 0f, 115f), actualDuration);
            transform.DOScale(.25f, actualDuration * 1.5f);

            this.RunAfter(winAnimationDuration * 1.5f, () => Global.LoadNextScene());
        }
    }

    public override bool VisibleToEnemies { get; set; } = true;
}
