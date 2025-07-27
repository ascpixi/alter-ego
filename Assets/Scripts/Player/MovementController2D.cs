// copyright (c) ascpixi 2022
// this file is NOT to be distributed without the explicit consent of the author
using DG.Tweening;
using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(Rigidbody2D))]
public class MovementController2D : MonoBehaviour {
    [Header("Movement")]
    [Tooltip("The speed of the player.")]
    public float speed;

    [Tooltip("How high can the player jump?")]
    public float jumpHeight;

    [Tooltip("How many times is the player allowed to jump when not on the ground?")]
    [Min(0)]
    public int extraJumpAmount = 0;

    [Tooltip("The control the player has over jumping. If the player releases the jump button, and they are airborne, their velocity will be multiplied by this value.")]
    [Range(0, 1)]
    public float jumpControlMultiplier = 0.8f;

    [Tooltip("The multiplier to apply to the jump velocity while the player is moving.")]
    [Range(0, 1)]
    public float movingJumpMultiplier = 0.5f;

    [Header("Collisions")]
    [Tooltip("The X size of the box used for collision detection.")]
    public float collisionSizeX;

    [Tooltip("The Y size of the box used for collision detection.")]
    public float collisionSizeY;

    [Tooltip("The layer the ground is on.")]
    public LayerMask groundLayer;

    [Tooltip("The offset from the edges of the collision box to check for walls. Higher values will reduce the possibility of jumping off walls, and lower values will reduce the possibility of the collision system detecting nearby walls that the player is not currently colliding with.")]
    public float wallCollisionLeniency = 0.0005f;

    [Tooltip("How many more raycasts beyond the main middle one to cast? Lower values will improve performance at the cost of accuracy. This value should always be a multiple of 2."), Min(0)]
    public int extraRaycastAmount = 4;

    [Header("Timing")]
    // For reference: Celeste's acceleration speed is 6 and decelleration is 3 frames at constant 60fps.
    // Unity's FixedUpdate runs at *roughly* 30 fps.
    [Tooltip("How many FixedUpdate frames the character needs to reach top speed.")]
    public int accelerationSpeed = 3;

    [Tooltip("How many FixedUpdate frames the character needs to completely stop.")]
    public int decelerationSpeed = 1;

    [Tooltip("The starting multiplier for the acceleration curve."), Range(0, 1)]
    public float accelerationBase = 0.5f;

    [Tooltip("The curve to use for acceleration.")]
    public AnimationCurve accelerationCurve;

    [Tooltip("The curve to use for deceleration.")]
    public AnimationCurve decelerationCurve;

    [Header("Leniency")]
    [Tooltip("When the jump button is pressed, the controller will trigger a jump as soon as the player is grounded within this amount of time.")]
    public float jumpInputBufferingTime;

    [Tooltip("If the player will press the jump button, the game will allow them to jump if they were grounded within this amount of time. Higher values can allow the player to jump in mid-air.")]
    public float jumpGroundedLeniency;

    [Header("Animation")]
    [Tooltip("The name of the animator parameter that contains whether the player is moving or not. (bool)")]
    public string movingParameterName = "Moving";

    [Tooltip("The name of the animator parameter that contains whether the player is grounded or not. (bool)")]
    public string groundedParameterName = "Grounded";

    [Tooltip("The name of the animator parameter that contains whether the player is currently jumping. (bool)")]
    public string jumpingParameterName = "Jumping";

    [Tooltip("When landing, this scale will be applied for a quick time with elastic easing, giving a 'squishy' effect.")]
    public Vector2 landSquishScale = new Vector2(1.2f, 0.8f);

    [Tooltip("For how long to apply the squish effect when landing?")]
    public float landSquishTime = 0.5f;

    [Tooltip("When jumping while airborne, this scale will be applied for a quick time with elastic easing, giving a 'squishy' effect.")]
    public Vector2 extraJumpSquishScale = new Vector2(1.2f, 0.8f);

    [Tooltip("For how long to apply the squish effect when jumping while airborne?")]
    public float extraJumpSquishTime = 0.5f;

    [Header("Components")]
    [Tooltip("The sprite renderer to use.")]
    public SpriteRenderer spriteRenderer;

    [Tooltip("The animator to use.")]
    public Animator animator;

    [Tooltip("The Transform to use when applying visual transformations.")]
    public Transform visualTransform;

