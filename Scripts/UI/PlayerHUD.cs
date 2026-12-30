// Konum: Assets/Scripts/UI/PlayerHUD.cs
//
// Hocam, HUD hiçbir değeri Update içinde kontrol etmiyor; sadece olay gelince
// güncelleniyor. Metinlerde string birleştirme yerine TextMeshPro'nun SetText
// metodunu kullandım; iki değerli metinde StringBuilder'ı tekrar kullanarak
// gereksiz bellek (GC) üretimini azaltıyorum.

using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private Image healthFill;
    [SerializeField] private Image interactFill;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text crystalText;
    [SerializeField] private TMP_Text objectiveText;

    private readonly StringBuilder crystalBuilder = new StringBuilder(32);

    // Source Image boşsa fillAmount görsel olarak çalışmıyor. Bunu Inspector'a
    // bırakmayıp barları kodda hazırlıyorum, can barı kesin azalsın.
    private void Awake()
    {
        PrepareBar(healthFill);
        PrepareBar(interactFill);
        healthFill.fillAmount = 1f;
        interactFill.gameObject.SetActive(false);
        objectiveText.SetText("Collect 3 Soul Stones");
    }

    private static void PrepareBar(Image bar)
    {
        if (bar.sprite == null)
        {
            Texture2D texture = Texture2D.whiteTexture;
            bar.sprite = Sprite.Create(texture,
                new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        }

        bar.type = Image.Type.Filled;
        bar.fillMethod = Image.FillMethod.Horizontal;
        bar.fillOrigin = 0; // soldan sağa
    }

    // Açılışta aboneyim, kapanışta aboneliği bırakıyorum (static event kuralım).
    private void OnEnable()
    {
        GameEvents.OnPlayerHealthChanged += UpdateHealth;
        GameEvents.OnInteractProgress += UpdateInteract;
        GameEvents.OnScoreChanged += UpdateScore;
        GameEvents.OnCrystalProgressChanged += UpdateCrystals;
        GameEvents.OnLaserDoorChanged += UpdateDoor;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerHealthChanged -= UpdateHealth;
        GameEvents.OnInteractProgress -= UpdateInteract;
        GameEvents.OnScoreChanged -= UpdateScore;
        GameEvents.OnCrystalProgressChanged -= UpdateCrystals;
        GameEvents.OnLaserDoorChanged -= UpdateDoor;
    }

    // fillAmount 0-1 arası değer istediği için canı maksimuma bölüyorum.
    private void UpdateHealth(float current, float max) => healthFill.fillAmount = current / max;

    // E basılı tutulurken dolan etkileşim çubuğu.
    private void UpdateInteract(float progress)
    {
        interactFill.fillAmount = progress;
        interactFill.gameObject.SetActive(progress > 0f);
    }

    private readonly StringBuilder scoreBuilder = new StringBuilder(32);

    private void UpdateScore(int score)
    {
        scoreBuilder.Clear();
        scoreBuilder.Append("Score: ").Append(score);
        scoreText.SetText(scoreBuilder);
    }

    private void UpdateDoor(bool isOpen)
    {
        if (isOpen) objectiveText.SetText("The seal is broken. Enter the portal!");
    }

    // Aynı StringBuilder'ı temizleyip yeniden dolduruyorum.
    private void UpdateCrystals(int collected, int required)
    {
        crystalBuilder.Clear();
        crystalBuilder.Append("Soul Stones: ").Append(collected).Append('/').Append(required);
        crystalText.SetText(crystalBuilder);

        if (collected >= required)
            objectiveText.SetText("Activate the altar by the north gate (hold E)");
    }
}
