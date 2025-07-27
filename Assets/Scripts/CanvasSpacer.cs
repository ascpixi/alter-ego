using UnityEngine;

/// <summary>
/// Spaces elements around in a canvas, so that their placements stay the same on different screen resolutions.
/// </summary>
public class CanvasSpacer : MonoBehaviour
{
    private void Start()
    {
        SpaceElements(gameObject);       
    }

    /// <summary>
    /// Automatically spaces the elements of a full-screen element.
    /// </summary>
    /// <param name="g">The target game object. This object is expected to take up the entirety of the screen space.</param>
    public static void SpaceElements(GameObject g)
    {
        switch (Screen.width + "x" + Screen.height) {
            case "1366x768":
                Debug.Log("Fitting to 1366x768");
                return;
            case "1280x720":
                Debug.Log("Fitting to 1280x720");
                AddPadding(g, .5f, .5f);
                return;
            case "1920x1080":
                Debug.Log("Fitting to 1920x1080");
                AddPadding(g, -.5f, -.5f);
                return;
            case "2560x1440":
                Debug.Log("Fitting to 2560x1440");
                AddPadding(g, .5f, .5f);
                return;
            case "3840x2160":
                Debug.Log("Fitting to 3840x2160");
                AddPadding(g, .5f, .5f);
                return;
            default:
                Debug.LogWarning("Unknown screen resolution (" + Screen.width + "x" + Screen.height + ") - the UI can lack or have too much padding.");
                break;
        }
    }

    /// <summary>
    /// Offsets the children of the specified game object. This gives the effect of a padding/margin
    /// being applied.
    /// </summary>
    /// <param name="g">The target GameObject.</param>
    /// <param name="byX">By how much to move the elements in the X axis?</param>
    /// <param name="byY">By how much to mov the elements in the Y axis?</param>
    public static void AddPadding(GameObject g, float byX, float byY)
    {
        for (int i = 0; i < g.transform.childCount; i++) {
            var child = g.transform.GetChild(i);

            bool top = child.transform.position.y > g.transform.position.y;
            bool left = child.transform.position.x < g.transform.position.x;

            float offsetX = left ? byX : -byX;
            float offsetY = top ? -byY : byY;
            child.transform.position += new Vector3(offsetX, offsetY);
        }
    }
}
