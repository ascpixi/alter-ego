using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Spawns instances of <see cref="GameObject"/> around a fixed area.
/// </summary>
public class Spawner : MonoBehaviour
{
    [Header("Spawn Properties")]
    [Tooltip("The GameObject to spawn.")]
    public GameObject target;

    [Tooltip("How frequently to spawn the specified GameObject."), Min(0)]
    public float spawnFrequency = 1f;

    [Tooltip("How much to randomize the delay between spawning the GameObjects by."), Min(0)]
    public float delayRandomization = 0.5f;

    [Tooltip("The size of the spawner.")]
    public Bounds bounds;

    [Tooltip("How much GameObjects to spawn when the spawner is initialized."), Min(0)]
    public int initSpawnAmount;

    private void Start()
    {
        for (int i = 0; i < initSpawnAmount; i++) {
            SpawnOne();
        }

        StartCoroutine(SpawnerCoroutine());
    }

    IEnumerator SpawnerCoroutine()
    {
        while (true) {
            yield return new WaitForSeconds(spawnFrequency + Random.Range(-delayRandomization, delayRandomization));
            SpawnOne();
        }
    }

    /// <summary>
    /// Spawns one instance of <see cref="target"/>.
    /// </summary>
    public void SpawnOne()
    {
        Instantiate(target, GetRandomWorldPosition(), target.transform.rotation, transform);
    }

    /// <summary>
    /// Gets a random world position that is inside the spawner's bounds.
    /// </summary>
    public Vector3 GetRandomWorldPosition()
    {
        return transform.TransformPoint(GetRandomLocalPosition());
    }

    /// <summary>
    /// Gets a random local position that is inside the spawner's bounds.
    /// </summary>
    public Vector3 GetRandomLocalPosition()
    {
        return new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y),
            transform.position.z
        );
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireCube(bounds.center, bounds.size);
    }
#endif
}
