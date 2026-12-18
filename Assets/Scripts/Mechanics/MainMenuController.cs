using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controls the Main Menu UI for The Last Report: starting the gameplay scene,
/// toggling the How to Play overlay, playing UI click audio, and quitting.
/// </summary>
[DisallowMultipleComponent]
public class MainMenuController : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private string gameplaySceneName = "Gina_CoreSystem_Test";

    [Header("UI Panels")]
    [SerializeField] private GameObject howToPlayPanel;

    [Header("Buttons - Optional")]
    [SerializeField] private Button startGameButton;
    [SerializeField] private Button howToPlayButton;
    [SerializeField] private Button closeHowToPlayButton;
    [SerializeField] private Button quitGameButton;

    [Header("Audio - Optional")]
    [SerializeField] private AudioSource bgmAudioSource;
    [SerializeField] private AudioClip mainMenuBgm;
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioClip buttonClickSfx;

    private void Awake()
    {
        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);

        BindButtons();
        StartMenuMusic();
    }

    private void OnDestroy()
    {
        if (startGameButton != null)
            startGameButton.onClick.RemoveListener(StartGame);

        if (howToPlayButton != null)
            howToPlayButton.onClick.RemoveListener(OpenHowToPlay);

        if (closeHowToPlayButton != null)
            closeHowToPlayButton.onClick.RemoveListener(CloseHowToPlay);

        if (quitGameButton != null)
            quitGameButton.onClick.RemoveListener(QuitGame);
    }

    /// <summary>Loads the configured gameplay scene.</summary>
    public void StartGame()
    {
        PlayClickSfx();

        if (string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            Debug.LogError("MainMenuController: Gameplay scene name is empty.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(gameplaySceneName))
        {
            Debug.LogError(
                "MainMenuController: Scene '" + gameplaySceneName +
                "' is not added to Build Settings.",
                this
            );
            return;
        }

        SceneManager.LoadScene(gameplaySceneName);
    }

    /// <summary>Displays the How to Play instruction panel.</summary>
    public void OpenHowToPlay()
    {
        PlayClickSfx();

        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(true);
    }

    /// <summary>Hides the How to Play instruction panel.</summary>
    public void CloseHowToPlay()
    {
        PlayClickSfx();

        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);
    }

    /// <summary>Exits the application (or stops Play Mode in the Unity Editor).</summary>
    public void QuitGame()
    {
        PlayClickSfx();
        Debug.Log("MainMenuController: Quit requested.", this);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void BindButtons()
    {
        if (startGameButton != null)
        {
            startGameButton.onClick.RemoveListener(StartGame);
            startGameButton.onClick.AddListener(StartGame);
        }

        if (howToPlayButton != null)
        {
            howToPlayButton.onClick.RemoveListener(OpenHowToPlay);
            howToPlayButton.onClick.AddListener(OpenHowToPlay);
        }

        if (closeHowToPlayButton != null)
        {
            closeHowToPlayButton.onClick.RemoveListener(CloseHowToPlay);
            closeHowToPlayButton.onClick.AddListener(CloseHowToPlay);
        }

        if (quitGameButton != null)
        {
            quitGameButton.onClick.RemoveListener(QuitGame);
            quitGameButton.onClick.AddListener(QuitGame);
        }
    }

    private void StartMenuMusic()
    {
        if (bgmAudioSource == null || mainMenuBgm == null)
            return;

        bgmAudioSource.clip = mainMenuBgm;
        bgmAudioSource.loop = true;
        if (!bgmAudioSource.isPlaying)
            bgmAudioSource.Play();
    }

    private void PlayClickSfx()
    {
        if (sfxAudioSource != null && buttonClickSfx != null)
            sfxAudioSource.PlayOneShot(buttonClickSfx);
    }
}
