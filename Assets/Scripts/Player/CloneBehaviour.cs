using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Represents a clone.
/// </summary>
public class CloneBehaviour : PlayerLikeBehaviour {
    [Header("Physics")]
    public LayerMask obstacleLayer;
    public Vector2 collisionSize = new Vector2(0.5f, 0.5f);

    [Header("Animation")]
    [Tooltip("The name of the animator parameter that contains whether the player is moving or not. (bool)")]
    public string movingParameterName = "Moving";

    [Tooltip("The name of the animator parameter that contains whether the player is grounded or not. (bool)")]
    public string groundedParameterName = "Grounded";

    [Tooltip("The name of the animator parameter that contains whether the player is currently jumping. (bool)")]
    public string jumpingParameterName = "Jumping";

    [Header("Components")]
    public SpriteRenderer spriteRenderer;
    public Animator animator;

    [Header("Visuals")]
    public GameObject disappearVisual;

    [Header("Audio")]
    public AudioClip disappearSfx;

    [Header("Properties")]
    public float extraLifetime = 2f;

    public static bool cloneExists = false;

    Tweener positionSmoothing;
    float lifetime;
    bool lastWasGrounded = true;
    bool destroyQueued = false;
    float lastAttacked = float.PositiveInfinity;
    bool cameraTargetSet = false;

    /// <summary>
    /// The positions this clone should follow.
    /// </summary>
    public Queue<PlayerMovementSnapshot> Positions { get; set; } = new Queue<PlayerMovementSnapshot>();

    /// <summary>
    /// Destroys this clone.
    /// </summary>
    public void DestroyClone(bool force = true)
    {
        if(force || lifetime > 0.75f) {
            if (cameraTargetSet) {
                CameraHandler.Main.target = PlayerController.Main.transform;
            }

            positionSmoothing?.Kill();
            Positions.Clear();
            VisibleToEnemies = false;

            Global.PlayGlobalAudio(disappearSfx);

            Instantiate(disappearVisual, transform.position, disappearVisual.transform.rotation);
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (Global.Frozen) return;
        lifetime += Time.deltaTime;
        lastAttacked += Time.deltaTime;

        if(Input.GetButton("View Clone")) {
            CameraHandler.Main.target = transform;
            cameraTargetSet = true;
        } else if(cameraTargetSet) {
            CameraHandler.Main.target = PlayerController.Main.transform;
        }
    }

    private void FixedUpdate()
    {
        if (Global.Frozen) return;

        if (Positions.Count == 0) {
            if (lastWasGrounded && lastAttacked > 0.5f) {
                if (!destroyQueued) {
                    Invoke(nameof(ForceDestroy), extraLifetime);
                    destroyQueued = true;
                }
            } else {
                ForceDestroy();
            }

            return;
        }

        PlayerMovementSnapshot snapshot = Positions.Dequeue();

        if(Physics2D.OverlapBox(snapshot.Position, collisionSize, 0f, obstacleLayer)) {
            DestroyClone();
        } else {
            positionSmoothing = snapshot.Apply(transform, smooth: true);
            snapshot.Apply(spriteRenderer);
            snapshot.Apply(animator, groundedParameterName, jumpingParameterName, movingParameterName);
        }

        lastWasGrounded = snapshot.Grounded;
    }

    private void ForceDestroy() { DestroyClone(true); }

    public override void Damage() {
        lastAttacked = 0f;
    }

    public override bool VisibleToEnemies { get; set; } = true;

    private void Start()
    {
        cloneExists = true;
    }

    private new void OnDestroy()
    {
        cloneExists = false;
        base.OnDestroy();
    }
}

