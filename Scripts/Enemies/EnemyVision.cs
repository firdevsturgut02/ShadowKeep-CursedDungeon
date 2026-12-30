// Konum: Assets/Scripts/Enemies/EnemyVision.cs
//
// Hocam, görüş sistemini düşmanın durum makinesinden ayrı bir component yaptım
// (tek sorumluluk). Tespit üç aşamalı ve ucuzdan pahalıya doğru ilerliyor:
// 1) Physics.OverlapSphere: menzilde hedef var mı?
// 2) Vector3.Angle: hedef görüş konisinin içinde mi?
// 3) Physics.Raycast: arada duvar var mı?

using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    [SerializeField] private float eyeHeight = 0.5f;

    // Sadece Scene görünümünde koniyi çizebilmek için son değerleri saklıyorum.
    private float gizmoRadius;
    private float gizmoAngle;

    // Açıyı parametre olarak alıyorum; vurulan düşman 360 derece bakabilsin diye.
    public bool TryFindTarget(float radius, float angle, LayerMask targetMask,
        LayerMask obstacleMask, out Transform target)
    {
        gizmoRadius = radius;
        gizmoAngle = angle;
        target = null;

        Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;

        foreach (Collider hit in Physics.OverlapSphere(transform.position, radius, targetMask))
        {
            Vector3 targetPoint = hit.bounds.center;

            // Açı kontrolünü yatay düzlemde yapıyorum, yükseklik farkı etkilemesin.
            Vector3 flatDirection = targetPoint - transform.position;
            flatDirection.y = 0f;
            if (Vector3.Angle(transform.forward, flatDirection) > angle * 0.5f) continue;

            // Işın engele çarpıyorsa oyuncu duvarın arkasında demektir.
            Vector3 toTarget = targetPoint - eyePosition;
            if (Physics.Raycast(eyePosition, toTarget.normalized, toTarget.magnitude,
                    obstacleMask, QueryTriggerInteraction.Ignore)) continue;

            target = hit.transform;
            return true;
        }

        return false;
    }

    // Düşman seçiliyken görüş konisini sarı çizgilerle gösteriyorum (test için).
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 left = Quaternion.Euler(0f, -gizmoAngle * 0.5f, 0f) * transform.forward;
        Vector3 right = Quaternion.Euler(0f, gizmoAngle * 0.5f, 0f) * transform.forward;
        Gizmos.DrawRay(transform.position, left * gizmoRadius);
        Gizmos.DrawRay(transform.position, right * gizmoRadius);
    }
}
