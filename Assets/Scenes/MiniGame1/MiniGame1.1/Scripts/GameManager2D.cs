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
    public bool isGameOver;

    private float score;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    private void Update()
    {
        if (isGameOver)
        {
            if (GetRestartPressed())
                RestartGame();
            return;
        }

        score += Time.deltaTime * scoreMultiplier;
        if (scoreText != null)
            scoreText.text = Mathf.FloorToInt(score).ToString();
    }

    private bool GetRestartPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null && kb.rKey.wasPressedThisFrame) return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.R)) return true;
#endif
        return false;
    }

    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}