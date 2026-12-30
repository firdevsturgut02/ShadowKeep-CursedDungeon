// Konum: Assets/Scripts/Managers/ExitPortal.cs
//
// Hocam, çıkış kapısı toplanan kristalleri olayları dinleyerek sayıyor;
// kristallerin hiçbirine doğrudan referans tutmuyor.

using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ExitPortal : MonoBehaviour
{
    [SerializeField, Min(1)] private int requiredCrystals = 3;

    private int collectedCrystals;
    private bool isUsed;

    private void OnEnable() => GameEvents.OnCrystalCollected += HandleCrystalCollected;

    private void OnDisable() => GameEvents.OnCrystalCollected -= HandleCrystalCollected;

    // HUD OnEnable'da abone olduğu için başlangıç değerini Start'ta yayınlıyorum.
    private void Start()
    {
        GameEvents.RaiseCrystalProgressChanged(collectedCrystals, requiredCrystals);
    }

    private void HandleCrystalCollected(int scoreValue)
    {
        collectedCrystals++;
        GameEvents.RaiseCrystalProgressChanged(collectedCrystals, requiredCrystals);
    }

    // Yeterli kristal yoksa portal hiçbir şey yapmıyor.
    private void OnTriggerEnter(Collider other)
    {
        if (isUsed || !other.CompareTag("Player")) return;
        if (collectedCrystals < requiredCrystals) return;

        isUsed = true;
        GameEvents.RaiseGameWon();
    }
}
