
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
#if ENABLE_INPUT_SYSTEM
    [RequireComponent(typeof(PlayerInput))]
#endif
    public class FirstPersonController : MonoBehaviour
    {
        [Header("Player")]
        public float MoveSpeed = 4f;
        public float SprintSpeed = 7f;
        public float RotationSpeed = 1f;
        public float SpeedChangeRate = 15f;

        [Header("Movement Smoothing")]
        public float Acceleration = 20f;
        public float Deceleration = 25f;

        [Header("Jump")]
        public float JumpHeight = 1.2f;
        public float Gravity = -20f;
        public float JumpTimeout = 0.1f;
        public float FallTimeout = 0.15f;

        [Header("Grounded")]
        public bool Grounded = true;
        public float GroundedOffset = -0.14f;
        public float GroundedRadius = 0.5f;
        public LayerMask GroundLayers;

        [Header("Camera")]
        public GameObject CinemachineCameraTarget;
        public float TopClamp = 90f;
        public float BottomClamp = -90f;

        [Header("Camera Smoothing")]
        public float CameraSensitivity = 1f;

        private float _cinemachineTargetPitch;

        private float _speed;
        private float _verticalVelocity;
        private float _terminalVelocity = 53f;

        private float _jumpTimeoutDelta;
        private float _fallTimeoutDelta;

        private Vector3 _horizontalVelocity;

        private CharacterController _controller;
        private StarterAssetsInputs _input;
        private GameObject _mainCamera;

#if ENABLE_INPUT_SYSTEM
        private PlayerInput _playerInput;
#endif

        private const float _threshold = 0.01f;

        private bool IsCurrentDeviceMouse
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return _playerInput.currentControlScheme == "KeyboardMouse";
#else
                return false;
#endif
            }
        }

        private void Awake()
        {
            _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        }

        private void Start()
        {
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<StarterAssetsInputs>();

#if ENABLE_INPUT_SYSTEM
            _playerInput = GetComponent<PlayerInput>();
#else
            Debug.LogError("Starter Assets Input System dependencies missing.");
#endif

            _jumpTimeoutDelta = JumpTimeout;
            _fallTimeoutDelta = FallTimeout;

            _horizontalVelocity = Vector3.zero;
        }

        private void Update()
        {
            GroundedCheck();
            JumpAndGravity();
            Move();
        }

        private void LateUpdate()
        {
            CameraRotation();
        }

        private void GroundedCheck()
        {
            Vector3 spherePosition = new Vector3(
                transform.position.x,
                transform.position.y - GroundedOffset,
                transform.position.z
            );

            Grounded = Physics.CheckSphere(
                spherePosition,
                GroundedRadius,
                GroundLayers,
                QueryTriggerInteraction.Ignore
            );
        }

        private void CameraRotation()
        {
            if (_input.look.sqrMagnitude < _threshold)
                return;

            float deltaTimeMultiplier = IsCurrentDeviceMouse
                ? 1f
                : Time.deltaTime;

            float mouseX = _input.look.x * RotationSpeed *
                           CameraSensitivity * deltaTimeMultiplier;

            float mouseY = _input.look.y * RotationSpeed *
                           CameraSensitivity * deltaTimeMultiplier;

            // Vertical camera rotation
            _cinemachineTargetPitch += mouseY;

            _cinemachineTargetPitch = ClampAngle(
                _cinemachineTargetPitch,
                BottomClamp,
                TopClamp
            );

            CinemachineCameraTarget.transform.localRotation =
                Quaternion.Euler(_cinemachineTargetPitch, 0f, 0f);

            // Horizontal player rotation
            transform.Rotate(Vector3.up * mouseX);
        }

        private void Move()
        {
            float targetSpeed = _input.sprint
                ? SprintSpeed
                : MoveSpeed;

            if (_input.move == Vector2.zero)
                targetSpeed = 0f;

            float inputMagnitude = _input.analogMovement
                ? _input.move.magnitude
                : 1f;

            targetSpeed *= inputMagnitude;

            // Smooth acceleration and deceleration
            float changeRate = targetSpeed > _speed
                ? Acceleration
                : Deceleration;

            _speed = Mathf.MoveTowards(
                _speed,
                targetSpeed,
                changeRate * Time.deltaTime
            );

            // Calculate movement direction
            Vector3 inputDirection = new Vector3(
                _input.move.x,
                0f,
                _input.move.y
            ).normalized;

            Vector3 moveDirection =
                transform.right * inputDirection.x +
                transform.forward * inputDirection.z;

            // Smooth horizontal velocity
            Vector3 targetVelocity = moveDirection * _speed;

            _horizontalVelocity = Vector3.MoveTowards(
                _horizontalVelocity,
                targetVelocity,
                changeRate * Time.deltaTime
            );

            // Apply gravity and movement
            Vector3 finalVelocity = _horizontalVelocity;
            finalVelocity.y = _verticalVelocity;

            _controller.Move(finalVelocity * Time.deltaTime);
        }

        private void JumpAndGravity()
        {
            if (Grounded)
            {
                _fallTimeoutDelta = FallTimeout;

                if (_verticalVelocity < 0f)
                {
                    _verticalVelocity = -2f;
                }

                if (_input.jump && _jumpTimeoutDelta <= 0f)
                {
                    _verticalVelocity = Mathf.Sqrt(
                        JumpHeight * -2f * Gravity
                    );

                    _input.jump = false;
                }

                if (_jumpTimeoutDelta >= 0f)
                {
                    _jumpTimeoutDelta -= Time.deltaTime;
                }
            }
            else
            {
                _jumpTimeoutDelta = JumpTimeout;

                if (_fallTimeoutDelta >= 0f)
                {
                    _fallTimeoutDelta -= Time.deltaTime;
                }

                _input.jump = false;
            }

            if (_verticalVelocity < _terminalVelocity)
            {
                _verticalVelocity += Gravity * Time.deltaTime;
            }
        }

        private static float ClampAngle(
            float angle,
            float min,
            float max)
        {
            if (angle < -360f)
                angle += 360f;

            if (angle > 360f)
                angle -= 360f;

            return Mathf.Clamp(angle, min, max);
        }

        private void OnDrawGizmosSelected()
        {
            Color transparentGreen = new Color(0f, 1f, 0f, 0.35f);
            Color transparentRed = new Color(1f, 0f, 0f, 0.35f);

            Gizmos.color = Grounded
                ? transparentGreen
                : transparentRed;

            Gizmos.DrawSphere(
                new Vector3(
                    transform.position.x,
                    transform.position.y - GroundedOffset,
                    transform.position.z
                ),
                GroundedRadius
            );
        }
    }
}
