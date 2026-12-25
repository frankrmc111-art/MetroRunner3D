using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Transform playerTransform;

    [Header("UI Panels")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("UI Texts")]
    [SerializeField] private Text distanceText;
    [SerializeField] private Text coinsText;
    [SerializeField] private Text finalScoreText;

    public bool IsPlaying { get; private set; }
    public bool IsGameOver { get; private set; }

    private float startZ;
    private int distanceScore;
    private int coinsCollected;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (playerTransform != null)
            startZ = playerTransform.position.z;

        IsPlaying = false;
        IsGameOver = false;

        if (startPanel != null) startPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        UpdateHUD();
    }

    private void Update()
    {
        if (!IsPlaying || playerTransform == null) return;

        distanceScore = Mathf.Max(0, Mathf.FloorToInt(playerTransform.position.z - startZ));
        UpdateHUD();
    }

    public void StartGame()
    {
        IsPlaying = true;
        IsGameOver = false;

        if (startPanel != null) startPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    public void AddCoin()
    {
        coinsCollected++;
        UpdateHUD();
    }

    public void TriggerGameOver()
    {
        if (IsGameOver) return;

        IsPlaying = false;
        IsGameOver = true;

        if (hudPanel != null) hudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (finalScoreText != null)
            finalScoreText.text = $"Distancia: {distanceScore} m\nMonedas: {coinsCollected}";
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateHUD()
    {
        if (distanceText != null)
            distanceText.text = $"{distanceScore} m";

        if (coinsText != null)
            coinsText.text = $"Monedas: {coinsCollected}";
    }
}
