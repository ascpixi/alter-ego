using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Helper extension methods to the <see cref="UnityEngine"/> namespace.
/// </summary>
internal static class EngineExtensions {
    public static Vector2 Add(this Vector2 vec, float amt)
    {
        return new Vector2(vec.x + amt, vec.y + amt);
    }

    public static Vector2 Add(this Vector2 vec, float x, float y)
    {
        return new Vector2(vec.x + x, vec.y + y);
    }

    public static Vector2 Multiply(this Vector2 vec, float x, float y)
    {
        return new Vector2(vec.x * x, vec.y * y);
    }

    public static Vector3 Add(this Vector3 vec, float amt)
    {
        return new Vector3(vec.x + amt, vec.y + amt, vec.z);
    }

    public static Vector3 Add(this Vector3 vec, float x, float y)
    {
        return new Vector3(vec.x + x, vec.y + y, vec.z);
    }

    /// <summary>
    /// Picks a random element from this array.
    /// </summary>
    public static T Random<T>(this T[] array)
    {
        return array[UnityEngine.Random.Range(0, array.Length)];
    }
}

