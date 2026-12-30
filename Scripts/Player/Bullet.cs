// Konum: Assets/Scripts/Player/Bullet.cs
//
// Hocam, hızlı mermiler trigger collider ile ince duvarların içinden geçebildiği
// için (tunneling) her karede gideceği mesafe kadar Raycast atıyorum.
// Mermi neye çarptığını bilmiyor, sadece IDamageable arıyor.

using UnityEngine;
using UnityEngine.Pool;

// Aynı objeye yanlışlıkla ikinci bir Bullet eklenmesini engelliyorum;
// ikinci kopyaya havuz atanmadığı için NullReferenceException verirdi.
[DisallowMultipleComponent]
public class Bullet : MonoBehaviour
{
    [SerializeField] private LayerMask hitMask;

    private IObjectPool<Bullet> pool;
    private float speed;
    private float damage;
    private float despawnTime;

    // Merminin işi bitince hangi havuza döneceğini bir kez öğretiyorum.
    public void SetPool(IObjectPool<Bullet> ownerPool) => pool = ownerPool;

    // Havuzdan çıkan mermi eski değerlerini taşımasın diye her şeyi baştan ayarlıyorum.
    // Önce konumlandırıp sonra aktif ediyorum ki eski yerinde bir an görünmesin.
    public void Launch(Vector3 position, Quaternion rotation, WeaponDataSO data)
    {
        transform.SetPositionAndRotation(position, rotation);
        speed = data.BulletSpeed;
        damage = data.Damage;
        despawnTime = Time.time + data.BulletLifetime;
        gameObject.SetActive(true);
    }

    // Start, ilk Update'ten önce bir kez çalışıyor. Havuzu olmayan bir Bullet
    // (sahnede elle bırakılmış obje gibi) varsa uyarı verip kapatıyorum.
    // Kontrolü Update'e koymadım, çünkü her karede tekrarlanmasına gerek yok.
    private void Start()
    {
        if (pool != null) return;

        Debug.LogWarning($"Bullet '{name}' was not created by a pool. Disabling it.", this);
        enabled = false;
    }

    // virtual: özel mermiler (ör. buz büyüsü) çarpma etkisini genişletebiliyor.
    protected virtual void OnHit(Collider hit)
    {
        hit.GetComponentInParent<IDamageable>()?.TakeDamage(damage);
    }

    private void Update()
    {
        float step = speed * Time.deltaTime;

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit,
                step, hitMask, QueryTriggerInteraction.Ignore))
        {
            OnHit(hit.collider);
            pool.Release(this);
            return; // Aynı mermi havuza iki kez iade edilmesin.
        }

        transform.position += transform.forward * step;

        if (Time.time >= despawnTime)
            pool.Release(this);
    }
}
