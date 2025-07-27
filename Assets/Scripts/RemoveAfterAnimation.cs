using UnityEngine;

/// <summary>
/// Deletes an object after an <see cref="Animator"/> finishes playing.
/// </summary>
public class RemoveAfterAnimation : MonoBehaviour
{
    [Tooltip("The target animator to track.")]
    public Animator animator;

    private void Update()
    {
        if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 1) {
            Destroy(gameObject);
        }
    }
}
