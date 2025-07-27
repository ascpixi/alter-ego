using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Represents an enemy that chases down the player.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class ChasingEnemy : EnemyBehaviour
{
    [Header("Components")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    [Header("Animation")]
    public string walkingParameterName;

    [Header("Properties")]
    public float speed;
    public Vector2 collisionSize = new Vector2(0.5f, 0.5f);
    public LayerMask collisionLayers;

    void Start()
    {
        StartCoroutine(CreatePlayerScanCoroutine());
    }

    void Update()
    {
        if (Global.Frozen) return;

        if(Target != null) {
            Vector3 delta = Vector2.right * Mathf.Sign(Target.transform.position.x - transform.position.x) * speed * Time.deltaTime;
            Vector3 newPosition = transform.position + delta;

            if(!Physics2D.OverlapBox(newPosition, collisionSize, 0f, collisionLayers)) {
                spriteRenderer.flipX = delta.x < 0f;

                transform.position = newPosition;
                animator.SetBool(walkingParameterName, true);
            } else {
                animator.SetBool(walkingParameterName, false);

                if (Physics2D.OverlapBox(transform.position, collisionSize, 0f, collisionLayers)) {
                    // enemy is stuck inside an obstacle!
                    transform.position -= delta;
                }
            }
        }
        else {
            animator.SetBool(walkingParameterName, false);
        }
    }
}
