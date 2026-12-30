// Konum: Assets/Scripts/Enemies/CobaltWarlock.cs
//
// Hocam, büyücü (sahnede mor) de RangedEnemy'nin havuzunu kullanıyor ama Attack'ı override
// ederek ok yerine büyü atıyor. Yavaşlatma etkisi büyü mermisinde (FrostBolt);
// böylece oyuncu sadece büyü gerçekten isabet ederse yavaşlıyor.

public class CobaltWarlock : RangedEnemy
{
    protected override void Attack()
    {
        Shoot();
        GameEvents.RaiseSpellCast();
    }
}
