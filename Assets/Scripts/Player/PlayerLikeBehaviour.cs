using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

/// <summary>
/// Represents a behaviour of a player-like character.
/// </summary>
public abstract class PlayerLikeBehaviour : MonoBehaviour
{
    readonly static List<PlayerLikeBehaviour> players = new List<PlayerLikeBehaviour>();

    /// <summary>
    /// A list of all the existing players.
    /// </summary>
    public static ReadOnlyCollection<PlayerLikeBehaviour> Players => players.AsReadOnly();

    protected void Awake()
    {
        players.Add(this);
    }

    protected void OnDestroy()
    {
        players.Remove(this);
    }

    /// <summary>
    /// Damages this player.
    /// Usually removes a set amount of hearts from the player, or kills the player. 
    /// </summary>
    public abstract void Damage();

    /// <summary>
    /// Returns a value indicating whether this player is visible to enemies.
    /// Enemies that encounter an object with this behaviour while this property is
    /// <see langword="false"/> should ignore this object in its entirety.
    /// </summary>
    public abstract bool VisibleToEnemies { get; set; }

    private void OnTriggerEnter2D(Collider2D collision) => OnAnyCollision2D(collision);

    private void OnCollisionEnter2D(Collision2D collision) => OnAnyCollision2D(collision.otherCollider);

    protected virtual void OnAnyCollision2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy")) {
            Damage();
        }
    }
}
