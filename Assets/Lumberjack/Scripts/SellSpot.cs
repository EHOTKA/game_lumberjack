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
        [SerializeField] private CoinPickupSpot coinPickupSpot;
        [SerializeField] private float settleSeconds = 0.6f;
        [SerializeField] private Color idleColor = new Color(0.95f, 0.75f, 0.15f, 0.35f);
        [SerializeField] private Color activeColor = new Color(0.4f, 0.95f, 0.4f, 0.5f);

        private bool playerInside;
        private int shownDelivered;
        private float settleTimer;
        private float sellTimer;

        /// <summary>Вызывается при изменении суммы монет, ждущих подбора.</summary>
        public event Action<int> CoinsChanged;

        /// <summary>Монеты ждут подбора на зоне выдачи.</summary>
        public int PendingCoins => coinPickupSpot != null ? coinPickupSpot.ReadyCoins : 0;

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
            UpdateSelling();
            UpdateDeliveredStack();
        }

        /// <summary>
        /// Продаёт по одной доске с интервалом `sellCooldown`, пока игрок в зоне
        /// и в сумке есть товар. Так продажа занимает время, а не происходит рывком.
        /// </summary>
        private void UpdateSelling()
        {
            // Проверка по геометрии, а не только по флагу триггера: при телепорте
            // или изменении коллайдера OnTriggerExit может не сработать, и продажа
            // застыла бы навсегда с устаревшим playerInside.
            if (IsPlayerInsideZone())
            {
                playerInside = true;
            }

            if (!playerInside || playerLoad == null || wallet == null || config == null)
            {
                sellTimer = 0f;
                return;
            }

            if (playerLoad.Type != sellsType || playerLoad.Count <= 0)
            {
                sellTimer = 0f;
                return;
            }

            sellTimer += Time.deltaTime;
            if (sellTimer < config.sellCooldown)
            {
                return;
            }

            sellTimer = 0f;
            SellOne();
        }

        /// <summary>Отдаёт одну единицу товара и начисляет монеты на зону выдачи.</summary>
        private bool SellOne()
        {
            if (playerLoad == null || playerLoad.Type != sellsType || playerLoad.Count <= 0)
            {
                return false;
            }

            int price = Price;
            playerLoad.RemoveOne();
            SoldTotal += 1;

            // Награда не начисляется сразу: появляются монеты, которые игрок подбирает
            AddCoins(price);

            // Показываем сданное на тележке, затем плавно убираем
            shownDelivered += 1;
            settleTimer = settleSeconds;
            if (deliveredStack != null) deliveredStack.SetCount(shownDelivered);

            AudioManager.Get()?.PlayDeposit(transform.position + Vector3.up * 0.8f);
            return true;
        }

        private void UpdateDeliveredStack()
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

        /// <summary>Находится ли игрок в зоне сдачи по геометрии.</summary>
        private bool IsPlayerInsideZone()
        {
            PlayerLoad load = playerLoad;
            if (load == null)
            {
                load = FindFirstObjectByType<PlayerLoad>();
            }

            if (load == null)
            {
                return false;
            }

            var zone = GetComponent<Collider>();
            if (zone == null)
            {
                return false;
            }

            Vector3 point = load.transform.position + Vector3.up * 0.5f;
            return zone.bounds.Contains(point);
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

            // Продажа не стартует мгновенно: первая доска уйдёт через `sellCooldown`,
            // как и все последующие. Таймер запускается с нуля при входе.
            sellTimer = 0f;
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

        /// <summary>Отправляет награду на зону выдачи монет.</summary>
        public void AddCoins(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            if (coinPickupSpot != null)
            {
                coinPickupSpot.Deposit(amount);
            }

            CoinsChanged?.Invoke(PendingCoins);
        }

        /// <summary>Привязывает зону выдачи монет.</summary>
        public void SetCoinPickupSpot(CoinPickupSpot spot)
        {
            coinPickupSpot = spot;
        }

        private void RefreshCoins()
        {
            if (coinStack != null) coinStack.SetCount(PendingCoins);
        }

        /// <summary>Цена одного предмета для этого спота.</summary>
        public int Price => config == null ? 0 : (sellsType == LoadItemType.Boards ? config.boardPrice : config.pricePerLog);

        private void Paint(Color color)
        {
            // Подсветка отключена: у спота есть объёмная модель, красить её целиком неправильно
        }
    }
}
