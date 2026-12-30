// Konum: Assets/Scripts/Events/GameEvents.cs
//
// Hocam, spagetti koddan kaçınmak için sistemler arası haberleşmeyi derste
// öğrendiğimiz C# Action delegeleriyle kurdum (Observer deseni).
// Örneğin oyuncu hasar aldığında Player scripti UI'ı tanımıyor, sadece
// "canım değişti" diye yayın yapıyor; ilgilenen kim varsa dinliyor.
// Can barını her karede Update içinde kontrol etmek yerine yalnızca
// değer değiştiğinde güncellediğim için performans açısından da daha iyi.
//
// ÖNEMLİ KURALIM: Static event'ler sahne değişse bile silinmez. Bu yüzden her
// dinleyici OnEnable'da abone oluyor (+=), OnDisable'da aboneliği bırakıyor (-=).
// Aksi halde yok edilmiş objeler çağrılır ve hata / bellek sızıntısı oluşur.

using System;

public static class GameEvents
{
    // "event" anahtar kelimesi sayesinde dışarıdaki sınıflar sadece += ve -=
    // yapabiliyor; olayı tetikleyemiyor veya listeyi sıfırlayamıyor.

    public static event Action<float, float> OnPlayerHealthChanged; // (mevcut, maksimum)
    public static event Action OnPlayerDied;
    public static event Action OnPlayerDetected;
    public static event Action<int> OnEnemyKilled;          // kazanılan puan
    public static event Action<int> OnScoreChanged;         // toplam puan
    public static event Action<float> OnInteractProgress;   // 0 ile 1 arası
    public static event Action<bool> OnLaserDoorChanged;    // true = kapı açık
    public static event Action OnGameWon;
    public static event Action OnPlayerFired;
    public static event Action OnEnemyArrowFired;
    public static event Action OnSpellCast;
    public static event Action<int> OnOrbCollected;                   // altın kürenin puanı
    public static event Action<int> OnCrystalCollected;               // kristalin puanı
    public static event Action<int, int> OnCrystalProgressChanged;    // (toplanan, gereken)

    // Tetikleme metotları: Olaylar sadece bu sınıfın içinden çağrılabildiği için
    // yayın yapmak isteyen scriptler bu metotları kullanıyor.
    // "?.Invoke" ise hiç abone yokken NullReferenceException almamı engelliyor.

    public static void RaisePlayerHealthChanged(float current, float max) =>
        OnPlayerHealthChanged?.Invoke(current, max);

    public static void RaisePlayerDied() => OnPlayerDied?.Invoke();

    public static void RaisePlayerDetected() => OnPlayerDetected?.Invoke();

    public static void RaiseEnemyKilled(int scoreValue) => OnEnemyKilled?.Invoke(scoreValue);

    public static void RaiseScoreChanged(int totalScore) => OnScoreChanged?.Invoke(totalScore);

    public static void RaiseInteractProgress(float progress) => OnInteractProgress?.Invoke(progress);

    public static void RaiseLaserDoorChanged(bool isOpen) => OnLaserDoorChanged?.Invoke(isOpen);

    public static void RaiseGameWon() => OnGameWon?.Invoke();

    public static void RaisePlayerFired() => OnPlayerFired?.Invoke();

    public static void RaiseEnemyArrowFired() => OnEnemyArrowFired?.Invoke();

    public static void RaiseSpellCast() => OnSpellCast?.Invoke();

    public static void RaiseOrbCollected(int scoreValue) => OnOrbCollected?.Invoke(scoreValue);

    public static void RaiseCrystalCollected(int scoreValue) => OnCrystalCollected?.Invoke(scoreValue);

    public static void RaiseCrystalProgressChanged(int collected, int required) =>
        OnCrystalProgressChanged?.Invoke(collected, required);
}
