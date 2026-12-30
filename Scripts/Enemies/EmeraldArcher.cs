// Konum: Assets/Scripts/Enemies/EmeraldArcher.cs
//
// Hocam, okçu RangedEnemy'den (o da BaseEnemy'den) kalıtım alıyor; ok havuzunu
// tekrar yazmadım. Farkı: Attack'ı override ederek iki oklu seri atış yapıyor.
// Uzun menzili kodda değil, kendi EnemyDataSO asset'inde ayarlıyorum.

using UnityEngine;

public class EmeraldArcher : RangedEnemy
{
    [SerializeField, Min(0.05f)] private float secondArrowDelay = 0.15f;

    protected override void Attack()
    {
        Shoot();
        GameEvents.RaiseEnemyArrowFired();
        Invoke(nameof(Shoot), secondArrowDelay);
    }
}