    [Tooltip("The audio source to use.")]
    public AudioSource audioSource;

    [Header("Visual")]
    [Tooltip("The prefab particle to spawn when the player lands. (nullable)")]
    public GameObject landParticlePrefab;

    [Tooltip("The prefab particle to spawn when the player turns. (nullable)")]
    public GameObject turnParticlePrefab;

    [Tooltip("The prefab particle to spawn when the player executes an extra jump. (nullable)")]
    public GameObject extraJumpParticlePrefab;

    [Header("Audio")]
    [Tooltip("The sound clips to play when the player hits the ground.")]
    public AudioClip[] groundHitSfx;

    [Tooltip("The volume of the ground hit sound effect."), Range(0, 1)]
    public float groundHitSfxVolume = 0.6f;

    [Tooltip("The sound clip to play when the player jumps.")]
    public AudioClip jumpSfx;

    [Tooltip("The sound clips to play when the player is walking.")]
    public AudioClip[] walkSfx;

    [Tooltip("How frequently to play the walk sound effect.")]
    public float walkSfxDelay = 0.4f;

    [Tooltip("The volume of the walk sound effect."), Range(0, 1)]
    public float walkSfxVolume = 0.5f;

    [Tooltip("The sound clip to play when the player makes an extra jump.")]
    public AudioClip extraJumpSfx;

    Rigidbody2D rb;
    Tweener visualTransformTween = null;

    public readonly Countdown jumpBuffer = new Countdown();
    public readonly Countdown coyoteTime = new Countdown();

    bool wasGrounded = true;
    float lastTurn = 0f;
    float decelerationTurn = 0f;
    int jumpsUsed = 0;
    bool jumping = false;
    float velocityYTrack = 0f;
    float walkSfxLastPlayed;
    float lastHorizontalInput = 0f;
    int accelerationFrame = 0;

    /// <summary>
    /// Whether or not the player is currently grounded. This performs a raycast check.
    /// It's recommended to use <see cref="GroundedCoyote"/> in performance-critical regions.
    /// </summary>
    public bool Grounded {
        get {
            // Three seperate raycasts - right, left, and middle.
            // The || operator short-circuits and when one statement is true, the other ones do not execute,
            // meaning that only an optimal amount of raycasts is made.
            return
                Physics2D.Raycast(transform.position, Vector2.down, collisionSizeY, groundLayer) ||
                Physics2D.Raycast(new Vector2(transform.position.x + (collisionSizeY * 0.5f), transform.position.y), Vector2.down, collisionSizeY, groundLayer) ||
                Physics2D.Raycast(new Vector2(transform.position.x - (collisionSizeY * 0.5f), transform.position.y), Vector2.down, collisionSizeY, groundLayer);
        }
    }

    /// <summary>
    /// Whether the coyote time buffer has not yet ended. This is similar to <see cref="Grounded"/>, but it
    /// does not perform any raycast checks, making it less taxing on the CPU.
    /// </summary>
    public bool GroundedCoyote {
        get => !coyoteTime.Ended;
    }

    /// <summary>
    /// Whether the player is controllable.
    /// </summary>
    public bool Controllable { get; set; } = true;

    /// <summary>
    /// Gets the last observed Y velocity. This is different from <see cref="Rigidbody2D.velocity"/>, as it
    /// is synchronized with the rendering loop, and as such, can be used in methods like Update.
    /// </summary>
    public float FallingVelocity => velocityYTrack;

    /// <summary>
    /// Whether the player is currently airborne (velocity not equal to zero).
    /// </summary>
    public bool Airborne => FallingVelocity != 0f;

    /// <summary>
    /// Whether the player is currently falling.
    /// </summary>
    public bool Falling => FallingVelocity < 0f;

    /// <summary>
    /// Whether the player is currently jumping.
    /// </summary>
    public bool Jumping => jumping;

    /// <summary>
    /// The rigidbody used by the controller.
    /// </summary>
    public Rigidbody2D Rigidbody => rb;

    /// <summary>
    /// Whether the player is currently facing left.
    /// </summary>
    public bool FacingLeft { get; private set; } = false;

