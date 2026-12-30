// Konum: Assets/Scripts/Managers/CameraFollow.cs
//
// Hocam, kamera LateUpdate'te takip ediyor; böylece oyuncu o karede hareketini
// bitirmiş oluyor ve titreme olmuyor. Sarsıntıyı GameEvents dinleyerek yapıyorum.

using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 15f, -8f);
    [SerializeField] private float followSpeed = 8f;

    [Header("Shake")]
    [SerializeField] private float shakeDuration = 0.15f;
    [SerializeField] private float damageShake = 0.25f;
    [SerializeField] private float fireShake = 0.05f;

    private Vector3 followPosition;
    private float shakeTimer;
    private float shakeStrength;
    private float lastHealth = -1f;

    // Hedef atanmadıysa Player tag'inden buluyorum.
    private void Start()
    {
        if (target == null) target = GameObject.FindWithTag("Player").transform;

        followPosition = target.position + offset;
        transform.position = followPosition;
    }

    private void OnEnable()
    {
        GameEvents.OnPlayerHealthChanged += HandleHealthChanged;
        GameEvents.OnPlayerFired += HandleFired;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerHealthChanged -= HandleHealthChanged;
        GameEvents.OnPlayerFired -= HandleFired;
    }

    // Sarsıntı takip konumunu bozmasın diye iki konumu ayrı tutuyorum.
    private void LateUpdate()
    {
        followPosition = Vector3.Lerp(followPosition, target.position + offset,
            followSpeed * Time.deltaTime);

        Vector3 shake = Vector3.zero;
        if (shakeTimer > 0f)
        {
            // Oyun durunca (timeScale 0) sarsıntı takılı kalmasın.
            shakeTimer -= Time.unscaledDeltaTime;
            shake = Random.insideUnitSphere * shakeStrength;
        }

        transform.position = followPosition + shake;
    }

    // Can ilk yayınlandığında değil, sadece azaldığında sarsıyorum.
    private void HandleHealthChanged(float current, float max)
    {
        if (current < lastHealth || (lastHealth < 0f && current < max)) Shake(damageShake);
        lastHealth = current;
    }

    private void HandleFired()
    {
        // Güçlü hasar sarsıntısı sürerken zayıf olan onu ezmesin.
        if (shakeTimer <= 0f) Shake(fireShake);
    }

    private void Shake(float strength)
    {
        shakeStrength = strength;
        shakeTimer = shakeDuration;
    }
}
