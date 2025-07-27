using UnityEngine;

/// <summary>
/// Common functions to use with UnityEvent.
/// It's recommended to avoid this calling any method in this class from scripts.
/// </summary>
public sealed class CommonFunctions : MonoBehaviour {
    public Material defaultSpriteMaterial;
    public Material current;

    public void DestroyGameObject(GameObject obj)
    {
        if (obj == null) return;
        Destroy(obj);
    }

    public void DestroyUnityObject(Object obj)
    {
        if (obj == null) return;
        Destroy(obj);
    }

    public void DestroyParentVisual(GameObject obj)
    {
        if (obj == null) return;
        StartCoroutine(EyeCandy.DestroyChildren(obj, 0.5f));
    }

    public void ResetChildrenMaterial(GameObject obj)
    {
        if (obj == null) return;

        foreach (Transform child in obj.transform) {
            if(child.TryGetComponent<SpriteRenderer>(out var rend)) {
                rend.material = defaultSpriteMaterial;
            }
        }
    }

    public void SetChildrenMaterial(GameObject obj)
    {
        if (obj == null) return;

        foreach (Transform child in obj.transform) {
            if (child.TryGetComponent<SpriteRenderer>(out var rend)) {
                rend.material = current;
            }
        }
    }
}
