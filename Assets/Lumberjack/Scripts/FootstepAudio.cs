using UnityEngine;

namespace Lumberjack
{
    /// <summary>
    /// Звук шагов: клипы проигрываются с шагом, зависящим от скорости движения,
    /// и только когда персонаж действительно идёт по земле.
    /// </summary>
    [RequireComponent(typeof(PlayerController))]
    public class FootstepAudio : MonoBehaviour
    {
        [Tooltip("Минимальный интервал между шагами на полной скорости, сек")]
        [SerializeField] private float stepInterval = 0.38f;

        [Tooltip("Скорость, при которой шаги звучат чаще всего")]
        [SerializeField] private float referenceSpeed = 4f;

        [Tooltip("Ниже этой скорости шаги не играют")]
        [SerializeField] private float minSpeed = 0.2f;

        private PlayerController controller;
        private CharacterController movement;
        private float timer;

        private void Awake()
        {
            controller = GetComponent<PlayerController>();
            movement = GetComponent<CharacterController>();
        }

        private void Update()
        {
            float speed = controller.PlanarSpeed;

            // В прыжке и падении шагов нет.
            bool grounded = movement == null || movement.isGrounded;
            if (!grounded || speed < minSpeed)
            {
                timer = 0f;
                return;
            }

            timer -= Time.deltaTime;
            if (timer > 0f)
            {
                return;
            }

            // Чем быстрее идёт персонаж, тем короче интервал между шагами.
            float t = Mathf.Clamp01(speed / Mathf.Max(0.01f, referenceSpeed));
            timer = Mathf.Lerp(stepInterval * 1.5f, stepInterval, t);

            AudioManager.Get()?.PlayFootstep();
        }
    }
}
