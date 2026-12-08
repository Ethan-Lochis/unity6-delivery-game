using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Contrôleur de voiture arcade amélioré (Unity 6 + New Input System) :
/// - Conduite fluide avec interpolation physique
/// - Drift arcade avec Espace (ou Shift Gauche) en virage
/// - Inclinaison de la carrosserie (suspension) et animation des 4 roues
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Vitesse & Accélération")]
    [SerializeField] private float maxForwardSpeed = 25f;
    [SerializeField] private float maxReverseSpeed = 10f;
    [SerializeField] private float acceleration = 26f;
    [SerializeField] private float brakeDeceleration = 42f;
    [SerializeField] private float naturalDrag = 5f;

    [Header("Direction")]
    [SerializeField] private float turnSpeed = 115f;
    [SerializeField] private float minSpeedToTurn = 0.5f;
    [SerializeField] private float highSpeedTurnFactor = 0.75f;

    [Header("Drift")]
    [SerializeField] private float normalLateralGrip = 10f;
    [SerializeField] private float driftLateralGrip = 1.6f;
    [SerializeField] private float driftTurnMultiplier = 1.35f;
    [SerializeField] private float driftDrag = 1.5f;
    [SerializeField] private float minSpeedToDrift = 6f;

    [Header("Stabilité & Suspension visuelle")]
    [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.45f, 0f);
    [SerializeField] private bool enableBodyTilt = true;
    [SerializeField] private bool lockVerticalPosition = false;
    [SerializeField] private Transform carBody;
    [SerializeField] private Transform carSpoiler;
    [SerializeField] private float maxBodyPitch = 3.5f;
    [SerializeField] private float bodyTiltSmooth = 8f;

    [Header("Animation des roues (auto-détectées si vides)")]
    [SerializeField] private Transform frontLeftWheel;
    [SerializeField] private Transform frontRightWheel;
    [SerializeField] private Transform rearLeftWheel;
    [SerializeField] private Transform rearRightWheel;
    [SerializeField] private float maxSteerAngle = 32f;
    [SerializeField] private float wheelSteerSmooth = 12f;
    [SerializeField] private float wheelRadius = 0.35f;

    private Rigidbody _rb;
    private float _moveInput;
    private float _turnInput;
    private bool _handbrakePressed;
    private bool _isDrifting;
    private float _currentSteerAngle;
    private float _wheelSpinAngle;
    private Quaternion _initialBodyRotation = Quaternion.identity;
    private Vector3 _initialSpoilerLocalPos;
    private Quaternion _initialSpoilerLocalRot = Quaternion.identity;
    private Quaternion _currentTilt = Quaternion.identity;

    public bool IsDrifting => _isDrifting;
    public float CurrentSpeed => _rb != null ? Vector3.Dot(_rb.linearVelocity, transform.forward) : 0f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.centerOfMass += centerOfMassOffset;
        _rb.interpolation = RigidbodyInterpolation.Interpolate;
        _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        _rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        if (lockVerticalPosition)
        {
            _rb.constraints |= RigidbodyConstraints.FreezePositionY;
        }

        // Désactive les WheelColliders du prefab : on utilise une physique arcade sur le BoxCollider
        // pour éviter les rebonds/envols sur les trottoirs et raccords de route.
        foreach (WheelCollider wc in GetComponentsInChildren<WheelCollider>())
        {
            wc.enabled = false;
        }

        AutoFindParts();

        if (carBody != null)
        {
            _initialBodyRotation = carBody.localRotation;
        }

        if (carSpoiler != null)
        {
            _initialSpoilerLocalPos = carSpoiler.localPosition;
            _initialSpoilerLocalRot = carSpoiler.localRotation;
        }
    }

    private void AutoFindParts()
    {
        if (carBody == null) carBody = transform.Find("Meshes/Body");
        if (carSpoiler == null) carSpoiler = transform.Find("Meshes/Spoiler");
        if (frontLeftWheel == null) frontLeftWheel = transform.Find("Meshes/Wheels/FrontLeftWheel");
        if (frontRightWheel == null) frontRightWheel = transform.Find("Meshes/Wheels/FrontRightWheel");
        if (rearLeftWheel == null) rearLeftWheel = transform.Find("Meshes/Wheels/RearLeftWheel");
        if (rearRightWheel == null) rearRightWheel = transform.Find("Meshes/Wheels/RearRightWheel");
    }

    private void Update()
    {
        ReadInput();
        AnimateWheels();
        if (enableBodyTilt)
        {
            AnimateBodyTilt();
        }
    }

    private void FixedUpdate()
    {
        UpdateDriftState();
        HandleMovement();
        HandleSteering();
        ApplyLateralGrip();
    }

    private void ReadInput()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            _moveInput = 0f;
            _turnInput = 0f;
            _handbrakePressed = false;
            return;
        }

        // Avant / Arrière : Z/W/Flèche Haut et S/Flèche Bas
        float forward = (keyboard.wKey.isPressed || keyboard.zKey.isPressed || keyboard.upArrowKey.isPressed) ? 1f : 0f;
        float backward = (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) ? 1f : 0f;
        _moveInput = forward - backward;

        // Gauche / Droite : Q/A/Flèche Gauche et D/Flèche Droite
        float right = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) ? 1f : 0f;
        float left = (keyboard.aKey.isPressed || keyboard.qKey.isPressed || keyboard.leftArrowKey.isPressed) ? 1f : 0f;
        _turnInput = right - left;

        // Frein / Drift : Espace ou Shift Gauche
        _handbrakePressed = keyboard.spaceKey.isPressed || keyboard.leftShiftKey.isPressed;
    }

    private void UpdateDriftState()
    {
        float forwardSpeed = Vector3.Dot(_rb.linearVelocity, transform.forward);
        // On entre en drift si on maintient Espace/Shift en roulant assez vite et en tournant
        _isDrifting = _handbrakePressed
            && forwardSpeed >= minSpeedToDrift
            && Mathf.Abs(_turnInput) > 0.1f;
    }

    private void HandleMovement()
    {
        Vector3 velocity = _rb.linearVelocity;
        float forwardSpeed = Vector3.Dot(velocity, transform.forward);

        if (_isDrifting)
        {
            // En drift, on garde l'élan (très légère perte de vitesse seulement)
            float targetSpeed = _moveInput > 0f ? maxForwardSpeed * 0.9f : forwardSpeed;
            float dragRate = _moveInput > 0f ? driftDrag : driftDrag * 2f;
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, _moveInput > 0f ? targetSpeed : 0f, dragRate * Time.fixedDeltaTime);
        }
        else if (_handbrakePressed)
        {
            // Frein normal si on ne tourne pas ou qu'on roule doucement
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, 0f, brakeDeceleration * Time.fixedDeltaTime);
        }
        else if (Mathf.Abs(_moveInput) > 0.01f)
        {
            float targetMaxSpeed = _moveInput > 0f ? maxForwardSpeed : -maxReverseSpeed;
            float accel = (_moveInput * forwardSpeed < 0f) ? brakeDeceleration : acceleration;
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, targetMaxSpeed, accel * Time.fixedDeltaTime);
        }
        else
        {
            forwardSpeed = Mathf.MoveTowards(forwardSpeed, 0f, naturalDrag * Time.fixedDeltaTime);
        }

        Vector3 lateralVelocity = Vector3.Project(velocity, transform.right);
        float clampedVerticalSpeed = Mathf.Min(velocity.y, 0f); // 0 max vers le haut : impossible de décoller
        _rb.linearVelocity = transform.forward * forwardSpeed + lateralVelocity + Vector3.up * clampedVerticalSpeed;
    }

    private void HandleSteering()
    {
        float forwardSpeed = Vector3.Dot(_rb.linearVelocity, transform.forward);
        if (Mathf.Abs(forwardSpeed) < minSpeedToTurn)
        {
            return;
        }

        float directionSign = forwardSpeed >= 0f ? 1f : -1f;
        float lowSpeedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 5f);
        float speedRatio = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / maxForwardSpeed);
        float speedSteerScale = Mathf.Lerp(1f, highSpeedTurnFactor, speedRatio);

        float driftBonus = _isDrifting ? driftTurnMultiplier : 1f;
        float turnAngle = _turnInput * turnSpeed * driftBonus * directionSign * lowSpeedFactor * speedSteerScale * Time.fixedDeltaTime;

        Quaternion turnRotation = Quaternion.Euler(0f, turnAngle, 0f);
        _rb.MoveRotation(_rb.rotation * turnRotation);
    }

    private void ApplyLateralGrip()
    {
        float currentGrip = _isDrifting ? driftLateralGrip : normalLateralGrip;
        Vector3 lateralVelocity = Vector3.Project(_rb.linearVelocity, transform.right);
        Vector3 gripImpulse = -lateralVelocity * currentGrip * Time.fixedDeltaTime;
        _rb.linearVelocity += gripImpulse;
    }

    private void AnimateWheels()
    {
        float forwardSpeed = Vector3.Dot(_rb.linearVelocity, transform.forward);

        if (wheelRadius > 0.01f)
        {
            _wheelSpinAngle = (_wheelSpinAngle + (forwardSpeed / wheelRadius) * Mathf.Rad2Deg * Time.deltaTime) % 360f;
        }

        // En drift, les roues braquent légèrement plus visuellement
        float targetSteer = _turnInput * maxSteerAngle;
        _currentSteerAngle = Mathf.Lerp(_currentSteerAngle, targetSteer, wheelSteerSmooth * Time.deltaTime);

        if (frontLeftWheel != null) frontLeftWheel.localRotation = Quaternion.Euler(_wheelSpinAngle, _currentSteerAngle, 0f);
        if (frontRightWheel != null) frontRightWheel.localRotation = Quaternion.Euler(_wheelSpinAngle, _currentSteerAngle, 0f);
        if (rearLeftWheel != null) rearLeftWheel.localRotation = Quaternion.Euler(_wheelSpinAngle, 0f, 0f);
        if (rearRightWheel != null) rearRightWheel.localRotation = Quaternion.Euler(_wheelSpinAngle, 0f, 0f);
    }

    private void AnimateBodyTilt()
    {
        if (carBody == null)
        {
            return;
        }

        float forwardSpeed = Vector3.Dot(_rb.linearVelocity, transform.forward);

        // Tangage à l'accélération / freinage uniquement (pas de roulis sur les côtés)
        float targetPitch = 0f;
        if (_handbrakePressed && !_isDrifting && Mathf.Abs(forwardSpeed) > 1f)
        {
            targetPitch = maxBodyPitch; // L'avant plonge au freinage
        }
        else if (_moveInput > 0.1f)
        {
            targetPitch = -maxBodyPitch * 0.7f; // L'avant se lève légèrement à l'accélération
        }

        Quaternion targetTilt = Quaternion.Euler(targetPitch, 0f, 0f);
        _currentTilt = Quaternion.Slerp(_currentTilt, targetTilt, bodyTiltSmooth * Time.deltaTime);

        carBody.localRotation = _initialBodyRotation * _currentTilt;

        if (carSpoiler != null && carSpoiler.parent == carBody.parent)
        {
            carSpoiler.localPosition = _currentTilt * _initialSpoilerLocalPos;
            carSpoiler.localRotation = _currentTilt * _initialSpoilerLocalRot;
        }
    }
}
