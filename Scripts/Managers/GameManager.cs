// Konum: Assets/Scripts/Managers/GameManager.cs
//
// Hocam, oyun döngüsünü (skor, kazanma, kaybetme, yeniden başlatma) burada
// yönetiyorum. Skoru artıran objeler GameManager'ı tanımıyor, o olayları dinliyor.
// Kalıcı yüksek skor için derste gördüğümüz PlayerPrefs'i kullandım.

using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    // Ana menü de aynı anahtarı okuduğu için yazım hatasına karşı sabit yaptım.
    public const string HighScoreKey = "HighScore";

    [Header("Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text gameOverScoreText;
    [SerializeField] private TMP_Text winScoreText;

    [Header("Buttons")]
    [SerializeField] private Button gameOverRestartButton;
    [SerializeField] private Button winRestartButton;

    // İki değerli metinler için tek bir StringBuilder'ı tekrar kullanıyorum.
    private readonly StringBuilder resultBuilder = new StringBuilder(64);
    private int score;
    private bool isGameEnded;

    private void Awake()
    {
        // Önceki oyundan zaman durmuş kalmasın.
        Time.timeScale = 1f;
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
    }

    private void OnEnable()
    {
        GameEvents.OnEnemyKilled += AddScore;
        GameEvents.OnCrystalCollected += AddScore;
        GameEvents.OnOrbCollected += AddScore;
        GameEvents.OnPlayerDied += HandleGameOver;
        GameEvents.OnGameWon += HandleWin;
        gameOverRestartButton.onClick.AddListener(Restart);
        winRestartButton.onClick.AddListener(Restart);
    }

    private void OnDisable()
    {
        GameEvents.OnEnemyKilled -= AddScore;
        GameEvents.OnCrystalCollected -= AddScore;
        GameEvents.OnOrbCollected -= AddScore;
        GameEvents.OnPlayerDied -= HandleGameOver;
        GameEvents.OnGameWon -= HandleWin;
        gameOverRestartButton.onClick.RemoveListener(Restart);
        winRestartButton.onClick.RemoveListener(Restart);
    }

    private void Start() => GameEvents.RaiseScoreChanged(score);

    private void AddScore(int amount)
    {
        score += amount;
        GameEvents.RaiseScoreChanged(score);
    }

    private void HandleGameOver() => EndGame(gameOverPanel, gameOverScoreText);

    private void HandleWin() => EndGame(winPanel, winScoreText);

    // Oyun yalnızca bir kez bitebiliyor. Yüksek skoru kaydedip zamanı durduruyorum.
    private void EndGame(GameObject panel, TMP_Text resultText)
    {
        if (isGameEnded) return;
        isGameEnded = true;

        int highScore = Mathf.Max(score, PlayerPrefs.GetInt(HighScoreKey, 0));
        PlayerPrefs.SetInt(HighScoreKey, highScore);
        PlayerPrefs.Save();

        // Unity 6'da çok parametreli SetText çağrısı CS0121 (belirsiz çağrı)
        // hatası verdiği için SetText'in StringBuilder alan halini kullandım.
        resultBuilder.Clear();
        resultBuilder.Append("Score: ").Append(score)
            .Append("\nHigh Score: ").Append(highScore);
        resultText.SetText(resultBuilder);
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    // Aktif sahneyi baştan yüklüyorum.
    private void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
