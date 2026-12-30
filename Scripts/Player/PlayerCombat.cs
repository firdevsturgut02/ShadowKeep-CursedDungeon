// Konum: Assets/Scripts/Player/PlayerCombat.cs
//
// Hocam, her atışta Instantiate/Destroy yapmak Garbage Collector'ı yorup
// takılmaya yol açtığı için UnityEngine.Pool içindeki ObjectPool'u kullandım.
// Mermiler bir kez üretiliyor, işi bitince kapatılıp tekrar kullanılıyor.
// Silah değerlerini de koddan değil WeaponDataSO asset'inden okuyorum.

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;

public class PlayerCombat : MonoBehaviour
{
    // Ateş tuşu Space. Yeni alan adı, eski fare atamasının yerine geçmesini sağlıyor.
    [SerializeField] private InputAction attackAction =
        new InputAction("Attack", InputActionType.Button, "<Keyboard>/space");
    [SerializeField] private WeaponDataSO weaponData;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float startDelay = 0.3f;

    private ObjectPool<Bullet> bulletPool;
    private float nextFireTime;
    private bool isTriggerHeld;

    // Havuzu kuruyorum: nasıl üretilecek, iade edilince ve taşınca ne olacak.
    private void Awake()
    {
        bulletPool = new ObjectPool<Bullet>(
            createFunc: CreateBullet,
            actionOnRelease: bullet => bullet.gameObject.SetActive(false),
            actionOnDestroy: bullet => Destroy(bullet.gameObject),
            defaultCapacity: weaponData.PoolDefaultCapacity,
            maxSize: weaponData.PoolMaxSize);
    }

    // Sahne açılır açılmaz ateş edilmesin diye kısa bir bekleme.
    private void Start() => nextFireTime = Time.time + startDelay;

    private void OnEnable()
    {
        isTriggerHeld = false;
        attackAction.Enable();
        GameEvents.OnPlayerDied += StopCombat;
        GameEvents.OnGameWon += StopCombat;
    }

    private void OnDisable()
    {
        attackAction.Disable();
        GameEvents.OnPlayerDied -= StopCombat;
        GameEvents.OnGameWon -= StopCombat;
    }

    // Ateş sadece sahne içinde YENİ bir basışla başlıyor; önceden basılı
    // kalmış bir tuş sayılmıyor.
    private void Update()
    {
        if (attackAction.WasPressedThisFrame()) isTriggerHeld = true;
        if (!attackAction.IsPressed()) isTriggerHeld = false;

        if (!isTriggerHeld || Time.time < nextFireTime) return;

        nextFireTime = Time.time + weaponData.FireInterval;
        Fire();
    }

    private void Fire()
    {
        Bullet bullet = bulletPool.Get();
        // Mermiyi gövdenin merkezinden (namlu yüksekliğinde) başlatıyorum; dibimdeki
        // düşmanın collider'ının içinden Raycast başlayıp onu ıskalamasın diye.
        Vector3 origin = new Vector3(transform.position.x, firePoint.position.y, transform.position.z);
        bullet.Launch(origin, firePoint.rotation, weaponData);
        GameEvents.RaisePlayerFired();
    }

    // Havuzda boş mermi kalmadığında yeni mermiyi bu metot üretiyor.
    private Bullet CreateBullet()
    {
        Bullet bullet = Instantiate(weaponData.BulletPrefab).GetComponent<Bullet>();
        bullet.SetPool(bulletPool);
        bullet.gameObject.SetActive(false);
        return bullet;
    }

    private void StopCombat() => enabled = false;
}
