using UnityEngine;
using TMPro;
using System.Runtime.Serialization;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    
    public GameObject menuUI;
    public GameObject hudUI;
    public GameObject pauseUI;
    public GameObject gameOverUI;

    public TextMeshProUGUI scoreText;

    

    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        HideAll();
        menuUI.SetActive(true);
    }
    private void Start()
    {
        SubscribeToModeEvents();
    }
    private void OnDisable()
    {
        GameManager.OnBadHit -= BadHit;
        GameManager.OnGoodHit -= GoodHit;
    }
    private void SubscribeToModeEvents()
    {
        GameManager.OnBadHit += BadHit;
        GameManager.OnGoodHit += GoodHit;
    }
    private void BadHit(int score)
    {
        if(score < 0){ 
            score = 0;
            scoreText.text = score.ToString();
            return;
        }
        scoreText.text = score.ToString();
    }
    private void GoodHit(int score)
    {
        scoreText.text = score.ToString();
    }
    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            if (GameManager.Instance.State == GameState.Playing) {
                ShowPauseMenu();
            }
            else if (GameManager.Instance.State == GameState.Paused) {
                Resume();
            }
        }
    }

    void HideAll() {
        menuUI.SetActive(false);
        hudUI.SetActive(false);
        pauseUI.SetActive(false);
        gameOverUI.SetActive(false);
    }

    public void Resume()
    {
        ShowGamePlay();
        GameManager.Instance.TogglePause();
    }
    public void Restart()
    {
        int buildIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;

        void OnLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
        {
            if (scene.buildIndex != buildIndex) return;

            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnLoaded;

            // Only hide the menu when the scene is actually done loading
            HideAll();
            hudUI.SetActive(true);
        }

        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnLoaded;

        GameManager.Instance.Restart();
    }
    public void ShowMainMenu()
    {
        HideAll();
        menuUI.SetActive(true);
        GameManager.Instance.NewGame();
    }
    public void StartNewGame()
    {
        ShowGamePlay();
        GameManager.Instance.StartGame();
    }
    public void ShowGamePlay()
    {
        HideAll();
        hudUI.SetActive(true);
    }
    [SerializeField] private  TextMeshProUGUI currentTimeText;
    [SerializeField] private  TextMeshProUGUI currentScoreText;
    [SerializeField] private  TextMeshProUGUI bestTimeText;
    [SerializeField] private  TextMeshProUGUI bestScoreText;

    public void ShowGameOver() {
        GameplayStats oldStats = GameManager.Instance.GetCurrentGameplayStats();
        float elapsed = oldStats.elapsedTimeSeconds;   
        GameManager.Instance.GameOver();
        GameplayStats stats = GameManager.Instance.GetCurrentGameplayStats();
        bestTimeText.text = "Best Time: " + stats.bestSurvivalTimeSeconds;
        bestScoreText.text = "Best Score: " + stats.bestRunMaxScore;
        currentTimeText.text = "Your Time: " + elapsed.ToString("0.00") + "s";
        currentScoreText.text = "Your Score: " + stats.maxScoreThisRun;

        HideAll();
        gameOverUI.SetActive(true);
    }

    public void ShowPauseMenu()
    {
        HideAll();
        pauseUI.SetActive(true);
        GameManager.Instance.TogglePause();
    }

    public void Quit()
    {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}