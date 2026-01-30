using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    None = 0,
    InMenu = 1,      // boot / menu state
    Playing = 2,
    Paused = 3,
    LevelComplete = 4,
    GameOver = 5
}

/// <summary>
/// Jam-friendly GameManager: method-driven, reference-based (no events).
/// Owns high-level flow: start game, start level, end level, advance/retry, pause/resume.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Flow")]
    [SerializeField] private int menuSceneBuildIndex = 0;
    [SerializeField] private int firstGameplayBuildIndex = 1;
    [SerializeField] private bool startInMenu = true;

    public GameState State { get; private set; } = GameState.None;
    public int CurrentLevelBuildIndex { get; private set; }

    public LevelRunner CurrentLevelRunner { get; private set; }
    public LevelStats LastLevelStats { get; private set; }

    private bool _gameStarted;

    // =========================================================
    // Unity lifecycle
    // =========================================================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CurrentLevelBuildIndex = menuSceneBuildIndex;

        SceneManager.sceneLoaded += HandleSceneLoaded;

        _gameStarted = !startInMenu;
        SetState(_gameStarted ? GameState.None : GameState.InMenu);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Avoid "stuck paused" bugs
        Time.timeScale = 1f;

        CurrentLevelRunner = null;

        // Stay in menu mode until StartGame() is called
        if (!_gameStarted && startInMenu)
            SetState(GameState.InMenu);
        else
            SetState(GameState.None);
    }

    // =========================================================
    // Level runner registration
    // =========================================================

    public void RegisterLevelRunner(LevelRunner runner)
    {
        CurrentLevelRunner = runner;

        if (_gameStarted)
        {
            SetState(GameState.Playing);
            CurrentLevelRunner.StartLevel();
        }
        else
        {
            SetState(GameState.InMenu);
        }
    }

    // =========================================================
    // Game flow
    // =========================================================

    public void StartGame()
    {
        if (_gameStarted)
            return;

        _gameStarted = true;
        Time.timeScale = 1f;

        // If gameplay scene already loaded
        if (CurrentLevelRunner != null)
        {
            SetState(GameState.Playing);
            CurrentLevelRunner.StartLevel();
            return;
        }

        // Otherwise load first gameplay level
        CurrentLevelBuildIndex = firstGameplayBuildIndex;
        LoadLevelByBuildIndex(CurrentLevelBuildIndex);
    }

    public void LevelComplete(LevelStats stats)
    {
        Time.timeScale = 0f;
        LastLevelStats = stats;
        SetState(GameState.LevelComplete);
    }

    public void GameOver(LevelStats stats)
    {
        Time.timeScale = 0f;
        LastLevelStats = stats;
        SetState(GameState.GameOver);
    }

    // =========================================================
    // Pause
    // =========================================================

    public void TogglePause()
    {
        if (State == GameState.Playing) Pause();
        else if (State == GameState.Paused) Resume();
    }

    public void Pause()
    {
        if (State != GameState.Playing)
            return;

        SetState(GameState.Paused);
        Time.timeScale = 0f;

        if (CurrentLevelRunner != null)
            CurrentLevelRunner.OnPaused();
    }

    public void Resume()
    {
        if (State != GameState.Paused)
            return;

        Time.timeScale = 1f;
        SetState(GameState.Playing);

        if (CurrentLevelRunner != null)
            CurrentLevelRunner.OnResumed();
    }

    // =========================================================
    // Scene transitions
    // =========================================================

    public void AdvanceToNextLevel()
    {
        Time.timeScale = 1f;

        if (!_gameStarted)
            _gameStarted = true;

        CurrentLevelBuildIndex++;

        if (CurrentLevelBuildIndex >= SceneManager.sceneCountInBuildSettings)
            CurrentLevelBuildIndex = SceneManager.GetActiveScene().buildIndex;

        LoadLevelByBuildIndex(CurrentLevelBuildIndex);
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;

        if (!_gameStarted)
            _gameStarted = true;

        LoadLevelByBuildIndex(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadLevelByBuildIndex(int buildIndex)
    {
        Time.timeScale = 1f;
        SetState(GameState.None);
        SceneManager.LoadScene(buildIndex);
    }

    // =========================================================
    // Internal
    // =========================================================

    private void SetState(GameState newState)
    {
        State = newState;
    }
}

[System.Serializable]
public class LevelStats
{
    public int goodCollected;
    public int evilHitsTaken;
    public int damageTaken;
    public int roundsSurvived;
    public float timeElapsed;
}
