// Konum: Assets/Scripts/Managers/LaserDoor.cs
//
// Hocam, bu script kapı sunağında duruyor ve IInteractable uyguluyor. 3 Ruh Taşı
// toplanınca (GameEvents'ten öğreniyor) E basılı tutularak mühür kaldırılıyor.
// Bariyerde NavMeshObstacle (Carve) olduğu için kapalıyken NavMesh'te delik var,
// kalkınca yol geri geliyor; oyun sırasında yeniden Bake gerekmiyor.

using UnityEngine;

public class LaserDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject laserBarrier;

    private bool hasAllStones;
    private bool isOpen;

    // Taşlar tamamlanmadan veya kapı zaten açıkken etkileşim yok.
    public bool CanInteract => hasAllStones && !isOpen;

    private void OnEnable() => GameEvents.OnCrystalProgressChanged += HandleProgress;

    private void OnDisable() => GameEvents.OnCrystalProgressChanged -= HandleProgress;

    private void HandleProgress(int collected, int required) => hasAllStones = collected >= required;

    // Objeyi kapatınca görüntü, collider ve NavMeshObstacle birlikte devre dışı kalıyor.
    public void Interact()
    {
        if (!CanInteract) return;

        isOpen = true;
        laserBarrier.SetActive(false);
        GameEvents.RaiseLaserDoorChanged(true);
    }
}
