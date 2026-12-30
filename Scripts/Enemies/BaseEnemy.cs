// Konum: Assets/Scripts/Enemies/BaseEnemy.cs
//
// Hocam, tüm düşmanların ortak davranışını (hareket, durum makinesi, can) bu
// abstract sınıfta topladım. Tek başına bir "BaseEnemy" sahneye eklenemiyor;
// her düşman tipi nasıl saldıracağını Attack() metodunu override ederek yazıyor.
// Durumlar: Patrol -> Chase -> Attack, oyuncu kaybolursa Search -> Patrol.
// Her muhafız kendi bölgesini koruyor: devriye merkezinden LeashRadius kadar
// uzaktaki oyuncuyu kovalamıyor (vurulduğu kısa süre hariç).

using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(EnemyVision))]
public abstract class BaseEnemy : MonoBehaviour, IDamageable
{
    protected enum EnemyState { Patrol, Chase, Search, Attack }

    [SerializeField] private EnemyDataSO data;
    [SerializeField] private Transform[] waypoints;
    [SerializeField] private float scanInterval = 0.2f;
    [SerializeField] private float turnSpeed = 360f;
    [SerializeField] private float alertDuration = 3f;

    private NavMeshAgent agent;
    private EnemyVision vision;
    private EnemyState state;
    private Transform target;
    private Vector3 lastKnownPosition;
    private Vector3 homePosition;
    private float alertEndTime;
    private float currentHealth;
    private float nextScanTime;
    private float nextAttackTime;
    private float waitTimer;
    private int waypointIndex;
    private bool canSeeTarget;
    private bool isGameOver;

    public bool IsDead { get; private set; }

    // Alt sınıflar hedefi okuyabilsin ama değiştiremesin.
    protected Transform Target => target;

