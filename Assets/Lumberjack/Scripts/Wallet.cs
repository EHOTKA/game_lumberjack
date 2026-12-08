using System;
using UnityEngine;

namespace Lumberjack
{
    /// <summary>Баланс монет игрока. В этом срезе монеты только начисляются.</summary>
    public class Wallet : MonoBehaviour
    {
        [SerializeField] private GameConfig config;

        private int balance;

        /// <summary>Вызывается при каждом изменении баланса с новым значением.</summary>
        public event Action<int> BalanceChanged;

        public int Balance => balance;

        private void Awake()
        {
            if (config != null)
            {
                balance = config.startingCoins;
            }
        }

        private void Start()
        {
            BalanceChanged?.Invoke(balance);
        }

        /// <summary>Начисляет монеты и уведомляет подписчиков.</summary>
        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            balance += amount;
            BalanceChanged?.Invoke(balance);
        }

        /// <summary>Привязывает конфиг, если он не задан в инспекторе.</summary>
        public void SetConfig(GameConfig gameConfig)
        {
            if (config == null)
            {
                config = gameConfig;
            }
        }
    }
}