    /// <summary>
    /// Whether the player is currently moving.
    /// </summary>
    public bool Moving => Controllable && Input.GetAxisRaw("Horizontal") != 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints |= RigidbodyConstraints2D.FreezePositionX;
        rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
    }

    /// <summary>
    /// Freezes this movement controller.
    /// </summary>
    public void Freeze()
    {
        Controllable = false;
        rb.constraints |= RigidbodyConstraints2D.FreezePositionY;
    }

    /// <summary>
    /// Un-freezes this movement controller. This will enable the player to control the object.
    /// </summary>
    public void Unfreeze()
    {
        Controllable = true;
        rb.constraints ^= RigidbodyConstraints2D.FreezePositionY;
    }

    /// <summary>
    /// Forces an movement update.
    /// </summary>
    public void ForceUpdate()
    {
        velocityYTrack = rb.velocity.y;
    }

    /// <summary>
    /// Checks if a movement is realistically possible.
    /// </summary>
    /// <param name="newPosition">The new position to simulate the object in.</param>
    /// <returns><see langword="true"/> if the movement is possible, <see langword="false"/> otherwise.</returns>
    public bool SimulateMovement(Vector3 newPosition)
    {
        // Cast a ray from the start of the player's collider in the direction the new position is
        // relative to the player's position.
        Vector3 start = transform.position;
        Vector3 direction = (newPosition - start).normalized;

        // Main raycast
        if (!Physics2D.Raycast(start, direction, collisionSizeX, groundLayer)) {
#if DEBUG
            Debug.DrawRay(start, direction * collisionSizeX, Color.green);
#endif

            // Extra raycasts
            for (int i = 1; i <= extraRaycastAmount / 2; i++) {
                Vector2 originPositive = new Vector2(start.x, start.y + (collisionSizeY / 2 / i) - wallCollisionLeniency);
                Vector2 originNegative = new Vector2(start.x, start.y - (collisionSizeY / 2 / i) + wallCollisionLeniency);

                if (
                    Physics2D.Raycast(originPositive, direction, collisionSizeX, groundLayer) ||
                    Physics2D.Raycast(originNegative, direction, collisionSizeX, groundLayer)
                ) {
#if DEBUG
                    Debug.DrawRay(originPositive, direction * collisionSizeX, Color.red, Time.fixedDeltaTime);
                    Debug.DrawRay(originNegative, direction * collisionSizeX, Color.red, Time.fixedDeltaTime);
#endif
                    return false;
                }
#if DEBUG
                else {
                    Debug.DrawRay(originPositive, direction * collisionSizeX, Color.green, Time.fixedDeltaTime);
                    Debug.DrawRay(originNegative, direction * collisionSizeX, Color.green, Time.fixedDeltaTime);
                }
#endif
            }
        }
        else {
#if DEBUG
            Debug.DrawRay(start, direction * collisionSizeX, Color.red, Time.fixedDeltaTime);
#endif
            return false;
        }

        return true;
    }

    void ClearVisualTransformTweener()
    {
        if (visualTransformTween != null) {
            visualTransformTween.Complete();
            visualTransformTween = null;
        }
    }

    /// <summary>
    /// Makes the player jump.
    /// </summary>
    void Jump()
    {
        if (coyoteTime.Ended) {
            if (extraJumpParticlePrefab != null)
                Instantiate(
                    extraJumpParticlePrefab,
                    transform.position,
                    extraJumpParticlePrefab.transform.rotation
                );

            if (extraJumpSfx != null)
                audioSource.PlayOneShot(extraJumpSfx);

            ClearVisualTransformTweener();
            visualTransformTween =
                visualTransform.DOPunchScale(extraJumpSquishScale, extraJumpSquishTime, vibrato: 1);

            jumpsUsed++;
        }
        else {
            if (jumpSfx != null)
                audioSource.PlayOneShot(jumpSfx);
        }

        jumping = true;
        //rb.velocity = new Vector2(rb.velocity.x, jumpHeight * (Moving ? movingJumpMultiplier : 1f));
		
		rb.velocity = new Vector2(0, jumpHeight * (Moving ? movingJumpMultiplier : 1f));
rb.angularVelocity = 0f;
        jumpBuffer.Position = 0f;
    }

    void Update()
    {
        if (Global.Frozen) return;

        walkSfxLastPlayed += Time.deltaTime;

        jumpBuffer.Advance();
        coyoteTime.Advance();

        if (jumping && rb.velocity.y <= 0f) {
            jumping = false;
        }

        if (rb.velocity.y < velocityYTrack) {
            velocityYTrack = rb.velocity.y;
        }
		
		if(jumping){
			rb.velocity = new Vector2(0, rb.velocity.y);
		}

        if (Input.GetButtonDown("Jump")) {
            jumpBuffer.Position = jumpInputBufferingTime;
        }

        if (!Controllable) {
            return;
        }

        if (Input.GetButtonUp("Jump")) {
            if (jumping) {
                rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * jumpControlMultiplier);
                jumping = false;
            }
        }

        bool currentlyGrounded = Grounded;
        if (currentlyGrounded) {
            coyoteTime.Position = jumpGroundedLeniency;
            jumpsUsed = 0;
            velocityYTrack = rb.velocity.y; // should be 0
        }

        animator.SetBool(groundedParameterName, GroundedCoyote);
        animator.SetBool(movingParameterName, Moving);

        if (!jumpBuffer.Ended && (GroundedCoyote || jumpsUsed < extraJumpAmount)) {
            if (!Physics2D.Raycast(transform.position, Vector2.up, collisionSizeY, groundLayer)) {
                Jump();
            }
        }

        // Play walk sfx
        if (walkSfx != null && Moving && currentlyGrounded && walkSfxLastPlayed >= walkSfxDelay) {
            walkSfxLastPlayed = 0f;
            audioSource.PlayOneShot(walkSfx.Random(), walkSfxVolume);
        }

        animator.SetBool(jumpingParameterName, jumping);

        if (coyoteTime.Ended && wasGrounded) {
            wasGrounded = false;
        }

        if (GroundedCoyote && !wasGrounded) {
            wasGrounded = true;

            if (groundHitSfx != null)
                audioSource.PlayOneShot(groundHitSfx.Random(), groundHitSfxVolume);

            velocityYTrack = 0f;

            ClearVisualTransformTweener();
            visualTransformTween = visualTransform.DOPunchScale(
                landSquishScale,
                landSquishTime,
                vibrato: 1
            );

            if (landParticlePrefab != null)
                Instantiate(landParticlePrefab, transform.position, landParticlePrefab.transform.rotation);
        }
    }

    void FixedUpdate()
    {
        if (Global.Frozen) return;

        float horz = Input.GetAxisRaw("Horizontal");
        float dir = Mathf.Sign(horz);

        if (lastHorizontalInput != 0f && horz == 0f) {
            accelerationFrame = -decelerationSpeed;
        }

        if (Controllable && horz != 0f) {
            // Player is controllable and is currently holding either one of the directional buttons
            if (lastTurn == 0f || lastTurn != dir) {
                // Player changed directions
                accelerationFrame = 0;
                lastTurn = dir;
                decelerationTurn = dir;

                if (turnParticlePrefab != null) {
                    Instantiate(turnParticlePrefab, transform.position, turnParticlePrefab.transform.rotation)
                        .transform.localScale *= new Vector2(dir, 1);
                }
            }

            float actualSpeed = speed * (accelerationBase + (accelerationCurve.Evaluate(Mathf.Clamp01(accelerationFrame / accelerationSpeed))) * (1f - accelerationBase));
            Vector3 simulatedPosition = transform.position + new Vector3(Input.GetAxisRaw("Horizontal") * speed, 0);
            Vector3 desiredPosition = transform.position + new Vector3(Input.GetAxisRaw("Horizontal") * actualSpeed, 0);

            if (SimulateMovement(simulatedPosition)) {
                transform.position = desiredPosition;
            }

            FacingLeft = horz < 0f;
            spriteRenderer.flipX = FacingLeft;
        }
        else {
            lastTurn = 0f;

            if (accelerationFrame < 0) {
                Debug.Log(decelerationTurn);
                float deceleration = speed * decelerationCurve.Evaluate(Mathf.Clamp01(Mathf.Abs(accelerationFrame) / decelerationSpeed));
                Vector3 simulatedPosition = transform.position + new Vector3(decelerationTurn * (speed + 0.05f), 0);
                Vector3 desiredPosition = transform.position + new Vector3(decelerationTurn * deceleration, 0);
                if (SimulateMovement(simulatedPosition)) {
                    transform.position = desiredPosition;
                }
            }
        }

        lastHorizontalInput = horz;
        accelerationFrame++;
    }

    void OnDestroy()
    {
        visualTransformTween?.Kill();
    }
}
