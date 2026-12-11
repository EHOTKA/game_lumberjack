using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lumberjack
{
    /// <summary>
    /// Пилорама: принимает брёвна от игрока, автоматически пилит их в доски
    /// и отдаёт готовые доски в сумку по действию взаимодействия.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class MillSpot : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private PlayerLoad playerLoad;
        [SerializeField] private GameObject boardVisualPrefab;
        [SerializeField] private Transform boardStackRoot;
        [SerializeField] private MillPickupSpot pickupSpot;
        [SerializeField] private Renderer spotVisual;
        [SerializeField] private StackDisplay logStack;
        [SerializeField] private Color idleColor = new Color(0.95f, 0.75f, 0.15f, 0.4f);
        [SerializeField] private Color activeColor = new Color(0.4f, 0.95f, 0.4f, 0.5f);

        private readonly List<GameObject> pendingLogs = new List<GameObject>();
        private float millTimer;
        private bool playerInside;

        /// <summary>Вызывается при изменении очереди пилорамы.</summary>
        public event Action Changed;

        public int PendingLogs => pendingLogs.Count;

        /// <summary>Готовые доски лежат на зоне выдачи.</summary>
        public int ReadyBoards => pickupSpot != null ? pickupSpot.ReadyBoards : 0;
        public bool PlayerInside => playerInside;

        private void Awake()
        {
            var trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
            // spotVisual не подхватывается автоматически: у модели станции много рендереров
            if (boardStackRoot == null) boardStackRoot = transform;
        }

        public void SetRefs(GameConfig gameConfig, PlayerLoad load, GameObject boardPrefab, Renderer visual, StackDisplay stack = null)
        {
            if (config == null) config = gameConfig;
            if (playerLoad == null) playerLoad = load;
            if (boardVisualPrefab == null) boardVisualPrefab = boardPrefab;
            if (visual != null) spotVisual = visual;
            if (stack != null) logStack = stack;
            RefreshStack();
        }

        private void Start()
        {
            RefreshStack();
        }

        /// <summary>Обновляет стопку брёвен на станции по текущей очереди.</summary>
        private void RefreshStack()
        {
            if (logStack != null) logStack.SetCount(pendingLogs.Count);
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
            UnloadLogs();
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

        /// <summary>Выгружает брёвна игрока на пилораму. Доски не трогает.</summary>
        public int UnloadLogs()
        {
            if (playerLoad == null || playerLoad.Type != LoadItemType.Logs || playerLoad.Count == 0)
            {
                return 0;
            }

            int count = playerLoad.TakeAll();
            for (int i = 0; i < count; i++)
            {
                pendingLogs.Add(null);
            }

            if (count > 0)
            {
                AudioManager.Get()?.PlayDeposit(transform.position + Vector3.up * 0.8f);
            }

            RefreshStack();
            Changed?.Invoke();
            return count;
        }

        private void Update()
        {
            if (config == null || pendingLogs.Count == 0)
            {
                return;
            }

            int capacity = config.millBoardCapacity;
            if (ReadyBoards >= capacity)
            {
                return;
            }

            millTimer += Time.deltaTime;
            if (millTimer < config.boardMillTime)
            {
                return;
            }

            millTimer = 0f;
            pendingLogs.RemoveAt(0);
            SpawnBoard();
            RefreshStack();
            Changed?.Invoke();
        }

        /// <summary>Готовая доска появляется на зоне выдачи рядом с пилорамой.</summary>
        private void SpawnBoard()
        {
            if (pickupSpot != null)
            {
                pickupSpot.Deposit(1);
                return;
            }

            Debug.LogWarning("MillSpot: не задана зона выдачи — доски некуда класть.", this);
        }

        /// <summary>Привязывает зону выдачи досок.</summary>
        public void SetPickupSpot(MillPickupSpot spot)
        {
            if (spot != null) pickupSpot = spot;
        }

        private void Paint(Color color)
        {
            // Подсветка отключена: у станции есть объёмная модель
        }

        /// <summary>Передвигает готовую доску на пилораме (для отладки и тестов).</summary>
        public int AddPendingForTest(int count)
        {
            for (int i = 0; i < count; i++) pendingLogs.Add(null);
            RefreshStack();
            Changed?.Invoke();
            return pendingLogs.Count;
        }
    }
}
