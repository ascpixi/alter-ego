using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartupHandler : MonoBehaviour
{
    int currentlySelected = 0;
    bool waitingForFileSelect = false;
    public Transform selectSprite;
    public SpriteRenderer[] choiceRenderers;
    public AudioSource audioSource;
    public AudioClip selectionChangeSfx;
    public GameObject uiGameObject;
    public float selectionYSize;
    public int firstLevelIndex = 1;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log($"Alter Ego v{Application.version} @ {Application.unityVersion}");
        Debug.Log("If you are a player and you want to share this log with others, please make sure to remove any personal information. Thank you.");
        
        if (SaveState.Main.currentLevel != 0) {
            Debug.Log($"A save state was found at the level #{SaveState.Main.currentLevel}");
            waitingForFileSelect = true;
            uiGameObject.SetActive(true);
        } else {
            Debug.Log("No save-state found, jumping right to the intro");
            SceneManager.LoadScene(1);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (waitingForFileSelect) {
            if (Input.GetKeyDown(KeyCode.DownArrow)) {
                choiceRenderers[currentlySelected].color = Color.white;
                currentlySelected++;
                if(currentlySelected >= 3) {
                    currentlySelected = 0;
                }
                audioSource.PlayOneShot(selectionChangeSfx);
            } else if (Input.GetKeyDown(KeyCode.UpArrow)) {
                choiceRenderers[currentlySelected].color = Color.white;

                currentlySelected--;
                if (currentlySelected < 0) {
                    currentlySelected = 2;
                }
                audioSource.PlayOneShot(selectionChangeSfx);

            }

            choiceRenderers[currentlySelected].color = Color.black;
            selectSprite.transform.localPosition = new Vector2(0, -(currentlySelected * selectionYSize));

            if (Input.GetKeyDown(KeyCode.Return)) {
                switch (currentlySelected) {
                    case 0:
                        // Continue
                        Debug.Log("Player has requested to load the current save file.");
                        Global.LoadScene(firstLevelIndex + SaveState.Main.currentLevel);
                        break;
                    case 1:
                        // New game
                        Debug.Log("Player has requested to create a new game!");
                        SaveState.WipeMainSave();
                        Global.LoadNextScene();
                        break;
                    case 2:
                        Application.Quit();
                        return;
                    default:
                        break;
                }
            }
        }
    }
}
