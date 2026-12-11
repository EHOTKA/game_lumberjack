using UnityEngine;

namespace Lumberjack
{
    /// <summary>
    /// Передаёт скорость лесоруба в человеческий Animator (Idle / Locomotion / Attack)
    /// и запускает клип удара по требованию боя.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimatorDriver : MonoBehaviour
    {
        [SerializeField] private PlayerController controller;
        [SerializeField] private float walkSpeedThreshold = 0.1f;
        [SerializeField] private float speedSmoothing = 10f;

        /// <summary>Скорость, при которой клип движения проигрывается в полном темпе.</summary>
        [SerializeField] private float walkSpeedReference = 4f;

        private static readonly int SpeedParam = Animator.StringToHash("Speed");
        private static readonly int AttackParam = Animator.StringToHash("Attack");

        private Animator animator;
        private float smoothedSpeed;
        private bool hasSpeedParam;
        private bool hasAttackParam;

        public bool IsSwinging { get; private set; }

        private void Awake()
        {
            animator = GetComponent<Animator>();
            if (controller == null) controller = GetComponentInParent<PlayerController>();

            if (animator != null && animator.runtimeAnimatorController != null)
            {
                foreach (var p in animator.parameters)
                {
                    if (p.nameHash == SpeedParam) hasSpeedParam = true;
                    if (p.nameHash == AttackParam) hasAttackParam = true;
                }

                if (!hasSpeedParam)
                {
                    Debug.LogWarning("CharacterAnimatorDriver: в Animator нет параметра 'Speed'.", this);
                }
                if (!hasAttackParam)
                {
                    Debug.LogWarning("CharacterAnimatorDriver: в Animator нет параметра 'Attack'.", this);
                }
            }
        }

        public void SetPlayer(PlayerController player)
        {
            if (player != null) controller = player;
        }

        private void Update()
        {
            if (animator == null || controller == null)
            {
                return;
            }

            float target = controller.PlanarSpeed;
            smoothedSpeed = Mathf.Lerp(smoothedSpeed, target, Time.deltaTime * speedSmoothing);
            if (target < walkSpeedThreshold && smoothedSpeed < 0.02f)
            {
                smoothedSpeed = 0f;
            }

            float normalized = Mathf.Clamp01(smoothedSpeed / Mathf.Max(0.01f, walkSpeedReference));
            if (hasSpeedParam) animator.SetFloat(SpeedParam, normalized);
        }

        /// <summary>Запускает клип удара и блокирует движение до его завершения.</summary>
        public void PlaySwing()
        {
            if (hasAttackParam) animator.SetTrigger(AttackParam);
            IsSwinging = true;
            if (controller != null) controller.MovementLocked = true;
            CancelInvoke(nameof(UnlockMovement));
            Invoke(nameof(UnlockMovement), 0.85f);
        }

        private void UnlockMovement()
        {
            IsSwinging = false;
            if (controller != null) controller.MovementLocked = false;
        }
    }
}
