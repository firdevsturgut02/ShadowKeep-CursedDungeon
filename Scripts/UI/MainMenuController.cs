// Konum: Assets/Scripts/UI/MainMenuController.cs
//
// Hocam, ana menü iki butonu yönetiyor ve PlayerPrefs'ten okuduğu
// yüksek skoru gösteriyor.

using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private string gameSceneName = "GameScene";

    private void OnEnable()
    {
        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    private void OnDisable()
    {
        startButton.onClick.RemoveListener(StartGame);
        quitButton.onClick.RemoveListener(QuitGame);
    }

    // Menü açılırken kayıtlı skoru bir kez okuyorum.
    private void Start()
    {
        StringBuilder builder = new StringBuilder("High Score: ", 32);
        builder.Append(PlayerPrefs.GetInt(GameManager.HighScoreKey, 0));
        highScoreText.SetText(builder);
    }

    private void StartGame() => SceneManager.LoadScene(gameSceneName);

    // Application.Quit editörde çalışmadığı için editörde Play modunu durduruyorum.
    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
