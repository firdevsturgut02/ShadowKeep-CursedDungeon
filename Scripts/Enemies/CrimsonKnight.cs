// Konum: Assets/Scripts/Enemies/CrimsonKnight.cs
//
// Hocam, bu zırhlı tank düşmanım. Hareket ve görüş BaseEnemy'den geliyor;
// TakeDamage'i override ederek zırh mantığını, Attack'ı override ederek
// yakın dövüşü ekledim (polimorfizm).

using UnityEngine;

public class CrimsonKnight : BaseEnemy
{
    [SerializeField, Min(0f)] private float armor = 10f;
    [SerializeField, Min(0f)] private float meleeDamage = 20f;

    // Zırh hasarı azaltıyor ama en az 1 hasar geçiyor, ölümsüz olmasın diye.
    public override void TakeDamage(float amount)
    {
        if (amount <= 0f) return;

        base.TakeDamage(Mathf.Max(amount - armor, 1f));
    }

    protected override void Attack()
    {
        Target.GetComponent<IDamageable>()?.TakeDamage(meleeDamage);
    }
}
