using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    None = 0,
    InMenu = 1,      
    Playing = 2,
    Paused = 3,
    GameOver = 4
}

[Serializable]
public struct GameplayStats
{
    // Current run
    public float elapsedTimeSeconds;
    public int maxScoreThisRun;

    // Best run (persisted)
    public float bestSurvivalTimeSeconds;
    public int bestRunMaxScore;

    public override string ToString()
    {
        return $"Run: t={elapsedTimeSeconds:0.00}s max={maxScoreThisRun} | " +
               $"Best: t={bestSurvivalTimeSeconds:0.00}s max={bestRunMaxScore}";
    }
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; } = GameState.None;
    [SerializeField] private ChaosSystem chaosSystem = new ChaosSystem();

    public static event Action<ChaosState> OnStateChanged;
    public static event Action<GameState> OnGameStateChanged;

    public ChaosState CurrentChaosState => chaosSystem.CurrentChaosState;
    private ChaosState lastChaosState;

    public static event Action<int> OnBadHit;
    public static event Action<int> OnGoodHit;


    [Header("Score Settings")]
    [SerializeField] private int startingScore = 0;
    [SerializeField] private int goodHitDelta = 6;
    [SerializeField] private int badHitDelta = 10; 

    private int score;
    private int maxScoreThisRun;

    private float runStartTime;
    private bool runActive;

    private float bestSurvivalTimeSeconds;
    private int bestRunMaxScore;

    private const string PP_BEST_TIME = "BEST_SURVIVAL_TIME_SECONDS";
    private const string PP_BEST_MAXSCORE = "BEST_RUN_MAX_SCORE";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadBestRun();
    }

    private void Start()
    {
        SetState(GameState.InMenu);
    }

    private void Update()
    {
        if (State != GameState.Playing)
            return;

        chaosSystem.Update(Time.deltaTime);
        if (lastChaosState != chaosSystem.CurrentChaosState)
        {
            UpdateChaosState();
        }
    }
    public void NewGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        SceneManager.sceneLoaded += Reload;

        void Reload(Scene scene, LoadSceneMode loadSceneMode)
        {
            SceneManager.sceneLoaded -= Reload;
            SetState(GameState.InMenu);
            chaosSystem.ForceStateChange(ChaosState.Normal);
            UpdateChaosState();
        }
    }
    public void StartGame()
    {
        score = startingScore;
        OnGoodHit?.Invoke(score);
        maxScoreThisRun = score;

        runStartTime = Time.time;
        runActive = true;

        SetState(GameState.Playing);

        chaosSystem.Initialize();
        UpdateChaosState();

        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        SaveBestRunIfImproved();

        runActive = false;

        Time.timeScale = 0f;
        SetState(GameState.GameOver);
    }

    public void TogglePause()
    {
        if (State == GameState.Playing) Pause();
        else if (State == GameState.Paused) Resume();
    }

    public void Pause()
    {
        if (State != GameState.Playing)
            return;

        // If player alt-tabs or pauses then quits, we still want best saved
        SaveBestRunIfImproved();

        SetState(GameState.Paused);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (State != GameState.Paused)
            return;

        Time.timeScale = 1f;
        SetState(GameState.Playing);
    }

    public void Restart()
    {
        int buildIndex = SceneManager.GetActiveScene().buildIndex;

        void OnLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.buildIndex != buildIndex) return;

            SceneManager.sceneLoaded -= OnLoaded;
            // only start the game when the scene is actually done loading
            StartGame();
        }

        SceneManager.sceneLoaded += OnLoaded;
        SceneManager.LoadScene(buildIndex);
    }

    public void SetState(GameState newState)
    {
        State = newState;
        OnGameStateChanged?.Invoke(State);
    }


    public void GoodHit()
    {
        score += goodHitDelta;
        if (score > maxScoreThisRun) maxScoreThisRun = score;

        OnGoodHit?.Invoke(score);
    }

    public void BadHit()
    {
        score -= badHitDelta;

        OnBadHit?.Invoke(score);
    }


    /// <summary>
    /// UI can call this any time to read current run + best run stats from before this run (game over screen)
    /// </summary>
    public GameplayStats GetCurrentGameplayStats()
    {
        
        float elapsed = GetCurrentRunElapsedSeconds();

        return new GameplayStats
        {
            elapsedTimeSeconds = elapsed,
            maxScoreThisRun = maxScoreThisRun,
            bestSurvivalTimeSeconds = bestSurvivalTimeSeconds,
            bestRunMaxScore = bestRunMaxScore
        };
    }

    /// <summary>
    /// UI can call this any time to read the best run stats
    /// (specific panel in the main menugame over screen )
    /// </summary>
    public GameplayStats GetBestRunStats()
    {
        return new GameplayStats
        {
            elapsedTimeSeconds = 0f,
            maxScoreThisRun = 0,
            bestSurvivalTimeSeconds = bestSurvivalTimeSeconds,
            bestRunMaxScore = bestRunMaxScore
        };
    }


    private float GetCurrentRunElapsedSeconds()
    {
        if (!runActive) return 0f;
        if (State != GameState.Playing && State != GameState.Paused && State != GameState.GameOver)
            return 0f;

        return Mathf.Max(0f, Time.time - runStartTime);
    }

    private void LoadBestRun()
    {
        bestSurvivalTimeSeconds = PlayerPrefs.GetFloat(PP_BEST_TIME, 0f);
        bestRunMaxScore = PlayerPrefs.GetInt(PP_BEST_MAXSCORE, 0);
    }

    private void SaveBestRunIfImproved()
    {
        if (!runActive) return;

        float elapsed = GetCurrentRunElapsedSeconds();

        // Best run is based SOLELY on survival time (your requirement)
        if (elapsed > bestSurvivalTimeSeconds)
        {
            bestSurvivalTimeSeconds = elapsed;
            bestRunMaxScore = maxScoreThisRun;

            PlayerPrefs.SetFloat(PP_BEST_TIME, bestSurvivalTimeSeconds);
            PlayerPrefs.SetInt(PP_BEST_MAXSCORE, bestRunMaxScore);
            PlayerPrefs.Save();
        }
    }

    private void UpdateChaosState()
    {
        lastChaosState = chaosSystem.CurrentChaosState;
        OnStateChanged?.Invoke(lastChaosState);

    }
    private void OnApplicationQuit()
    {
        SaveBestRunIfImproved();
    }

    private void OnApplicationPause(bool pause)
    {
        // alt-tab safety
        if (pause)
            SaveBestRunIfImproved();
    }
}
