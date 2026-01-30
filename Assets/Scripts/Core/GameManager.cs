using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    None = 0,
    InMenu = 1,      // boot / menu state
    Playing = 2,
    Paused = 3,
    GameOver = 4
}



public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; } = GameState.None;
    [SerializeField] private ChaosSystem chaosSystem = new ChaosSystem();

    public static event Action<ChaosState> OnStateChanged;
    public static event Action<GameState> OnGameStateChanged;
<<<<<<< Updated upstream
    public static event Action OnBadHit;
    public static event Action OnGoodHit;

    public ChaosState CurrentChaosState => chaosSystem.CurrentChaosState;
    private ChaosState lastChaosState;
    
=======
    public static event Action<int> OnBadHit;
    public static event Action<int> OnGoodHit;
    private int score=1;
>>>>>>> Stashed changes
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SetState(GameState.InMenu);
    }
    private void Update()
    {
        if (State != GameState.Playing)
            return;

        chaosSystem.Update(Time.deltaTime);
        if(lastChaosState != chaosSystem.CurrentChaosState)
        {
            lastChaosState = chaosSystem.CurrentChaosState;
            OnStateChanged?.Invoke(lastChaosState);
        }
    }

    public void StartGame()
    {
        SetState(GameState.Playing);
        chaosSystem.Initialize();

        lastChaosState = chaosSystem.CurrentChaosState;
        OnStateChanged?.Invoke(lastChaosState);

        Time.timeScale = 1f;
    }


    public void GameOver()
    {
        Time.timeScale = 0f;
        //LastLevelStats = stats;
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

    public void RetryLevel()
    {
        //since we decided on one infinite level, we just start the game again'
        // its in a separate method in case we do have some other logic for retry later
        StartGame();
    }
    public void SetState(GameState newState)
    {
        State = newState;
        OnGameStateChanged?.Invoke(State);
    }

    public void GoodHit()
    {
        score+=6;
        OnGoodHit?.Invoke(score);
    }
    public void BadHit()
    {
        score-=10;
        OnBadHit?.Invoke(score);

    }
}