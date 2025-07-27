using DG.Tweening;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Represents the global world game object.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public sealed class Global : MonoBehaviour {
    [SerializeField]
    private Volume postProcessing;

    [SerializeField]
    private Animator transitionAnimator;

    [Header("Global Settings")]
    [Tooltip("The time between scene transitions.")]
    public float transitionTime;

    private static Global self;
    private AudioSource audioSource;

    static bool fullScreen = true;
    static bool frozen = false;

    float restartKeyPressedFor = 0f;

    /// <summary>
    /// Whether or not the scene is currently frozen.
    /// </summary>
    public static bool Frozen {
        get => frozen;
        set {
            if (value && !frozen) {
                DOTween.PauseAll();
            }
            else if(!value && frozen) {
                DOTween.PlayAll();
            }

            frozen = value;
        }
    }

    IEnumerator LoadLevelCoroutine(int levelIndex)
    {
        transitionAnimator.SetTrigger("ExitingLevel");

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(levelIndex);
        asyncLoad.allowSceneActivation = false;

        yield return new WaitForSeconds(transitionTime);

        Frozen = false; // reset freeze state on scene change
        asyncLoad.allowSceneActivation = true;
    }

    /// <summary>
    /// Loads the specified scene by its build index.
    /// </summary>
    /// <param name="levelIndex">The target scene's level index.</param>
    public static void LoadScene(int levelIndex)
    {
        self.StartCoroutine(self.LoadLevelCoroutine(levelIndex));
    }

    /// <summary>
    /// Attempts to load the next scene.
    /// </summary>
    public static void LoadNextScene()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if(nextIndex >= SceneManager.sceneCountInBuildSettings) {
            Debug.LogError($"Attempted to load the next scene ({nextIndex}) while no such scene exists");
            return;
        }

        LoadScene(nextIndex);
    }

    /// <summary>
    /// Attempts to load the previous scene.
    /// </summary>
    public static void LoadPreviousScene()
    {
        int prevIndex = SceneManager.GetActiveScene().buildIndex - 1;
        if (prevIndex >= SceneManager.sceneCountInBuildSettings) {
            Debug.LogError($"Attempted to load the previous scene ({prevIndex}) while no such scene exists");
            return;
        }

        LoadScene(prevIndex);
    }

    /// <summary>
    /// Reloads the current scene.
    /// </summary>
    public static void RestartCurrentScene() => LoadScene(SceneManager.GetActiveScene().buildIndex);

    /// <summary>
    /// Plays an audio clip, globally.
    /// </summary>
    /// <param name="clip">The target audio clip.</param>
    /// <param name="volume">The volume scale of the audio clip.</param>
    public static void PlayGlobalAudio(AudioClip clip, float volume = 1f)
    {
        self.audioSource.PlayOneShot(clip, volume);
    }

    /// <summary>
    /// The global post processing volume.
    /// </summary>
    public static Volume PostProcessing => self.postProcessing;

    void Start()
    {
        if(self != null) {
            Debug.LogWarning("More than one Global object is being created!");
            return;
        }

        self = this;
        audioSource = GetComponent<AudioSource>();
        fullScreen = Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen || Screen.fullScreenMode == FullScreenMode.FullScreenWindow;
    }

    Vector2Int MaximizeWithPadding(int width, int height, int padding)
    {
        var resolution = Screen.resolutions.Last();
        int paddedWidth = resolution.width - padding;
        int paddedHeight = resolution.height - padding;

        int highestMultiplier = Mathf.Min(paddedWidth / width, paddedHeight / height);
        return new Vector2Int(width * highestMultiplier, height * highestMultiplier);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F11)) {
#if PLATFORM_STANDALONE
            var resolution = Screen.resolutions.Last();

            if (!fullScreen) {
                Screen.SetResolution(resolution.width, resolution.height, FullScreenMode.FullScreenWindow);
                fullScreen = true;
            } else {
                var maximized = MaximizeWithPadding(320, 180, 32);
                Screen.SetResolution(maximized.x, maximized.y, FullScreenMode.Windowed);
                fullScreen = false;
            }
#else
            Screen.fullScreen = !Screen.fullScreen;
#endif
        }

#if PLATFORM_STANDALONE
        if (Input.GetKeyDown(KeyCode.Escape)) {
            Application.Quit();
        }
#endif

        if (Input.GetKey(KeyCode.R)) {
            restartKeyPressedFor += Time.deltaTime;
        } else {
            restartKeyPressedFor = 0f;
        }

        if(restartKeyPressedFor >= .5f && !Frozen) {
            restartKeyPressedFor = 0f;
            Frozen = true;
            RestartCurrentScene();
        }
    }

    void OnDestroy()
    {
        self = null;
    }
}

