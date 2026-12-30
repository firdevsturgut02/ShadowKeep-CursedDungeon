// Konum: Assets/Scripts/Player/PlayerController.cs
//
// Hocam, bu script sadece hareket, Dash ve etkileşim girdisinden sorumlu.
// Can ve ateş etme işlerini tek sorumluluk ilkesi gereği ayrı scriptlere böldüm.
// Eski Input.GetKey yerine New Input System'in InputAction yapısını kullandım:
// Hold (basılı tutma) zamanlamasını kendim sayaçla yazmak yerine Input
// System'in Interaction özelliğine bıraktım. Dash ise daha akıcı olsun diye
// tek basışla (Q) çalışıyor. Shift'e art arda
// basmak Windows'ta Yapışkan Tuşlar penceresini açtığı için Q'ya taşıdım.

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    // Tuşları alan tanımında atadım. Yeni alan isimleri sayesinde sahnedeki eski
    // component de Reset gerektirmeden yeni tuşları alıyor.
    [Header("Input Actions")]
    [SerializeField] private InputAction walkAction = CreateWalkAction();
    [SerializeField] private InputAction dashKey =
        new InputAction("Dash", InputActionType.Button, "<Keyboard>/q");
    [SerializeField] private InputAction interactAction =
        new InputAction("Interact", InputActionType.Button, "<Keyboard>/e", "hold(duration=1.5)");

    [Header("Hareket")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float turnSharpness = 15f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 18f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 1f;

    [Header("Etkileşim")]
    [SerializeField] private float interactRadius = 2f;
    [SerializeField] private LayerMask interactMask;

    private CharacterController controller;
    private Vector3 moveDirection;
    private float verticalVelocity;
    private float dashEndTime;
    private float nextDashTime;
    private float slowMultiplier = 1f;
    private float slowEndTime;
    private IInteractable currentTarget;
    private Collider currentTargetCollider;

    // WASD ve yön tuşları aynı action'a iki ayrı 2DVector olarak bağlı.
    private static InputAction CreateWalkAction()
    {
        InputAction action = new InputAction("Move", InputActionType.Value);
        action.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        action.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
        return action;
    }

    // Referansları bir kez alıp saklıyorum; Update içinde GetComponent çağırmıyorum.
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    // Action'ları açıp olaylara abone oluyorum. OnDisable'da hepsini geri alıyorum.
    private void OnEnable()
    {
        dashKey.performed += HandleDash;
        interactAction.started += HandleInteractStarted;
        interactAction.performed += HandleInteractPerformed;
        interactAction.canceled += HandleInteractCanceled;

        walkAction.Enable();
        dashKey.Enable();
        interactAction.Enable();

        GameEvents.OnPlayerDied += StopControl;
        GameEvents.OnGameWon += StopControl;
    }

    private void OnDisable()
    {
        dashKey.performed -= HandleDash;
        interactAction.started -= HandleInteractStarted;
        interactAction.performed -= HandleInteractPerformed;
        interactAction.canceled -= HandleInteractCanceled;

        walkAction.Disable();
        dashKey.Disable();
        interactAction.Disable();

        GameEvents.OnPlayerDied -= StopControl;
        GameEvents.OnGameWon -= StopControl;

        ClearInteraction();
    }

    private void Update()
    {
        Move();
        TurnToMoveDirection();
        UpdateInteraction();
    }

    // Büyücünün buz büyüsü bu metodu çağırıyor. Yeni büyü süreyi yeniliyor,
    // etkiler üst üste çarpılmıyor. Dash yavaşlamıyor, kaçış şansı kalsın diye.
    public void ApplySlow(float multiplier, float duration)
    {
        slowMultiplier = Mathf.Clamp(multiplier, 0.1f, 1f);
        slowEndTime = Time.time + duration;
    }

    // Klavye girdisini yatay düzleme (X-Z) çeviriyorum. Dash sırasında hız artıyor.
    private void Move()
    {
        Vector2 input = walkAction.ReadValue<Vector2>();
        bool isDashing = Time.time < dashEndTime;

        if (!isDashing)
            moveDirection = new Vector3(input.x, 0f, input.y);

        // CharacterController yerçekimini kendisi uygulamadığı için ben ekliyorum.
        verticalVelocity = controller.isGrounded ? -2f : verticalVelocity + gravity * Time.deltaTime;

        float walkSpeed = Time.time < slowEndTime ? moveSpeed * slowMultiplier : moveSpeed;
        Vector3 velocity = moveDirection * (isDashing ? dashSpeed : walkSpeed);
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    // Şövalye yürüdüğü yöne yumuşakça dönüyor. Tuş bırakılınca son yönde kalıyor.
    // Üstel formül dönüş hızını FPS'ten bağımsız yapıyor.
    private void TurnToMoveDirection()
    {
        if (moveDirection.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation,
            1f - Mathf.Exp(-turnSharpness * Time.deltaTime));
    }

    // Q'ya basılınca tetikleniyor.
    private void HandleDash(InputAction.CallbackContext context)
    {
        if (Time.time < nextDashTime) return;

        // Hareket etmiyorsam baktığım yöne atılıyorum.
        moveDirection = moveDirection.sqrMagnitude > 0.01f ? moveDirection.normalized : transform.forward;
        dashEndTime = Time.time + dashDuration;
        nextDashTime = Time.time + dashCooldown;
    }

    // E'ye basıldığı an: çevrede etkileşilebilir bir nesne var mı diye bakıyorum.
    // OverlapSphere'i her karede değil, sadece tuşa basılınca çağırıyorum.
    private void HandleInteractStarted(InputAction.CallbackContext context)
    {
        ClearInteraction();

        foreach (Collider hit in Physics.OverlapSphere(transform.position, interactRadius, interactMask))
        {
            IInteractable target = hit.GetComponentInParent<IInteractable>();
            if (target == null || !target.CanInteract) continue;

            currentTarget = target;
            currentTargetCollider = hit;
            break;
        }
    }

    // Basılı tutma süresi dolduğunda etkileşim gerçekleşiyor.
    private void HandleInteractPerformed(InputAction.CallbackContext context)
    {
        currentTarget?.Interact();
        ClearInteraction();
    }

    // Tuş erken bırakılırsa ilerleme sıfırlanıyor.
    private void HandleInteractCanceled(InputAction.CallbackContext context)
    {
        ClearInteraction();
    }

    // Sadece bir hedef varken çalışıyor: ilerlemeyi UI'a yayınlıyorum,
    // oyuncu uzaklaşırsa etkileşimi iptal ediyorum.
    private void UpdateInteraction()
    {
        if (currentTarget == null) return;

        Vector3 closest = currentTargetCollider.ClosestPointOnBounds(transform.position);
        if (Vector3.Distance(transform.position, closest) > interactRadius)
        {
            ClearInteraction();
            return;
        }

        GameEvents.RaiseInteractProgress(interactAction.GetTimeoutCompletionPercentage());
    }

    private void ClearInteraction()
    {
        currentTarget = null;
        currentTargetCollider = null;
        GameEvents.RaiseInteractProgress(0f);
    }

    // Oyun bittiğinde scripti kapatıyorum; OnDisable girdileri de kapatıyor.
    private void StopControl() => enabled = false;
}
