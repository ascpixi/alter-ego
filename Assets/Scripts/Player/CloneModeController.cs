using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Handles a copy of the player in clone mode.
/// </summary>
[RequireComponent(typeof(MovementController2D))]
class CloneModeController : PlayerLikeBehaviour {
    [Header("Prefabs")]
    public GameObject clonePrefab;

    [Header("Audio")]
    public AudioClip createCloneSfx;

    MovementController2D controller;
    readonly Queue<PlayerMovementSnapshot> recordedPositions = new Queue<PlayerMovementSnapshot>();

    public override bool VisibleToEnemies { get; set; } = false;

    void Start()
    {
        CameraHandler.Main.target = transform;
        controller = GetComponent<MovementController2D>();
    }

    private void FixedUpdate()
    {
        if (Global.Frozen) return;

#if DEBUG
        Debug.DrawRay(transform.position, new Vector2(0.05f, 0.05f), DebugTools.GetDebugColor(GetInstanceID()), 10f);
#endif
        recordedPositions.Enqueue(new PlayerMovementSnapshot(controller));
    }

    public CloneBehaviour ExitCloneMode(Vector2 currentPlayerPosition)
    {
        // Create clone and destroy this
        recordedPositions.Enqueue(new PlayerMovementSnapshot(controller));

        CameraHandler.Main.target = PlayerController.Main.transform;
        GameObject clone = Instantiate(clonePrefab, currentPlayerPosition, clonePrefab.transform.rotation);

        var behaviour = clone.GetComponent<CloneBehaviour>();
        behaviour.Positions = recordedPositions;
        behaviour.enabled = true;

        Global.PlayGlobalAudio(createCloneSfx);

        Destroy(gameObject);
        return behaviour;
    }

    public override void Damage() { }
}

