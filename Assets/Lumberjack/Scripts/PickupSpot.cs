using System;
using UnityEngine;

namespace Lumberjack
{
    /// <summary>
    /// Зона выдачи: накапливает результат на станции и отдаёт его игроку,
    /// как только тот оказывается рядом. Подбор не требует нажатий.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public abstract class PickupSpot : MonoBehaviour
    {
        [SerializeField] protected StackDisplay stack;

        /// <summary>Вызывается при изменении накопленного количества.</summary>
        public event Action<int> Changed;

        /// <summary>Сколько единиц ждёт подбора.</summary>
        public int Pending { get; private set; }

        /// <summary>Игрок сейчас в зоне выдачи.</summary>
        public bool PlayerInside { get; private set; }

        private void Awake()
        {
            var trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        /// <summary>Добавляет единицы к тому, что ждёт подбора.</summary>
        public void Deposit(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Pending += amount;
            RefreshStack();
            Changed?.Invoke(Pending);
        }

        /// <summary>Пытается отдать накопленное игроку. Возвращает число отданных единиц.</summary>
        protected abstract int TakeForPlayer(int amount);

        /// <summary>Может ли получатель принять хотя бы одну единицу.</summary>
        protected abstract bool CanReceive();

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerLoad>() == null)
            {
                return;
            }

            PlayerInside = true;
            Flush();
        }

        private void OnTriggerStay(Collider other)
        {
            if (!PlayerInside)
            {
                return;
            }

            Flush();
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<PlayerLoad>() == null)
            {
                return;
            }

            PlayerInside = false;
        }

        /// <summary>Отдаёт столько, сколько получатель может принять прямо сейчас.</summary>
        private void Flush()
        {
            if (Pending <= 0 || !CanReceive())
            {
                return;
            }

            int given = TakeForPlayer(Pending);
            if (given <= 0)
            {
                return;
            }

            Pending = Mathf.Max(0, Pending - given);
            RefreshStack();
            Changed?.Invoke(Pending);

            AudioManager.Get()?.PlayReceive(transform.position + Vector3.up * 0.5f);
        }

        private void RefreshStack()
        {
            if (stack != null) stack.SetCount(Pending);
        }

        /// <summary>Привязывает стопку для отображения.</summary>
        public void SetStack(StackDisplay display)
        {
            stack = display;
            RefreshStack();
        }
    }
}
