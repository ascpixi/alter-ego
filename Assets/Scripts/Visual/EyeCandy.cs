using System.Collections;
using UnityEngine;

/*
 * eye candy
 * visual images that are superficially attractive and entertaining but intellectually undemanding.
*/

/// <summary>
/// Methods related to stylized visual effects.
/// </summary>
public class EyeCandy : MonoBehaviour {
    [Tooltip("The particle to spawn when destroying a tile.")]
    public GameObject tileDestroyParticle;

    [Tooltip("The sound effect to play while a tile is being destroyed.")]
    public AudioClip tileDestroySfx;

    [Tooltip("The audio source to use.")]
    public AudioSource audioSource;

    static EyeCandy self;

    private void Start()
    {
        self = this;
    }

    /// <summary>
    /// Destroys the specified objects in quick succession. <br></br><br></br>
    /// This method is a coroutine, meaning it returns an <see cref="IEnumerator"/> meant to be used with <see cref="MonoBehaviour.StartCoroutine(IEnumerator)"/>.
    /// </summary>
    /// <param name="gameObjects">The <see cref="GameObject"/>s to destroy.</param>
    /// <param name="timespan">The timespan in which to destroy the objects.</param>
    public static IEnumerator DestroyTiles(GameObject[] gameObjects, float timespan)
    {
        float delay = timespan / gameObjects.Length;

        for (int i = 0; i < gameObjects.Length; i++) {
            var gameObject = gameObjects[i];
            Destroy(gameObject);
            Instantiate(self.tileDestroyParticle, gameObject.transform.position, self.tileDestroyParticle.transform.rotation);
            self.audioSource.PlayOneShot(self.tileDestroySfx);
            yield return new WaitForSeconds(delay);
        }
    }

    /// <summary>
    /// Destroys the children objects of the specified parent in quick succession, then destroys the parent. <br></br><br></br>
    /// This method is a coroutine, meaning it returns an <see cref="IEnumerator"/> meant to be used with <see cref="MonoBehaviour.StartCoroutine(IEnumerator)"/>.
    /// </summary>
    /// <param name="gameObject">The parent to process.</param>
    /// <param name="timespan">The timespan in which to destroy the objects.</param>
    public static IEnumerator DestroyChildren(GameObject gameObject, float timespan)
    {
        GameObject[] children = new GameObject[gameObject.transform.childCount];
        for (int i = 0; i < gameObject.transform.childCount; i++) {
            children[i] = gameObject.transform.GetChild(i).gameObject;
        }

        yield return DestroyTiles(children, timespan);
        Destroy(gameObject);
    }
}
