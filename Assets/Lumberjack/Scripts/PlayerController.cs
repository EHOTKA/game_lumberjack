using UnityEngine;
using UnityEngine.InputSystem;

namespace Lumberjack
{
    /// <summary>Движение лесоруба относительно камеры (Input System).</summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private float gravity = -20f;

        private CharacterController controller;
        private InputAction moveAction;
        private Vector3 verticalVelocity;
        private Vector3 planarVelocity;

        /// <summary>Текущая горизонтальная скорость, м/с (для анимации и внешних систем).</summary>
        public float PlanarSpeed => planarVelocity.magnitude;

        /// <summary>Отключить движение на время атаки и т.п.</summary>
        public bool MovementLocked { get; set; }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (inputActions != null)
            {
                moveAction = inputActions.FindAction("Move", false);
                moveAction?.Enable();
            }
        }

        private void OnEnable()
        {
            moveAction?.Enable();
        }

        private void OnDisable()
        {
            moveAction?.Disable();
        }

        public void SetConfig(GameConfig gameConfig)
        {
            if (config == null)
            {
                config = gameConfig;
            }
        }

        public void SetInputAsset(InputActionAsset asset)
        {
            if (inputActions == null && asset != null)
            {
                inputActions = asset;
                moveAction = inputActions.FindAction("Move", false);
                moveAction?.Enable();
            }
        }

        private void Update()
        {
            Vector2 input = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            float speed = config != null ? config.moveSpeed : 4f;

            Vector3 wish = Vector3.zero;
            if (!MovementLocked && input.sqrMagnitude > 0.01f)
            {
                Transform camT = Camera.main != null ? Camera.main.transform : null;
                Vector3 forward = camT != null ? camT.forward : Vector3.forward;
                Vector3 right = camT != null ? camT.right : Vector3.right;
                forward.y = 0f;
                right.y = 0f;
                forward.Normalize();
                right.Normalize();
                wish = (forward * input.y + right * input.x).normalized * speed;
            }

            planarVelocity = wish;

            // Поворот модели по направлению движения
            if (planarVelocity.sqrMagnitude > 0.01f)
            {
                Quaternion target = Quaternion.LookRotation(planarVelocity.normalized, Vector3.up);
                float turn = config != null ? config.turnSpeed : 720f;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turn * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0f)
            {
                verticalVelocity.y = -2f;
            }
            verticalVelocity.y += gravity * Time.deltaTime;

            controller.Move((planarVelocity + verticalVelocity) * Time.deltaTime);
        }

        /// <summary>Атака: true в кадре нажатия.</summary>
        public bool AttackPressedThisFrame()
        {
            var attack = inputActions != null ? inputActions.FindAction("Attack", false) : null;
            return attack != null && attack.WasPressedThisFrame();
        }
    }
}
