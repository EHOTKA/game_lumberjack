using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

namespace Lumberjack
{
    /// <summary>Прокидывает Look-действие в CinemachineCamera (орбита вокруг лесоруба).</summary>
    public class CameraLookInput : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;

        private CinemachineCamera cam;
        private InputAction lookAction;

        private void Awake()
        {
            cam = GetComponent<CinemachineCamera>();
            if (inputActions != null)
            {
                lookAction = inputActions.FindAction("Look", false);
            }
        }

        public void SetInputAsset(InputActionAsset asset)
        {
            if (inputActions == null)
            {
                inputActions = asset;
                lookAction = inputActions != null ? inputActions.FindAction("Look", false) : null;
            }
        }

        private void OnEnable()
        {
            lookAction?.Enable();
        }

        private void OnDisable()
        {
            lookAction?.Disable();
        }

        private void Update()
        {
            if (lookAction == null || cam == null)
            {
                return;
            }

            Vector2 delta = lookAction.ReadValue<Vector2>();
            if (delta.sqrMagnitude < 0.0001f || Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            var orbital = cam.GetComponent<CinemachineOrbitalFollow>();
            if (orbital == null)
            {
                return;
            }

            var horizontal = orbital.HorizontalAxis;
            horizontal.Value += delta.x * 0.2f;
            orbital.HorizontalAxis = horizontal;

            var vertical = orbital.VerticalAxis;
            vertical.Value -= delta.y * 0.2f;
            orbital.VerticalAxis = vertical;
        }
    }
}