    // "protected virtual": alt sınıf kendi hazırlığını ekleyebilsin diye.
    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        vision = GetComponent<EnemyVision>();
        currentHealth = data.MaxHealth;
    }

    private void OnEnable()
    {
        GameEvents.OnPlayerDied += HandleGameOver;
        GameEvents.OnGameWon += HandleGameOver;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerDied -= HandleGameOver;
        GameEvents.OnGameWon -= HandleGameOver;
    }

    // Devriye merkezini waypoint'lerin ortalaması olarak hesaplıyorum.
    // Ajan NavMesh üzerinde değilse SetDestination hata verir; baştan kontrol ediyorum.
    private void Start()
    {
        homePosition = transform.position;

        if (waypoints.Length > 0)
        {
            Vector3 sum = Vector3.zero;
            foreach (Transform point in waypoints) sum += point.position;
            homePosition = sum / waypoints.Length;
        }

        if (!agent.isOnNavMesh)
        {
            Debug.LogWarning($"{name} is not on the NavMesh. Bake the surface and check its position.", this);
            enabled = false;
            return;
        }

        ChangeState(EnemyState.Patrol);
    }

    // Görüş taramasını her karede değil, saniyede 5 kez yapıyorum (optimizasyon).
    private void Update()
    {
        if (isGameOver || IsDead) return;

        if (Time.time >= nextScanTime)
        {
            nextScanTime = Time.time + scanInterval;
            Scan(data.ViewAngle);
        }

        switch (state)
        {
            case EnemyState.Patrol: UpdatePatrol(); break;
            case EnemyState.Chase: UpdateChase(); break;
            case EnemyState.Search: UpdateSearch(); break;
            case EnemyState.Attack: UpdateAttack(); break;
        }
    }

    // Oyuncuyu gördüysem son konumunu hafızaya alıyorum.
    private void Scan(float angle)
    {
        canSeeTarget = vision.TryFindTarget(data.ViewRadius, angle,
            data.TargetMask, data.ObstacleMask, out target);

        // Bölge dışındaki oyuncuyu görmezden geliyorum.
        if (canSeeTarget && Time.time >= alertEndTime && !IsInsideTerritory(target.position))
            canSeeTarget = false;

        if (!canSeeTarget) return;

        lastKnownPosition = target.position;

        if (state == EnemyState.Patrol || state == EnemyState.Search)
        {
            GameEvents.RaisePlayerDetected();
            ChangeState(EnemyState.Chase);
        }
        else if (state == EnemyState.Chase)
        {
            agent.SetDestination(lastKnownPosition);
        }
    }

    private bool IsInsideTerritory(Vector3 position)
    {
        Vector3 offset = position - homePosition;
        offset.y = 0f;
        return offset.sqrMagnitude <= data.LeashRadius * data.LeashRadius;
    }

    // Vurulan düşman arkasına da bakıyor; duvar kontrolü yine geçerli.
    protected void LookAround() => Scan(360f);

    // Durum değişirken yapılacak hazırlıkları tek bir yerde topladım.
    private void ChangeState(EnemyState newState)
    {
        state = newState;
        waitTimer = 0f;
        agent.isStopped = newState == EnemyState.Attack;
        agent.speed = newState == EnemyState.Patrol ? data.PatrolSpeed : data.ChaseSpeed;

        if (newState == EnemyState.Chase || newState == EnemyState.Search)
            agent.SetDestination(lastKnownPosition);
        else if (newState == EnemyState.Patrol && waypoints.Length > 0)
            agent.SetDestination(waypoints[waypointIndex].position);
    }

    private bool HasArrived() =>
        !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f;

    // Waypoint'e varınca biraz bekleyip sıradakine geçiyorum. % ile başa dönüyor.
    private void UpdatePatrol()
    {
        if (waypoints.Length == 0 || !HasArrived()) return;

        waitTimer += Time.deltaTime;
        if (waitTimer < data.WaypointWaitTime) return;

        waitTimer = 0f;
        waypointIndex = (waypointIndex + 1) % waypoints.Length;
        agent.SetDestination(waypoints[waypointIndex].position);
    }

    private void UpdateChase()
    {
        if (!canSeeTarget)
            ChangeState(EnemyState.Search);
        else if (IsInAttackRange())
            ChangeState(EnemyState.Attack);
    }

    // Son görülen noktaya gidip etrafıma bakınıyorum; bulamazsam devriyeye dönüyorum.
    private void UpdateSearch()
    {
        if (!HasArrived()) return;

        transform.Rotate(0f, turnSpeed * 0.25f * Time.deltaTime, 0f);
        waitTimer += Time.deltaTime;

        if (waitTimer >= data.SearchDuration)
            ChangeState(EnemyState.Patrol);
    }

    private void UpdateAttack()
    {
        if (!canSeeTarget) { ChangeState(EnemyState.Search); return; }
        if (!IsInAttackRange()) { ChangeState(EnemyState.Chase); return; }

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, lookRotation, turnSpeed * Time.deltaTime);

        // Namlu oyuncuya dönmeden ateş etmiyorum.
        if (Time.time < nextAttackTime || Quaternion.Angle(transform.rotation, lookRotation) > 10f) return;

        nextAttackTime = Time.time + data.AttackCooldown;
        Attack();
    }

    private bool IsInAttackRange() =>
        Vector3.Distance(transform.position, target.position) <= data.AttackRange;

    // Her düşman tipi saldırısını kendisi yazmak ZORUNDA (abstract).
    protected abstract void Attack();

    // Ortak hasar mantığı; alt sınıf isterse override edip genişletebilir (virtual).
    public virtual void TakeDamage(float amount)
    {
        if (IsDead || isGameOver || amount <= 0f) return;

        currentHealth -= amount;
        if (currentHealth <= 0f) Die();
        else if (enabled)
        {
            // Vurulan her düşman kısa süre alarma geçip saldırganı arıyor.
            alertEndTime = Time.time + alertDuration;
            LookAround();
        }
    }

    // Puanı doğrudan bir manager'a yazmıyorum, sadece olayı yayınlıyorum.
    private void Die()
    {
        IsDead = true;
        GameEvents.RaiseEnemyKilled(data.ScoreValue);
        Destroy(gameObject);
    }

    private void HandleGameOver()
    {
        isGameOver = true;
        if (agent.isOnNavMesh) agent.isStopped = true;
    }
}
