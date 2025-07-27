using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles audio that's persistent across scenes.
/// </summary>
public class PersistentAudioHandler : MonoBehaviour
{
    /// <summary>
    /// The main <see cref="PersistentAudioHandler"/> instance.
    /// </summary>
    public static PersistentAudioHandler Main { get; private set; }
    readonly List<AudioSource> channels = new List<AudioSource>();

    private void Start()
    {
        if(Main != this && Main != null) {
            Destroy(gameObject);
            return;
        }

        channels.AddRange(GetComponents<AudioSource>());
        Main = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Gets an audio channel that is currently not playing any audio sample.
    /// If there are no free audio channels, a new one will be created.
    /// </summary>
    public static AudioSource GetFreeAudioChannel()
    {
        foreach (var channel in Main.channels) {
            if (channel.isPlaying) continue;
            return channel;
        }

        var newChannel = Main.gameObject.AddComponent<AudioSource>();
        Main.channels.Add(newChannel);
        return newChannel;
    }

    /// <summary>
    /// Gets an audio channel by its index (ID).
    /// </summary>
    public static AudioSource GetChannelById(int id)
    {
        return Main.channels[id];
    }
}
