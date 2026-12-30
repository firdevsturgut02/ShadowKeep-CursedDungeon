// Konum: Assets/Scripts/Enemies/FrostBolt.cs
//
// Hocam, buz büyüsü normal merminin bir alt türü: hasarı base.OnHit veriyor,
// ben üzerine sadece yavaşlatmayı ekliyorum.

using UnityEngine;

public class FrostBolt : Bullet
{
    [SerializeField, Range(0.1f, 1f)] private float slowMultiplier = 0.5f;
    [SerializeField, Min(0f)] private float slowDuration = 1.5f;

    protected override void OnHit(Collider hit)
    {
        base.OnHit(hit);

        PlayerController player = hit.GetComponentInParent<PlayerController>();
        if (player != null) player.ApplySlow(slowMultiplier, slowDuration);
    }
}
