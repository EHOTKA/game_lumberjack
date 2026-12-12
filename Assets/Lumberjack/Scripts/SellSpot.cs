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

        /// <summary>Доски, уже забранные из сумки и ждущие выплаты по одной.</summary>
        private int queuedBoards;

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
        /// Забирает весь товар из сумки при входе в зону и затем выплачивает его
        /// по одной единице с интервалом `sellCooldown`.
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

            if (!playerInside || wallet == null || config == null)
            {
                sellTimer = 0f;
                return;
            }

            // Сумка опустошается сразу, как только игрок подошёл с товаром.
            TakeFromBagIfNeeded();

            if (queuedBoards <= 0)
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

        /// <summary>Забирает весь подходящий товар из сумки в очередь на выплату.</summary>
        private void TakeFromBagIfNeeded()
        {
            if (queuedBoards > 0 || playerLoad == null)
            {
                return;
            }

            if (playerLoad.Type != sellsType || playerLoad.Count <= 0)
            {
                return;
            }

            queuedBoards = playerLoad.TakeAll();
            if (queuedBoards <= 0)
            {
                return;
            }

            AudioManager.Get()?.PlayDeposit(transform.position + Vector3.up * 0.8f);

            // Сданное сразу показывается на тележке и затем плавно убирается.
            shownDelivered = queuedBoards;
            settleTimer = settleSeconds;
            if (deliveredStack != null) deliveredStack.SetCount(shownDelivered);
        }

        /// <summary>Выплачивает одну единицу из очереди: монеты появляются на зоне выдачи.</summary>
        private bool SellOne()
        {
            if (queuedBoards <= 0)
            {
                return false;
            }

            queuedBoards--;
            SoldTotal += 1;

            // Награда не начисляется сразу: появляются монеты, которые игрок подбирает
            AddCoins(Price);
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

            // Сумка опустошается в первом же кадре внутри зоны (UpdateSelling),
            // а выплата идёт по одной доске с интервалом `sellCooldown`.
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
