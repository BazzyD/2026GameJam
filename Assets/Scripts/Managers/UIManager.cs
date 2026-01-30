using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    
    //public PlayerHealthBarBehaviour playerHealthBar;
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
    public void ShowGameOver() {
        GameplayStats stats = GameManager.Instance.GetCurrentGameplayStats();
        HideAll();
        gameOverUI.SetActive(true);
        
        GameManager.Instance.GameOver();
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