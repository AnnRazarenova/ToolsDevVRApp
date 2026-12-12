using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _walkSpeed = 5;
    [SerializeField] private float _sprintSpeed = 8;
    [SerializeField] private float _acceleration = 10;
    [SerializeField] private float _deceleration = 15;

    [Header("Interaction Settings")]
    [SerializeField] private float _interactDistance = 3f;
    [SerializeField] private LayerMask _interactLayer;

    [Header("Jump Settings")]
    [SerializeField] private float _jumpHight = 2;
    [SerializeField] private float _gravity = -9.81f;

    [Header("Dash Settings")]
    [SerializeField] private float _dashSpeed = 9;
    [SerializeField] private float _dashDuration = 0.2f;
    [SerializeField] private float _dashCooldown = 0.2f;

    [Header("Camera Settings")]
    [SerializeField] private float _mouseSensitivity = 0.15f;
    [SerializeField] private Transform _cameraPivot;

    [Header("Head Bob Settings")]
    [SerializeField] private float _bobFrequency = 10f;
    [SerializeField] private float _bobAmplitude = 0.05f;
    [SerializeField] private float _sprintBobMultiplier = 1.5f;
    [SerializeField] private float _exhaustionBobMultiplier = 0.5f;

    [Header("Stamina Settings")]
    [SerializeField] private float _maxStamina = 100;
    [SerializeField] private float _staminaDrainRate = 20; 
    [SerializeField] private float _staminaRegenRate = 15;
    [SerializeField] private float _exhaustionDuration = 3f;

    public float CurrentStamina { get; private set; }
    public float CurrentSpeed => _currentMoveVelocity.magnitude;
    public IInteractable CurrentInteractable { get; private set; }

    private CharacterController _characterController;
    private CharacterControls _characterControls;

    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private Vector3 _velocity;
    private Vector3 _currentMoveVelocity;
    private bool _isGrounded;
    private float _bobTimer = 0f;
    private Vector3 _cameraDefaultPos;

    private float _xRotation = 0;

    private float _exhaustionTimer = 0f;
    private bool _isSprintToggled = false;
    private bool _isDashing = false;
    private float _dashTimeLeft;
    private float _dashCooldownTimer = 0;
    private Vector3 _dashDirection;


    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _characterControls = new CharacterControls();
        CurrentStamina = _maxStamina;

        if (_cameraPivot != null)
        {
            _cameraDefaultPos = _cameraPivot.localPosition;
        }
    }

    private void OnEnable()
    {
        _characterControls.Player.Enable();
    }

    private void OnDisable()
    {
        _characterControls.Player.Disable();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        HandleCamera();
        
        _isGrounded = _characterController.isGrounded;
        if (_isGrounded && _velocity.y < 0)
            _velocity.y = -2;

        HandleInteractionLook();

        if (_characterControls.Player.Interact.triggered && CurrentInteractable != null)
        {
            CurrentInteractable.Interact();
        }

        HandleDash();
        HandleStamina();
        HandleMovement();
        HandleJump();
        HandleHeadBob();

        if (_characterControls.Player.Shoot.triggered)
        {
            Debug.Log("Shoot");
        }

        _velocity.y += _gravity * Time.deltaTime;
        _characterController.Move(_velocity *  Time.deltaTime);
    }

    private void HandleInteractionLook()
    {
        Ray ray = new Ray(_cameraPivot.position, _cameraPivot.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, _interactDistance, _interactLayer))
        {
            CurrentInteractable = hit.collider.GetComponent<IInteractable>();
        }
        else
        {
            CurrentInteractable = null; // —брасываем, если смотрим в пустоту
        }
    }

    private void HandleCamera()
    {
        _lookInput = _characterControls.Player.Look.ReadValue<Vector2>();

        float mouseX = _lookInput.x * _mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);

        float mouseY = _lookInput.y * _mouseSensitivity;
        _xRotation  -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, -90, 90);
        _cameraPivot.localRotation = Quaternion.Euler(_xRotation, 0, 0);

    }
    private void HandleDash()
    {
        if(_dashCooldownTimer  > 0)
            _dashCooldownTimer -= Time.deltaTime;
        if(_isDashing)
        {
            _dashTimeLeft -= Time.deltaTime;
            if (_dashTimeLeft < 0)
                _isDashing = false;
        }

        if (_characterControls.Player.Dash.triggered && _dashCooldownTimer <= 0 && !_isDashing)
        {
            _isDashing = true;
            _dashTimeLeft = _dashDuration;
            _dashCooldownTimer = _dashCooldown;
            _dashDirection = transform.forward;
        }

    }
    private void HandleMovement()
    {
        _moveInput = _characterControls.Player.Move.ReadValue<Vector2>();

        if (_isDashing)
        {
            _characterController.Move(_dashDirection * _dashSpeed * Time.deltaTime);
            return;
        } 
        
        Vector3 move = (transform.forward * _moveInput.y + transform.right * _moveInput.x).normalized;

        if (_moveInput.y <= 0.1f)
        {
            _isSprintToggled = false;
        }

        bool isSprinting = _isSprintToggled && _moveInput.y > 0 && CurrentStamina > 10;

        float targetSpeed = isSprinting ? _sprintSpeed : _walkSpeed;

        if (_exhaustionTimer > 0)
        {
            targetSpeed *= 0.5f;
        }

        float currentAccel = move.magnitude > 0.1f ? _acceleration : _deceleration;

        _currentMoveVelocity = Vector3.Lerp(_currentMoveVelocity, move * targetSpeed, currentAccel  * Time.deltaTime);
        
        _characterController.Move(_currentMoveVelocity * Time.deltaTime);
    }
    private void HandleJump()
    {
        if (_characterControls.Player.Jump.triggered && _isGrounded)
        {
            _velocity.y = Mathf.Sqrt(_jumpHight * -2f * _gravity);
        }
    }
    private void HandleStamina()
    {
        if(_characterControls.Player.Sprint.triggered)
        {
            if (CurrentStamina > 5 && _exhaustionTimer <= 0) 
                _isSprintToggled = !_isSprintToggled;
        }

        if (CurrentStamina <= 0 && _exhaustionTimer <= 0)
        {
            _isSprintToggled = false;
            _exhaustionTimer = _exhaustionDuration;
        }

        if (_exhaustionTimer > 0)
        {
            _exhaustionTimer -= Time.deltaTime;
        }

        bool isSprinting = _isSprintToggled && _moveInput.y > 0 && CurrentStamina > 0;

        if (isSprinting)
        {
            CurrentStamina -= _staminaDrainRate * Time.deltaTime;
            if (CurrentStamina < 0) 
                CurrentStamina = 0;
        }
        else if (_exhaustionTimer <= 0)
        {
            CurrentStamina += _staminaRegenRate * Time.deltaTime;
            if (CurrentStamina > _maxStamina)
                CurrentStamina = _maxStamina;
        }

    }

    private void HandleHeadBob()
    {
        bool isMoving = _moveInput.magnitude > 0.1f && _isGrounded && !_isDashing;

        if (isMoving)
        {
            float targetFrequency = _bobFrequency;
            float targetAmplitude = _bobAmplitude;

            if (_isSprintToggled && CurrentStamina > 0)
            {
                targetFrequency *= _sprintBobMultiplier;
                targetAmplitude *= _sprintBobMultiplier;
            }
            else if (_exhaustionTimer > 0)
            {
                targetFrequency *= _exhaustionBobMultiplier;
                targetAmplitude *= _exhaustionBobMultiplier;
            }

            _bobTimer += Time.deltaTime * targetFrequency;

            float bobX = Mathf.Sin(_bobTimer) * targetAmplitude;
            float bobY = Mathf.Cos(_bobTimer * 2f) * targetAmplitude;

            Vector3 targetPosition = _cameraDefaultPos + new Vector3(bobX, bobY, 0);

            _cameraPivot.localPosition = Vector3.Lerp(_cameraPivot.localPosition, targetPosition, Time.deltaTime * 10f);
        }
        else
        {
            _bobTimer = 0f;
            _cameraPivot.localPosition = Vector3.Lerp(_cameraPivot.localPosition, _cameraDefaultPos, Time.deltaTime * 10f);
        }
    }

    public void SetSensitivity(float sensitivity)
    {
        _mouseSensitivity = sensitivity;
    }
}
