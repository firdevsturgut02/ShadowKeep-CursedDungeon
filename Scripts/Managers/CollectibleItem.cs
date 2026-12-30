// Konum: Assets/Scripts/Managers/CollectibleItem.cs
//
// Hocam, aynı script hem küçük altın küreleri hem de büyük Ruh Taşlarını
// yönetiyor. Toplanan obje skoru ya da UI'ı tanımıyor. Oyuncu değince sadece
// GameEvents üzerinden "toplandım" diye yayın yapıp kendini yok ediyor.

using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CollectibleItem : MonoBehaviour
{
    [SerializeField, Min(0)] private int scoreValue = 50;
    [SerializeField] private bool isSoulStone = true; // küçük kürelerde kapalı
    [SerializeField] private float rotationSpeed = 90f;

    private bool isCollected;

    // Update'te sadece hafif bir döndürme var. deltaTime ile FPS'ten bağımsız.
    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f, Space.World);
    }

    // Collider "Is Trigger" olduğu için fiziksel çarpışma yerine temas algılanıyor.
    // isCollected ile aynı kristalin iki kez sayılmasını engelliyorum.
    private void OnTriggerEnter(Collider other)
    {
        if (isCollected || !other.CompareTag("Player")) return;

        isCollected = true;

        // Ruh Taşı hem skoru hem kapı sayacını, altın küre sadece skoru artırıyor.
        if (isSoulStone)
            GameEvents.RaiseCrystalCollected(scoreValue);
        else
            GameEvents.RaiseOrbCollected(scoreValue);

        Destroy(gameObject);
    }
}
