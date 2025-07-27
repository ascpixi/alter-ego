using System;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using UnityEngine;

/// <summary>
/// Represents a save-state.
/// </summary>
[Serializable]
public class SaveState {
    /// <summary>
    /// The current level the player is at.
    /// </summary>
    public int currentLevel = 0;

    static SaveState()
    {
        Main = Load(MAIN_SAVE_PATH);
    }

    public static readonly string MAIN_SAVE_PATH =  $"{Application.persistentDataPath}/save_data.dat";

    /// <summary>
    /// The main save-state.
    /// </summary>
    public static SaveState Main { get; private set; }
    
    /// <summary>
    /// The file system path of the save state.
    /// </summary>
    [field: NonSerialized]
    public string Path { get; private set; }

    /// <summary>
    /// Loads a save state from the specified location.
    /// </summary>
    /// <param name="path">The target path to the save state file.</param>
    /// <returns>If found, the deserialized <see cref="SaveState"/>. If the file does not exist, a blank save state is returned.</returns>
    public static SaveState Load(string path)
    {
        BinaryFormatter bf = new BinaryFormatter();

        if (!File.Exists(path)) {
            Debug.Log($"Save file does not exist at {path}, will use a blank save file.");
            return new SaveState() { Path = path };
        }

        using (FileStream fs = new FileStream(path, FileMode.Open)) {
            SaveState save = (SaveState)bf.Deserialize(fs);
            save.Path = path;
            return save;
        }
    }

    /// <summary>
    /// Saves this save state.
    /// </summary>
    public void Save()
    {
        BinaryFormatter bf = new BinaryFormatter();

        using(FileStream fs = new FileStream(Path, FileMode.Create)) {
            bf.Serialize(fs, this);
        }
    }

    /// <summary>
    /// Wipes the main save (resets all values back to default).
    /// </summary>
    public static void WipeMainSave()
    {
        Main = new SaveState() { Path = MAIN_SAVE_PATH };
        Main.Save();
    }
}
