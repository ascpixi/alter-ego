using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Renders backgrounds.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundRenderer : MonoBehaviour
{
    [Tooltip("The available tiles.")]
    public Sprite[] tiles;

    [Tooltip("The size of a single tile.")]
    public Vector2Int tileSize;

    [Tooltip("How many pixels to allocate to the generated wall texture per single unit.")]
    public int pixelsPerUnit = 16;

    [Tooltip("The seed to use for the RNG.")]
    public int randomSeed = 0;

    const int RNG_BASE = 0xB6; // looks like "BG". i dunno
    System.Random rng;

    /// <summary>
    /// The sprite renderer to use.
    /// </summary>
    SpriteRenderer spriteRenderer;

    /// <summary>
    /// This method should not be called by any scripts.
    /// Initializes the renderer.
    /// </summary>
    public void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rng = new System.Random(RNG_BASE + randomSeed);
        UpdateSprite();
    }

    /// <summary>
    /// Updates the sprite.
    /// </summary>
    public void UpdateSprite()
    {
        spriteRenderer.sprite = GenerateSprite();
    }

    /// <summary>
    /// Generates the background sprite.
    /// </summary>
    /// <returns>The background sprite.</returns>
    public Sprite GenerateSprite()
    {
        int actualPpu = Mathf.CeilToInt(pixelsPerUnit * transform.localScale.x);
        int width = actualPpu * Mathf.CeilToInt(transform.localScale.x);
        int height = actualPpu * Mathf.CeilToInt(transform.localScale.y);

        Texture2D tex2d = new Texture2D(width, height, TextureFormat.ARGB32, false) { 
            filterMode = FilterMode.Point
        };

        for (int x = 0; x < width; x += tileSize.x) {
            if (x + tileSize.x > width) {
                continue;
            }

            for (int y = 0; y < height; y += tileSize.y) {
                if(y + tileSize.y > height) {
                    continue;
                }

                Sprite currentTile = tiles[rng.Next(tiles.Length)];
                Graphics.CopyTexture(
                    currentTile.texture, 0, 0, 0, 0, tileSize.x, tileSize.y,
                    tex2d, 0, 0, x, y
                );
            }
        }

        tex2d.Apply(false);
        return Sprite.Create(tex2d, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), actualPpu);
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(BackgroundRenderer))]
public sealed class BackgroundRendererEditor : Editor {
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        BackgroundRenderer rend = (BackgroundRenderer)target;

        if (GUILayout.Button("Update")) {
            rend.Start();
        }
    }
}
#endif