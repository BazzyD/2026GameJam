using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    
    //public PlayerHealthBarBehaviour playerHealthBar;
    public GameObject menuUI;
    public GameObject hudUI;
    public GameObject pauseUI;
    public GameObject gameOverUI;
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
        GameManager.Instance.TogglePause();
    }
    public void ShowGameOver() {
        HideAll();
        gameOverUI.SetActive(true);
        // GameManager.Instance.SetState(GameManager.GameState.GameOver);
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
