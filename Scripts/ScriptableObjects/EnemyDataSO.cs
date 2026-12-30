// Konum: Assets/Scripts/ScriptableObjects/EnemyDataSO.cs
//
// Hocam, düşman istatistiklerini MonoBehaviour içine gömmek yerine
// ScriptableObject olarak tasarladım. Bunun üç sebebi var:
// 1) Bellek: Sahnede 10 düşman olsa da hepsi aynı asset'e referans veriyor,
//    veriler 10 kez kopyalanmıyor.
// 2) Tek sorumluluk: Veri burada duruyor, davranış BaseEnemy tarafında.
// 3) Denge ayarı: Koda dokunmadan Inspector'dan farklı düşman tipleri üretebiliyorum.
//
// Not: Can gibi oyun sırasında değişen değerleri burada TUTMUYORUM, çünkü asset
// ortak; bir düşmanın canı azalsa hepsininki azalırdı. Burada sadece sabit veri var.

using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "Cyber Vault/Enemy Data")]
public class EnemyDataSO : ScriptableObject
{
    [Header("Genel")]
    [SerializeField] private string enemyName = "Guard";
    [SerializeField, Min(1f)] private float maxHealth = 100f;
    [SerializeField, Min(0)] private int scoreValue = 100;

    [Header("Hareket (NavMeshAgent)")]
    [SerializeField, Min(0f)] private float patrolSpeed = 2f;
    [SerializeField, Min(0f)] private float chaseSpeed = 4.5f;
    [SerializeField, Min(0f)] private float waypointWaitTime = 1.5f;
    [SerializeField, Min(0f)] private float searchDuration = 4f;

    // Muhafızın devriye merkezinden en fazla ne kadar uzaklaşabileceği.
    [SerializeField, Min(1f)] private float leashRadius = 14f;

    [Header("Görüş (OverlapSphere + Raycast)")]
    [SerializeField, Min(0f)] private float viewRadius = 10f;
    [SerializeField, Range(0f, 360f)] private float viewAngle = 90f;
    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask obstacleMask;

    [Header("Saldırı")]
    [SerializeField, Min(0f)] private float attackRange = 7f;
    [SerializeField, Min(0.1f)] private float attackCooldown = 1f;

    // Kapsülleme (Encapsulation): Alanlar private, dışarıya sadece "get" açık.
    // Böylece başka bir script oyun sırasında asset'i yanlışlıkla değiştiremiyor.
    public string EnemyName => enemyName;
    public float MaxHealth => maxHealth;
    public int ScoreValue => scoreValue;
    public float PatrolSpeed => patrolSpeed;
    public float ChaseSpeed => chaseSpeed;
    public float WaypointWaitTime => waypointWaitTime;
    public float SearchDuration => searchDuration;
    public float LeashRadius => leashRadius;
    public float ViewRadius => viewRadius;
    public float ViewAngle => viewAngle;
    public LayerMask TargetMask => targetMask;
    public LayerMask ObstacleMask => obstacleMask;
    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;

    // Inspector'da bir değer değiştiğinde Unity bu metodu editörde çağırıyor.
    // Mantıksız ayarları (kovalama hızı devriyeden yavaş, saldırı menzili
    // görüşten uzun) daha oyun başlamadan düzeltmek için kullandım.
    private void OnValidate()
    {
        chaseSpeed = Mathf.Max(chaseSpeed, patrolSpeed);
        attackRange = Mathf.Min(attackRange, viewRadius);
    }
}
