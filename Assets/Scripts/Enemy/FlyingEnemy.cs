using UnityEngine;

/// <summary>
/// Represents the behaviour of a flying enemy.
/// </summary>
public class FlyingEnemy : EnemyBehaviour
{
    [Header("Properties")]
    [Tooltip("The speed of the enemy.")]
    public float speed = 0.25f;

    [Tooltip("How fast the enemy should move when executing a random movement.")]
    public float randomMovementAmount = .1f;

    [Tooltip("The maximum deviation of the random movements from the origin location.")]
    public float randomDeviation = 2f;

    [Header("Collisions")]
    [Tooltip("The size of the collider box used for flying collision detection.")]
    public Vector2 collisionSize = new Vector2(0.5f, 0.5f);

    [Tooltip("The layers the enemy should collide with.")]
    public LayerMask collisionLayer;

    float sqrRandomDeviation;
    float perlinCoeff = 1f;
    float perlinFrame = 0f;
    SpriteRenderer spriteRenderer;

    private void Start()
    {
        perlinFrame = Random.Range(-100f, 100f);
        sqrRandomDeviation = randomDeviation * randomDeviation;
        Origin = transform.position;

        spriteRenderer = GetComponent<SpriteRenderer>();

        StartCoroutine(CreatePlayerScanCoroutine());
    }

    private void Update()
    {
        if (Global.Frozen) return;
        perlinFrame += Time.deltaTime;

        if(Target != null && Target.gameObject != null) {
            Vector2 newPosition = Vector2.MoveTowards(
                transform.position,
                Target.transform.position,
                speed * Time.deltaTime
            );

            int oldLayer = gameObject.layer; // This variable now stored our original layer
            gameObject.layer = 2; // The game object will now ignore all forms of raycasting

            Collider2D collision = Physics2D.OverlapBox(newPosition, collisionSize, 0f, collisionLayer);

            if (collision != null) {
                // attempt to retain the old Y position
                newPosition = new Vector2(newPosition.x + ((newPosition.x - collision.transform.position.x) / 4), transform.position.y);
            }

            gameObject.layer = oldLayer;
            transform.position = newPosition;

            spriteRenderer.flipX = ((Target.transform.position - transform.position).normalized).x > 0f;
        }
        else {
            Vector3 delta = new Vector3(
                (Mathf.PerlinNoise(perlinFrame, 0f) - 0.5f) * perlinCoeff * randomMovementAmount,
                (Mathf.PerlinNoise(0f, perlinFrame) - 0.5f) * perlinCoeff * randomMovementAmount
            );

            Vector3 newPos = transform.position + delta;

            if((newPos - Origin).sqrMagnitude > sqrRandomDeviation) {
                transform.position = transform.position;
                perlinCoeff = -perlinCoeff;
            }
            else {
                transform.position = newPos;
            }
        }
    }
}
