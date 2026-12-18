using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Manages Pause and Resume functionality during gameplay (Esc key and HUD Pause button).
/// Freezes simulation time, pauses audio playback, blocks background UI clicks,
/// and provides Resume, Restart, and Main Menu actions.
/// </summary>
[DisallowMultipleComponent]
public class PauseMenuController : MonoBehaviour
{
    public static bool IsGamePaused { get; private set; }

    [Header("Core References")]
    [SerializeField] private StoryProgressionController storyProgression;
    [SerializeField] private GameplayAudioController gameplayAudioController;

    [Header("Pause UI")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button pauseHudButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Navigation")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private KeyCode pauseKey = KeyCode.Escape;

    private void Awake()
    {
        SetPausedState(false, false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        BindButtons();
    }

    private void OnDestroy()
    {
        UnbindButtons();

        if (IsGamePaused)
            SetPausedState(false, false);
    }

    private void Update()
    {
        if (!Input.GetKeyDown(pauseKey))
            return;

        if (storyProgression != null && storyProgression.CurrentSection == StorySection.Completed)
            return;

        TogglePause();
    }

    public void TogglePause()
    {
        if (IsGamePaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        if (IsGamePaused)
            return;

        if (storyProgression != null && storyProgression.CurrentSection == StorySection.Completed)
            return;

        SetPausedState(true, true);
    }

    public void ResumeGame()
    {
        if (!IsGamePaused)
            return;

        SetPausedState(false, true);
        if (gameplayAudioController != null)
            gameplayAudioController.PlayUiClick();
    }

    public void RestartGame()
    {
        SetPausedState(false, false);

        if (gameplayAudioController != null)
            gameplayAudioController.PlayUiClick();

        if (storyProgression != null)
            storyProgression.StartNewGame();
    }

    public void ReturnToMainMenu()
    {
        SetPausedState(false, false);

        if (string.IsNullOrWhiteSpace(mainMenuSceneName))
            return;

        if (!Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
        {
            Debug.LogError(
                "PauseMenuController: Scene '" + mainMenuSceneName + "' is not in Build Settings.",
                this
            );
            return;
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void SetPausedState(bool paused, bool togglePanel)
    {
        IsGamePaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;

        if (togglePanel && pausePanel != null)
            pausePanel.SetActive(paused);
        else if (!paused && pausePanel != null)
            pausePanel.SetActive(false);
    }

    private void BindButtons()
    {
        if (pauseHudButton != null)
        {
            pauseHudButton.onClick.RemoveListener(TogglePause);
            pauseHudButton.onClick.AddListener(TogglePause);
        }

        if (resumeButton != null)
        {
            resumeButton.onClick.RemoveListener(ResumeGame);
            resumeButton.onClick.AddListener(ResumeGame);
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(RestartGame);
            restartButton.onClick.AddListener(RestartGame);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
        }
    }

    private void UnbindButtons()
    {
        if (pauseHudButton != null)
            pauseHudButton.onClick.RemoveListener(TogglePause);

        if (resumeButton != null)
            resumeButton.onClick.RemoveListener(ResumeGame);

        if (restartButton != null)
            restartButton.onClick.RemoveListener(RestartGame);

        if (mainMenuButton != null)
            mainMenuButton.onClick.RemoveListener(ReturnToMainMenu);
    }
}
