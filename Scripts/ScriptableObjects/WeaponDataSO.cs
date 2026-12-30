// Konum: Assets/Scripts/ScriptableObjects/WeaponDataSO.cs
//
// Hocam, silah değerlerini de düşman verisiyle aynı mantıkla ScriptableObject
// yaptım. Oyuncu ve düşman aynı silah scriptini farklı asset'lerle kullanabiliyor;
// yeni silah eklemek için kod yazmam gerekmiyor, yeni bir asset yeterli.
// Mermi havuzunun (ObjectPool) boyutlarını da buraya koydum, çünkü hızlı ateş
// eden bir silahın yavaş olandan daha büyük havuza ihtiyacı var.

using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Cyber Vault/Weapon Data")]
public class WeaponDataSO : ScriptableObject
{
    [Header("Silah")]
    [SerializeField] private string weaponName = "Pulse Pistol";
    [SerializeField, Min(0f)] private float damage = 25f;
    [SerializeField, Min(0.1f)] private float fireRate = 4f; // saniyedeki atış sayısı

    [Header("Mermi")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField, Min(0f)] private float bulletSpeed = 20f;
    [SerializeField, Min(0.1f)] private float bulletLifetime = 2f;

    [Header("Object Pool")]
    [SerializeField, Min(1)] private int poolDefaultCapacity = 20;
    [SerializeField, Min(1)] private int poolMaxSize = 50;

    public string WeaponName => weaponName;
    public float Damage => damage;
    public GameObject BulletPrefab => bulletPrefab;
    public float BulletSpeed => bulletSpeed;
    public float BulletLifetime => bulletLifetime;
    public int PoolDefaultCapacity => poolDefaultCapacity;
    public int PoolMaxSize => poolMaxSize;

    // İki atış arasındaki bekleme süresini atış hızından hesaplıyorum.
    // Aynı bilgiyi iki ayrı alanda tutup tutarsızlık yaratmak istemedim.
    public float FireInterval => 1f / fireRate;

    // Havuzun üst sınırı başlangıç kapasitesinden küçük olmasın diye kontrol.
    private void OnValidate()
    {
        poolMaxSize = Mathf.Max(poolMaxSize, poolDefaultCapacity);
    }
}
