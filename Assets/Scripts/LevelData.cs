using UnityEngine;

/// <summary>
/// Information about the current level.
/// </summary>
public class LevelData : MonoBehaviour {
    [Tooltip("The index of this level as determined in the level selection screen.")]
    public int levelIndex;

    /// <summary>
    /// The current level data. <see langword="null"/> if the player currently isn't playing a level.
    /// </summary>
    public static LevelData Current { get; private set; }

    /// <summary>
    /// Whether the player is playing a level.
    /// </summary>
    public static bool InLevel { get => Current != null; }

    private void Start()
    {
        Current = this;
    }

    private void OnDestroy()
    {
        Current = null;
    }
}