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

    private int score=0;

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
        ShowMainMenu();
    }
    private void Start()
    {
        SubscribeToModeEvents();
    }
    private void SubscribeToModeEvents()
    {
        GameManager.OnBadHit += BadHit;
        GameManager.OnGoodHit += GoodHit;
    }
    private void BadHit()
    {
        score -= 10;
        if(score < 0){ 
            score = 0;
            scoreText.text = score.ToString();
            ShowGameOver();
            return;
        }
        scoreText.text = score.ToString();
    }
    private void GoodHit()
    {
        score += 6;
        scoreText.text = score.ToString();
    }
    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            if (GameManager.Instance.State == GameState.Playing) {
                ShowPauseMenu();
            }
            else if (GameManager.Instance.State == GameState.Paused) {
                ShowGamePlay();
            }
        }
    }

    void HideAll() {
        menuUI.SetActive(false);
        hudUI.SetActive(false);
        pauseUI.SetActive(false);
        gameOverUI.SetActive(false);
    }


    public void ShowMainMenu()
    {
        HideAll();
        menuUI.SetActive(true);
    }

    public void ShowGamePlay()
    {
        HideAll();
        hudUI.SetActive(true);
        GameManager.Instance.StartGame();
    }
    public void ShowGameOver() {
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