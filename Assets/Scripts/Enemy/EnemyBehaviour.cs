using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Represents the behaviour of an enemy.
/// </summary>
public class EnemyBehaviour : MonoBehaviour
{
    [Header("Player Tracking")]
    [Tooltip("The interval in seconds between player scans.")]
    public float playerScanInterval = 0.25f;

    [Tooltip("How far the enemy can see when scanning for new players.")]
    public float eyeRange = 10f;
    public Vector2 eyeDistanceScale = new Vector2(1f, 1.5f);

    [Tooltip("The tracking range of the enemy while following a player.")]
    public float trackRange = 15f;

    [Tooltip("Whether the enemy will abandon chasing a player when it sees a closer one.")]
    public bool noFocus;

    [Tooltip("The delay between target changes.")]
    public float targetChangeDelay = 0.5f;

    /// <summary>
    /// The target the enemy is currently tracking.
    /// </summary>
    public PlayerLikeBehaviour Target { get; set; }

    /// <summary>
    /// The origin position of the enemy. This acts as an "anchor" position.
    /// </summary>
    public Vector3 Origin { get; protected set; }

    /// <summary>
    /// Locates nearby player-like entities. The calls to this method should be limited,
    /// as this performs multiple squared-distance checks.
    /// </summary>
    /// <param name="radius">The maximum radius of the players the method should locate.</param>
    /// <returns>The found players.</returns>
    public List<PlayerLikeBehaviour> LocatePlayers(float radius)
    {
        float sqr = radius * radius;

#if DEBUG
        Debug.DrawLine(
            new Vector2(transform.position.x - (radius / 2), transform.position.y),
            new Vector2(transform.position.x + (radius / 2), transform.position.y),
            DebugTools.GetDebugColor(GetInstanceID()),
            0.25f
        );

        Debug.DrawLine(
            new Vector2(transform.position.x, transform.position.y - (radius / 2)),
            new Vector2(transform.position.x, transform.position.y + (radius / 2)),
            DebugTools.GetDebugColor(GetInstanceID()),
            0.25f
        );
#endif

        return PlayerLikeBehaviour.Players
            .Where(x => x.VisibleToEnemies)
            .Where (x => (x.transform.position - transform.position).sqrMagnitude <= sqr)
            .ToList();
    }

    /// <summary>
    /// Locates the nearest player to this enemy.
    /// </summary>
    /// <param name="radius">The maximum radius of the players the method should locate.</param>
    /// <returns>The nearest player in the specified radius, or <see langword="null"/> if no player is nearby within the radius.</returns>
    public PlayerLikeBehaviour LocateNearestPlayer(float radius, Vector2 distanceScale)
    {
        //#if DEBUG
        //        Debug.DrawLine(
        //            new Vector2(transform.position.x - (radius / 2), transform.position.y),
        //            new Vector2(transform.position.x + (radius / 2), transform.position.y),
        //            DebugTools.GetDebugColor(GetInstanceID()),
        //            0.25f
        //        );

        //        Debug.DrawLine(
        //            new Vector2(transform.position.x, transform.position.y - (radius / 2)),
        //            new Vector2(transform.position.x, transform.position.y + (radius / 2)),
        //            DebugTools.GetDebugColor(GetInstanceID()),
        //            0.25f
        //        );
        //#endif

        float sqr = radius * radius;
        var allPlayers = PlayerLikeBehaviour.Players;

        float minDistance = float.PositiveInfinity;
        PlayerLikeBehaviour closest = null;

        for (int i = 0; i < allPlayers.Count; i++) {
            var player = allPlayers[i];

            if (!player.VisibleToEnemies) continue;

            //float dist = (player.transform.position - transform.position).sqrMagnitude;

            // let dX, dY be <0; 1>
            // x3 = ((x2 - x1) * dX) ^ 2
            // y3 = ((y2 - y1) * dY) ^ 2
            float distX = Mathf.Pow((player.transform.position.x - transform.position.x) * distanceScale.x, 2f);
            float distY = Mathf.Pow((player.transform.position.y - transform.position.y) * distanceScale.y, 2f);
            float dist = distX + distY; // total distance is the sum of those two

            if(dist < minDistance) {
                minDistance = dist;
                closest = player;
            }
        }

        if(minDistance <= sqr) {
            return closest;
        } else {
            return null;
        }
    }

    /// <summary>
    /// Creates a coroutine that continuously checks for players in an area centered around the enemy.
    /// </summary>
    /// <returns>An enumerator for use with <see cref="MonoBehaviour.StartCoroutine(IEnumerator)"/></returns>
    protected IEnumerator CreatePlayerScanCoroutine() {
        float sqrTrackRange = trackRange * trackRange;

        while (true) {
            if (Global.Frozen) yield return null;
            yield return new WaitForSeconds(playerScanInterval);

            if (Target == null || noFocus) {
                var newPlayer = LocateNearestPlayer(eyeRange, eyeDistanceScale);
                Target = newPlayer;
            }
            else {
                if ((Target.transform.position - transform.position).sqrMagnitude > sqrTrackRange) {
                    // Enemy lost focus of the player
                    Target = null;
                    Origin = transform.position;

                    yield return new WaitForSeconds(targetChangeDelay);
                }
            }
        }
    }
}
