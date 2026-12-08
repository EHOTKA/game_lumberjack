using UnityEngine;

namespace Lumberjack
{
    /// <summary>
    /// Процедурная анимация примитивов лесоруба: покачивание при ходьбе и замах топором при атаке.
    /// </summary>
    public class LumberjackAnimator : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private Transform axePivot;
        [SerializeField] private Transform bodyVisual;

        [Header("Ходьба")]
        [SerializeField] private float bobSpeed = 10f;
        [SerializeField] private float bobAmount = 0.06f;
        [SerializeField] private float leanAmount = 8f;

        [Header("Рубка")]
        [SerializeField] private float swingDuration = 0.45f;
        [SerializeField] private float windupAngle = -75f;
        [SerializeField] private float strikeAngle = 60f;

        private float stepTimer;
        private float swingTime = -1f;
        private Vector3 bodyStartLocalPosition;
        private Quaternion bodyStartLocalRotation;
        private Quaternion axeStartRotation;

        public bool IsSwinging => swingTime >= 0f;

        private void Awake()
        {
            if (player == null) player = GetComponent<PlayerController>();
            if (bodyVisual != null)
            {
                bodyStartLocalPosition = bodyVisual.localPosition;
                bodyStartLocalRotation = bodyVisual.localRotation;
            }
            if (axePivot != null) axeStartRotation = axePivot.localRotation;
        }

        /// <summary>Запускает анимацию замаха.</summary>
        public void PlaySwing()
        {
            swingTime = 0f;
            if (player != null) player.MovementLocked = true;
        }

        private void Update()
        {
            bool moving = player != null && player.PlanarSpeed > 0.1f;

            if (bodyVisual != null && !IsSwinging)
            {
                if (moving)
                {
                    stepTimer += Time.deltaTime * bobSpeed;
                    float bob = Mathf.Abs(Mathf.Sin(stepTimer)) * bobAmount;
                    bodyVisual.localPosition = bodyStartLocalPosition + new Vector3(0f, bob, 0f);
                    float lean = Mathf.Sin(stepTimer * 2f) * leanAmount;
                    bodyVisual.localRotation = bodyStartLocalRotation * Quaternion.Euler(0f, 0f, lean);
                }
                else
                {
                    stepTimer = 0f;
                    bodyVisual.localPosition = Vector3.Lerp(bodyVisual.localPosition, bodyStartLocalPosition, Time.deltaTime * 10f);
                    bodyVisual.localRotation = Quaternion.Slerp(bodyVisual.localRotation, bodyStartLocalRotation, Time.deltaTime * 10f);
                }
            }

            if (!IsSwinging || axePivot == null)
            {
                return;
            }

            swingTime += Time.deltaTime;
            float t = Mathf.Clamp01(swingTime / Mathf.Max(0.01f, swingDuration));
            // Горизонтальный замах: отведение влево, проход вправо, возврат
            float angle;
            if (t < 0.45f)
            {
                angle = Mathf.Lerp(0f, windupAngle, t / 0.45f);
            }
            else if (t < 0.7f)
            {
                angle = Mathf.Lerp(windupAngle, strikeAngle, (t - 0.45f) / 0.25f);
            }
            else
            {
                angle = Mathf.Lerp(strikeAngle, 0f, (t - 0.7f) / 0.3f);
            }

            axePivot.localRotation = axeStartRotation * Quaternion.Euler(0f, angle, 0f);

            if (t >= 1f)
            {
                swingTime = -1f;
                axePivot.localRotation = axeStartRotation;
                if (player != null) player.MovementLocked = false;
            }
        }
    }
}
