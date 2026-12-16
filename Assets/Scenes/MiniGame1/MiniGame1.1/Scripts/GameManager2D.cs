using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameManager2D : MonoBehaviour
{
    public static GameManager2D Instance;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;

    [Header("Settings")]
    public float scoreMultiplier = 10f;

    [HideInInspector]
    public bool isGameStarted;
    [HideInInspector]
    public bool isGameOver;

    private float score;
    private float gameOverTime;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        Time.timeScale = 1f;
        isGameStarted = false;
        isGameOver = false;
        score = 0f;

        if (scoreText != null) scoreText.text = "0";
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        if (!isGameStarted)
            return;

        if (isGameOver)
        {
            if (Time.unscaledTime - gameOverTime > 0.25f && GetRestartPressed())
                RestartGame();
            return;
        }

        score += Time.deltaTime * scoreMultiplier;
        if (scoreText != null)
            scoreText.text = Mathf.FloorToInt(score).ToString();
    }

    public void StartGame()
    {
        isGameStarted = true;
    }

    private bool GetRestartPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && (kb.rKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)) return true;
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame) return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetMouseButtonDown(0)) return true;
#endif
        return false;
    }

    public void GameOver()
    {
        isGameOver = true;
        gameOverTime = Time.unscaledTime;
        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}