// Konum: Assets/Scripts/Player/PlayerHealth.cs
//
// Hocam, oyuncunun canını IDamageable interface'i ile yönetiyorum.
// Bu script UI'ı hiç tanımıyor; can değişince sadece GameEvents üzerinden
// yayın yapıyor, can barı da bunu dinleyip fillAmount'u güncelleyecek.

using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1f)] private float maxHealth = 100f;

    private float currentHealth;

    public bool IsDead { get; private set; }

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    // Awake/OnEnable yerine Start'ta yayınlıyorum; böylece UI scriptleri
    // OnEnable'da abone olmuş oluyor ve ilk can değerini kaçırmıyor.
    private void Start()
    {
        GameEvents.RaisePlayerHealthChanged(currentHealth, maxHealth);
    }

    // Ölüyken veya geçersiz hasarda hiçbir şey yapmıyorum (guard clause).
    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        currentHealth = Mathf.Max(currentHealth - amount, 0f);
        GameEvents.RaisePlayerHealthChanged(currentHealth, maxHealth);

        if (currentHealth <= 0f) Die();
    }

    // Ölüm olayı yalnızca bir kez yayınlanıyor.
    private void Die()
    {
        IsDead = true;
        GameEvents.RaisePlayerDied();
    }

    // Düşmanlar hazır olmadan test edebilmek için Inspector menüsüne ekledim.
    [ContextMenu("Test: Take 25 Damage")]
    private void TestDamage() => TakeDamage(25f);
}
