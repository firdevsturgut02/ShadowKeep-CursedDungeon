// Konum: Assets/Scripts/Enemies/RangedEnemy.cs
//
// Hocam, okçu ve büyücünün ortak noktası uzaktan mermi atmak. Kod tekrarı
// olmasın diye havuz mantığını bu abstract ara sınıfta topladım:
// BaseEnemy -> RangedEnemy -> EmeraldArcher / CobaltWarlock.
// Ateş için oyuncudakiyle aynı ObjectPool + WeaponDataSO yapısını kullandım.

using UnityEngine;
using UnityEngine.Pool;

public abstract class RangedEnemy : BaseEnemy
{
    [SerializeField] private WeaponDataSO weaponData;
    [SerializeField] private Transform firePoint;

    private ObjectPool<Bullet> bulletPool;

    // Önce base.Awake() ile ortak hazırlığı yapıp sonra havuzu kuruyorum.
    protected override void Awake()
    {
        base.Awake();

        bulletPool = new ObjectPool<Bullet>(
            createFunc: CreateBullet,
            actionOnRelease: bullet => bullet.gameObject.SetActive(false),
            actionOnDestroy: bullet => Destroy(bullet.gameObject),
            defaultCapacity: weaponData.PoolDefaultCapacity,
            maxSize: weaponData.PoolMaxSize);
    }

    // Attack() burada yazılmıyor; her alt sınıf kendi saldırısını override ediyor.
    protected void Shoot()
    {
        // Dibimdeki oyuncuyu ıskalamamak için mermi gövde merkezinden çıkıyor.
        Vector3 origin = new Vector3(transform.position.x, firePoint.position.y, transform.position.z);
        bulletPool.Get().Launch(origin, firePoint.rotation, weaponData);
    }

    private Bullet CreateBullet()
    {
        Bullet bullet = Instantiate(weaponData.BulletPrefab).GetComponent<Bullet>();
        bullet.SetPool(bulletPool);
        bullet.gameObject.SetActive(false);
        return bullet;
    }
}
