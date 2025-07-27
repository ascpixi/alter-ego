using UnityEngine;

/// <summary>
/// Tools related to debugging.
/// </summary>
internal static class DebugTools {
#if DEBUG
    static int currentColorIndex = 0;
    static readonly Color[] colorCircle = new Color[] {
        Color.red,
        Color.green,
        Color.cyan,
        Color.magenta,
        Color.yellow,
    };
#endif

    /// <summary>
    /// Gets the next debug color from the circular color array. Every time this method is called
    /// the index of the color is rotated.
    /// </summary>
    public static Color GetDebugColor()
    {
#if DEBUG
        Color c = colorCircle[currentColorIndex];
        currentColorIndex++;
        if (currentColorIndex >= colorCircle.Length) currentColorIndex = 0;
        return c;
#else
        return Color.clear;
#endif
    }

    /// <summary>
    /// Gets a debug color for the object with the specified instance ID.
    /// </summary>
    public static Color GetDebugColor(int instanceId) {
#if DEBUG
        return colorCircle[Mathf.Abs(instanceId) % (colorCircle.Length)];
#else
        return Color.clear;
#endif
    }
}
