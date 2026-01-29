
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    None = 0,
    Playing = 1,
    Paused = 2,
    LevelComplete = 3,
    GameOver = 4
}

/// <summary>
/// Jam-friendly GameManager: method-driven, reference-based (no events).
/// Owns high-level flow: start level, end level, advance/retry, pause/resume.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Flow")]
    [SerializeField] private int startingLevelBuildIndex = 0;

    [Header("Pause")]
    [SerializeField] private bool pauseStopsTime = true;

    public GameState State { get; private set; } = GameState.None;
    public int CurrentLevelBuildIndex { get; private set; }

    //public LevelRunner CurrentLevelRunner { get; private set; }
    public LevelStats LastLevelStats { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CurrentLevelBuildIndex = startingLevelBuildIndex;

        SceneManager.sceneLoaded += HandleSceneLoaded;
        SetState(GameState.Playing);
        TogglePause();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Always reset timescale when entering a scene (avoid "stuck paused" bugs)
        // Time.timeScale = 1f;
        // Debug.Log("HandleSceneLoaded");

        // CurrentLevelRunner = null;
        SetState(GameState.None);
    }

    // public void RegisterLevelRunner(LevelRunner runner)
    // {
    //     CurrentLevelRunner = runner;
    //     SetState(GameState.Playing);

    //     // Jam default: auto-start gameplay when runner registers.
    //     CurrentLevelRunner.StartLevel();
    // }

    public void LevelComplete(LevelStats stats)
    {
        Time.timeScale = 1f;
        Debug.Log("LevelComplete");
        LastLevelStats = stats;
        SetState(GameState.LevelComplete);
    }

    public void GameOver(LevelStats stats)
    {
        Time.timeScale = 1f;
        Debug.Log("GameOver");
        LastLevelStats = stats;
        SetState(GameState.GameOver);
    }

    public void TogglePause()
    {
        if (State == GameState.Playing) Pause();
        else if (State == GameState.Paused) Resume();
    }

    public void Pause()
    {
        if (State != GameState.Playing) return;
        Debug.Log("Game Paused");

        SetState(GameState.Paused);

        Time.timeScale = 0f;
        Debug.Log("Game Paused 2");
        

        // if (CurrentLevelRunner != null)
        //     CurrentLevelRunner.OnPaused();
    }

    public void Resume()
    {
        if (State != GameState.Paused) return;

        
        Time.timeScale = 1f;
        Debug.Log("Game Resumed");
        

        SetState(GameState.Playing);

        // if (CurrentLevelRunner != null)
        //     CurrentLevelRunner.OnResumed();
    }

    public void AdvanceToNextLevel()
    {
        Time.timeScale = 1f;

        CurrentLevelBuildIndex++;

        if (CurrentLevelBuildIndex >= SceneManager.sceneCountInBuildSettings)
            CurrentLevelBuildIndex = SceneManager.GetActiveScene().buildIndex;

        LoadLevelByBuildIndex(CurrentLevelBuildIndex);
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        Debug.Log("Retrying level");
        LoadLevelByBuildIndex(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadLevelByBuildIndex(int buildIndex)
    {
        Time.timeScale = 1f;
        Debug.Log("Loading level by build index: " + buildIndex);
        SetState(GameState.None);
        SceneManager.LoadScene(buildIndex);
    }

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
