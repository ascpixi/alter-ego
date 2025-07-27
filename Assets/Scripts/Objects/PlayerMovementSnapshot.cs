using System;
using UnityEngine;
using DG.Tweening;

/// <summary>
/// Represents a snapshot of a players movements.
/// </summary>
public readonly struct PlayerMovementSnapshot {
    [Flags]
    enum State : int {
        None = 0,
        Grounded = 1,
        Jumping = 2,
        FacingLeft = 4,
        Moving = 8
    }

    readonly Vector2 position;
    readonly State animationState;

    /// <summary>
    /// The position of the player at the time of taking the snapshot.
    /// </summary>
    public Vector2 Position => position;

    /// <summary>
    /// Whether the player was grounded at the time of taking the snapshot.
    /// </summary>
    public bool Grounded => animationState.HasFlag(State.Grounded);

    /// <summary>
    /// Whether the player was jumping at the time of taking the snapshot.
    /// </summary>
    public bool Jumping => animationState.HasFlag(State.Jumping);

    /// <summary>
    /// Whether the player was moving at the time of taking the snapshot.
    /// </summary>
    public bool Moving => animationState.HasFlag(State.Moving);

    /// <summary>
    /// Creates a snapshot of a movement controller.
    /// </summary>
    /// <param name="controller">The target controller.</param>
    public PlayerMovementSnapshot(MovementController2D controller)
    {
        position = controller.transform.position;
        animationState = State.None |
            (controller.animator.GetBool(controller.groundedParameterName) ? State.Grounded : State.None) |
            (controller.animator.GetBool(controller.jumpingParameterName) ? State.Jumping : State.None) |
            (controller.FacingLeft ? State.FacingLeft : State.None) |
            (controller.animator.GetBool(controller.movingParameterName) ? State.Moving : State.None);
    }

    /// <summary>
    /// Applies the snapshot to the target transform.
    /// </summary>
    public Tweener Apply(Transform transform, bool smooth)
    {
        if (smooth) {
            return transform.DOMove(position, Time.deltaTime);
        } else {
            transform.position = position;
            return null;
        }
    }

    /// <summary>
    /// Applies the snapshot to the target component.
    /// </summary>
    public void Apply(SpriteRenderer rend)
    {
        rend.flipX = animationState.HasFlag(State.FacingLeft);
    }

    /// <summary>
    /// Applies the snapshot to the target component.
    /// </summary>
    public void Apply(Animator animator, string groundedParamName, string jumpingParamName, string movingParamName)
    {
        animator.SetBool(groundedParamName, Grounded);
        animator.SetBool(jumpingParamName, Jumping);
        animator.SetBool(movingParamName, Moving);
    }
}

