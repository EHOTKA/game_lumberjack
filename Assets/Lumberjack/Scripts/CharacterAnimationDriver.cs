using UnityEngine;

namespace Lumberjack
{
    /// <summary>
    /// Передаёт скорость лесоруба в Animator: ходьба проигрывается только при движении,
    /// а в покое скорость анимации падает до нуля.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimationDriver : MonoBehaviour
    {
        [SerializeField] private PlayerController controller;
        [SerializeField] private float walkSpeedThreshold = 0.1f;
        [SerializeField] private float speedSmoothing = 8f;

        /// <summary>Скорость, при которой клип ходьбы проигрывается в полном темпе.</summary>
        [SerializeField] private float walkSpeedReference = 4f;

        private static readonly int SpeedParam = Animator.StringToHash("Speed");
        private static readonly int MovingParam = Animator.StringToHash("IsMoving");

        private Animator animator;
        private float smoothedSpeed;
        private bool hasSpeedParam;
        private bool hasMovingParam;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            if (controller == null) controller = GetComponentInParent<PlayerController>();

            // Проверяем наличие параметров, чтобы не спамить ошибками при несовпадении контроллера
            if (animator != null && animator.runtimeAnimatorController != null)
            {
                foreach (var p in animator.parameters)
                {
                    if (p.nameHash == SpeedParam) hasSpeedParam = true;
                    if (p.nameHash == MovingParam) hasMovingParam = true;
                }

                if (!hasSpeedParam)
                {
                    Debug.LogWarning("CharacterAnimationDriver: в Animator нет параметра 'Speed' — темп ходьбы не будет управляться.", this);
                }
            }
        }

        private void Update()
        {
            if (animator == null || controller == null)
            {
                return;
            }

            float target = controller.PlanarSpeed;
            smoothedSpeed = Mathf.Lerp(smoothedSpeed, target, Time.deltaTime * speedSmoothing);

            // Медленный дрейф в ноль, чтобы анимация не «дёргалась» при остановке
            if (target < walkSpeedThreshold && smoothedSpeed < 0.02f)
            {
                smoothedSpeed = 0f;
            }

            // Параметр нормирован 0..1: 1 — обычная скорость ходьбы
            float normalized = Mathf.Clamp01(smoothedSpeed / Mathf.Max(0.01f, walkSpeedReference));

            if (hasSpeedParam) animator.SetFloat(SpeedParam, normalized);
            if (hasMovingParam) animator.SetBool(MovingParam, target > walkSpeedThreshold);
        }
    }
}
