using UnityEngine;
using UnityEngine.UI;

namespace Lumberjack
{
    /// <summary>HUD: баланс монет, содержимое сумки и прогресс пилорамы.</summary>
    public class HudController : MonoBehaviour
    {
        [SerializeField] private Wallet wallet;
        [SerializeField] private PlayerLoad playerLoad;
        [SerializeField] private MillSpot mill;
        [SerializeField] private Text coinsText;
        [SerializeField] private Text queueText;
        [SerializeField] private Text millText;
        [SerializeField] private Text spotCoinsText;
        [SerializeField] private SellSpot sellSpot;

        public int DisplayedCoins { get; private set; }
        public int DisplayedQueue { get; private set; }
        public string DisplayedLoadLabel { get; private set; } = string.Empty;
        public int PendingSpotCoins { get; private set; }

        private void Awake()
        {
            if (wallet == null) wallet = FindFirstObjectByType<Wallet>();
            if (playerLoad == null) playerLoad = FindFirstObjectByType<PlayerLoad>();
            if (mill == null) mill = FindFirstObjectByType<MillSpot>();
            if (sellSpot == null) sellSpot = FindFirstObjectByType<SellSpot>();
        }

        private void OnEnable()
        {
            if (wallet != null)
            {
                wallet.BalanceChanged += OnBalanceChanged;
                OnBalanceChanged(wallet.Balance);
            }

            if (playerLoad != null)
            {
                playerLoad.Changed += OnLoadChanged;
                OnLoadChanged(playerLoad.Count);
            }

            if (mill != null)
            {
                mill.Changed += RefreshMill;
                RefreshMill();
            }

            if (sellSpot != null)
            {
                sellSpot.CoinsChanged += OnSpotCoinsChanged;
                OnSpotCoinsChanged(sellSpot.PendingCoins);
            }
        }

        private void OnSpotCoinsChanged(int pending)
        {
            PendingSpotCoins = pending;
            if (spotCoinsText != null) spotCoinsText.text = "Монеты на споте: " + pending;
        }

        private void OnDisable()
        {
            if (wallet != null) wallet.BalanceChanged -= OnBalanceChanged;
            if (playerLoad != null) playerLoad.Changed -= OnLoadChanged;
            if (mill != null) mill.Changed -= RefreshMill;
            if (sellSpot != null) sellSpot.CoinsChanged -= OnSpotCoinsChanged;
        }

        private void OnBalanceChanged(int balance)
        {
            DisplayedCoins = balance;
            if (coinsText != null) coinsText.text = "Монеты: " + balance;
        }

        private void OnLoadChanged(int count)
        {
            DisplayedQueue = count;
            int capacity = playerLoad != null ? playerLoad.Capacity : count;
            DisplayedLoadLabel = DescribeLoad(playerLoad != null ? playerLoad.Type : LoadItemType.None, count, capacity);
            if (queueText != null) queueText.text = DisplayedLoadLabel;
        }

        private void RefreshMill()
        {
            if (millText == null) return;
            if (mill == null)
            {
                millText.text = string.Empty;
                return;
            }

            millText.text = "Пилорама: " + mill.PendingLogs + " в очереди, " + mill.ReadyBoards + " готово";
        }

        private static string DescribeLoad(LoadItemType type, int count, int capacity)
        {
            switch (type)
            {
                case LoadItemType.Logs:
                    return "В сумке: " + count + " / " + capacity + " брёвен";
                case LoadItemType.Boards:
                    return "В сумке: " + count + " / " + capacity + " досок";
                default:
                    return "В сумке: пусто (0 / " + capacity + ")";
            }
        }
    }
}
