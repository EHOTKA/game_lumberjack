using System;
using UnityEngine;

namespace Lumberjack
{
    /// <summary>Спот продажи: при входе игрока с товаром в сумке он автоматически продаётся.</summary>
    [RequireComponent(typeof(Collider))]
    public class SellSpot : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private Wallet wallet;
        [SerializeField] private PlayerLoad playerLoad;
        [SerializeField] private Renderer spotVisual;
        [SerializeField] private LoadItemType sellsType = LoadItemType.Boards;
        [SerializeField] private StackDisplay deliveredStack;
        [SerializeField] private StackDisplay coinStack;
        [SerializeField] private float settleSeconds = 0.6f;
        [SerializeField] private Color idleColor = new Color(0.95f, 0.75f, 0.15f, 0.35f);
        [SerializeField] private Color activeColor = new Color(0.4f, 0.95f, 0.4f, 0.5f);

        private bool playerInside;
        private int shownDelivered;
        private float settleTimer;
        private int pendingCoins;

        /// <summary>Вызывается при изменении суммы монет, ждущих подбора.</summary>
        public event Action<int> CoinsChanged;

        public int PendingCoins => pendingCoins;

        public int SoldTotal { get; private set; }
        public LoadItemType SellsType => sellsType;

        private void Awake()
        {
            var trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
            // У модели спота много рендереров, поэтому подсветка по одному цвету не используется
            spotVisual = null;
        }

        public void SetRefs(GameConfig gameConfig, Wallet walletRef, PlayerLoad load, Renderer visual, LoadItemType type = LoadItemType.Boards)
        {
            if (config == null) config = gameConfig;
            if (wallet == null) wallet = walletRef;
            if (playerLoad == null) playerLoad = load;
            if (visual != null) spotVisual = visual;
            sellsType = type;
        }

        public void SetDeliveredStack(StackDisplay stack)
        {
            deliveredStack = stack;
        }

        private void Update()
        {
            if (shownDelivered <= 0 || deliveredStack == null)
            {
                return;
            }

            settleTimer -= Time.deltaTime;
            int visible = Mathf.CeilToInt(shownDelivered * Mathf.Clamp01(settleTimer / Mathf.Max(0.01f, settleSeconds)));
            deliveredStack.SetCount(visible);
            if (settleTimer <= 0f)
            {
                shownDelivered = 0;
                deliveredStack.SetCount(0);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            var load = other.GetComponentInParent<PlayerLoad>();
            if (load == null)
            {
                return;
            }

            playerLoad = load;
            playerInside = true;
            Paint(activeColor);
            TrySell();
        }

        private void OnTriggerExit(Collider other)
        {
            var load = other.GetComponentInParent<PlayerLoad>();
            if (load == null)
            {
                return;
            }

            playerInside = false;
            Paint(idleColor);
        }

        public void SetCoinStack(StackDisplay stack)
        {
            coinStack = stack;
            RefreshCoins();
        }

        /// <summary>Добавляет монеты на спот.</summary>
        public void AddCoins(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            pendingCoins += amount;
            RefreshCoins();
            CoinsChanged?.Invoke(pendingCoins);
        }

        /// <summary>Подбирает монеты в баланс (только в зоне спота).</summary>
        public int CollectCoins()
        {
            if (!playerInside || wallet == null || pendingCoins <= 0)
            {
                return 0;
            }

            int amount = pendingCoins;
            pendingCoins = 0;
            wallet.Add(amount);
            RefreshCoins();
            CoinsChanged?.Invoke(pendingCoins);
            return amount;
        }

        private void RefreshCoins()
        {
            if (coinStack != null) coinStack.SetCount(pendingCoins);
        }

        /// <summary>Цена одного предмета для этого спота.</summary>
        public int Price => config == null ? 0 : (sellsType == LoadItemType.Boards ? config.boardPrice : config.pricePerLog);

        /// <summary>Продаёт товар из сумки, если игрок в зоне и тип товара совпадает.</summary>
        public bool TrySell()
        {
            if (!playerInside || playerLoad == null || wallet == null || config == null)
            {
                return false;
            }

            if (playerLoad.Type != sellsType)
            {
                return false;
            }

            int count = playerLoad.Count;
            if (count <= 0)
            {
                return false;
            }

            int earned = count * Price;
            playerLoad.TakeAll();
            SoldTotal += count;

            // Награда не начисляется сразу: появляются монеты, которые игрок подбирает
            AddCoins(earned);

            // Показываем сданное на тележке, затем плавно убираем
            shownDelivered += count;
            settleTimer = settleSeconds;
            if (deliveredStack != null) deliveredStack.SetCount(shownDelivered);

            return true;
        }

        private void Paint(Color color)
        {
            // Подсветка отключена: у спота есть объёмная модель, красить её целиком неправильно
        }
    }
}
