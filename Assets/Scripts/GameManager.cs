using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private PlayerController playerController;

    [Header("UI Panels")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Start UI")]
    [SerializeField] private Text startStatsText;

    [Header("HUD UI")]
    [SerializeField] private Text distanceText;
    [SerializeField] private Text coinsText;
    [SerializeField] private GameObject multiplierBadge;
    [SerializeField] private GameObject powerUpBarRoot;
    [SerializeField] private Text powerUpLabel;
    [SerializeField] private Image powerUpFill;

    [Header("Game Over UI")]
    [SerializeField] private GameObject newRecordBadge;
    [SerializeField] private Text finalScoreText;

    [Header("Settings UI")]
    [SerializeField] private Text soundButtonText;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Text sensitivityValueText;

    public bool IsPlaying { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsGameOver { get; private set; }
    public Transform PlayerTransform => playerTransform;

    public bool IsMagnetActive => magnetTimer > 0f;
    public bool IsShieldActive => shieldTimer > 0f;
    public bool IsMultiplierActive => multiplierTimer > 0f;

    private float startZ;
    private float accumulatedDistance;
    private float lastZ;
    private int distanceScore;
    private int coinsCollected;

    private int highScore;
    private int totalCoins;

    private float magnetTimer;
    private float shieldTimer;
    private float multiplierTimer;
    private const float PowerUpDuration = 8f;

    private bool openedSettingsFromPause;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Time.timeScale = 1f;

        highScore = PlayerPrefs.GetInt("Metro_HighScore", 0);
        totalCoins = PlayerPrefs.GetInt("Metro_TotalCoins", 0);
    }

    private void Start()
    {
        if (playerTransform != null)
        {
            startZ = playerTransform.position.z;
            lastZ = startZ;
        }

        IsPlaying = false;
        IsPaused = false;
        IsGameOver = false;

        ShowOnlyPanel(startPanel);
        UpdateStartStats();
        UpdateSettingsUI();
        UpdateHUD();
    }

    private void Update()
    {
        if (!IsPlaying || IsPaused || playerTransform == null) return;

        float deltaZ = Mathf.Max(0f, playerTransform.position.z - lastZ);
        lastZ = playerTransform.position.z;
        float mult = IsMultiplierActive ? 2f : 1f;
        accumulatedDistance += deltaZ * mult;
        distanceScore = Mathf.FloorToInt(accumulatedDistance);

        UpdatePowerUpTimers();
        UpdateHUD();
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        IsPlaying = true;
        IsPaused = false;
        IsGameOver = false;

        ShowOnlyPanel(hudPanel);
        UpdateHUD();
    }

    public void PauseGame()
    {
        if (!IsPlaying || IsGameOver) return;

        IsPaused = true;
        Time.timeScale = 0f;
        ShowOnlyPanel(pausePanel);
    }

    public void ResumeGame()
    {
        if (!IsPlaying || IsGameOver) return;

        IsPaused = false;
        Time.timeScale = 1f;
        ShowOnlyPanel(hudPanel);
    }

    public void OpenSettings(bool fromPause)
    {
        openedSettingsFromPause = fromPause;
        UpdateSettingsUI();
        ShowOnlyPanel(settingsPanel);
    }

    public void CloseSettings()
    {
        if (openedSettingsFromPause && IsPlaying)
            ShowOnlyPanel(pausePanel);
        else
            ShowOnlyPanel(startPanel);
    }

    public void ToggleSound()
    {
        if (AudioManager.Instance == null) return;
        AudioManager.Instance.SetSoundEnabled(!AudioManager.Instance.SoundEnabled);
        UpdateSettingsUI();
    }

    public void OnSensitivityChanged(float value)
    {
        PlayerPrefs.SetFloat("Metro_SwipeSensitivity", value);
        PlayerPrefs.Save();
        if (playerController != null)
            playerController.SetSwipeSensitivity(value);

        UpdateSensitivityLabel(value);
    }

    public void ResetHighScore()
    {
        highScore = 0;
        totalCoins = 0;
        PlayerPrefs.SetInt("Metro_HighScore", 0);
        PlayerPrefs.SetInt("Metro_TotalCoins", 0);
        PlayerPrefs.Save();
        UpdateStartStats();
    }

    public void AddCoin()
    {
        coinsCollected++;
        UpdateHUD();
    }

    public void ActivatePowerUp(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.Magnet:
                magnetTimer = PowerUpDuration;
                break;
            case PowerUpType.Shield:
                shieldTimer = PowerUpDuration + 2f;
                break;
            case PowerUpType.Multiplier:
                multiplierTimer = PowerUpDuration;
                break;
        }
        UpdateHUD();
    }

    public bool TryConsumeShield()
    {
        if (shieldTimer > 0f)
        {
            shieldTimer = 0f;
            UpdateHUD();
            return true;
        }
        return false;
    }

    public void TriggerGameOver()
    {
        if (IsGameOver) return;

        Time.timeScale = 1f;
        IsPlaying = false;
        IsPaused = false;
        IsGameOver = true;

        bool isNewRecord = distanceScore > highScore;
        if (isNewRecord)
        {
            highScore = distanceScore;
            PlayerPrefs.SetInt("Metro_HighScore", highScore);
        }

        totalCoins += coinsCollected;
        PlayerPrefs.SetInt("Metro_TotalCoins", totalCoins);
        PlayerPrefs.Save();

        ShowOnlyPanel(gameOverPanel);

        if (newRecordBadge != null)
            newRecordBadge.SetActive(isNewRecord);

        if (finalScoreText != null)
            finalScoreText.text = $"Distancia: {distanceScore} m\nMonedas: {coinsCollected}\nMejor Récord: {highScore} m";
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdatePowerUpTimers()
    {
        if (magnetTimer > 0f) magnetTimer = Mathf.Max(0f, magnetTimer - Time.deltaTime);
        if (shieldTimer > 0f) shieldTimer = Mathf.Max(0f, shieldTimer - Time.deltaTime);
        if (multiplierTimer > 0f) multiplierTimer = Mathf.Max(0f, multiplierTimer - Time.deltaTime);
    }

    private void ShowOnlyPanel(GameObject target)
    {
        if (startPanel != null) startPanel.SetActive(target == startPanel);
        if (hudPanel != null) hudPanel.SetActive(target == hudPanel);
        if (pausePanel != null) pausePanel.SetActive(target == pausePanel);
        if (settingsPanel != null) settingsPanel.SetActive(target == settingsPanel);
        if (gameOverPanel != null) gameOverPanel.SetActive(target == gameOverPanel);
    }

    private void UpdateStartStats()
    {
        if (startStatsText != null)
            startStatsText.text = $"Récord: {highScore} m   |   Monedas: {totalCoins}";
    }

    private void UpdateSettingsUI()
    {
        if (soundButtonText != null && AudioManager.Instance != null)
            soundButtonText.text = AudioManager.Instance.SoundEnabled ? "Sonido: ACTIVADO" : "Sonido: DESACTIVADO";

        float sens = PlayerPrefs.GetFloat("Metro_SwipeSensitivity", 50f);
        if (sensitivitySlider != null)
            sensitivitySlider.SetValueWithoutNotify(sens);

        UpdateSensitivityLabel(sens);
    }

    private void UpdateSensitivityLabel(float value)
    {
        if (sensitivityValueText == null) return;
        string level = value <= 38f ? "Alta" : (value <= 65f ? "Normal" : "Baja");
        sensitivityValueText.text = $"Sensibilidad Swipe: {level} ({Mathf.RoundToInt(value)} px)";
    }

    private void UpdateHUD()
    {
        if (distanceText != null)
            distanceText.text = $"{distanceScore} m";

        if (coinsText != null)
            coinsText.text = $"{coinsCollected}";

        if (multiplierBadge != null)
            multiplierBadge.SetActive(IsMultiplierActive);

        if (powerUpBarRoot != null)
        {
            float activeTimer = 0f;
            float maxDur = PowerUpDuration;
            string label = "";
            Color barColor = Color.cyan;

            if (IsMagnetActive)
            {
                activeTimer = magnetTimer;
                label = "IMÁN";
                barColor = new Color(0.25f, 0.7f, 1f);
            }
            else if (IsMultiplierActive)
            {
                activeTimer = multiplierTimer;
                label = "DOBLE x2";
                barColor = new Color(0.25f, 0.9f, 0.45f);
            }
            else if (IsShieldActive)
            {
                activeTimer = shieldTimer;
                maxDur = PowerUpDuration + 2f;
                label = "ESCUDO";
                barColor = new Color(0.2f, 0.95f, 0.95f);
            }

            powerUpBarRoot.SetActive(activeTimer > 0f);
            if (activeTimer > 0f)
            {
                if (powerUpLabel != null) powerUpLabel.text = $"{label} {activeTimer:0.0}s";
                if (powerUpFill != null)
                {
                    powerUpFill.fillAmount = Mathf.Clamp01(activeTimer / maxDur);
                    powerUpFill.color = barColor;
                }
            }
        }
    }
}
