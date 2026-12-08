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
        [SerializeField] private Renderer spotVisual;
        [SerializeField] private StackDisplay logStack;
        [SerializeField] private Color idleColor = new Color(0.95f, 0.75f, 0.15f, 0.4f);
        [SerializeField] private Color activeColor = new Color(0.4f, 0.95f, 0.4f, 0.5f);

        private readonly List<GameObject> pendingLogs = new List<GameObject>();
        private readonly List<GameObject> readyBoards = new List<GameObject>();
        private float millTimer;
        private bool playerInside;

        /// <summary>Вызывается при изменении очереди пилорамы.</summary>
        public event Action Changed;

        public int PendingLogs => pendingLogs.Count;
        public int ReadyBoards => readyBoards.Count;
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

            RefreshStack();
            Changed?.Invoke();
            return count;
        }

        /// <summary>Собирает готовые доски в сумку игрока по действию взаимодействия.</summary>
        public int CollectBoards()
        {
            if (!playerInside || playerLoad == null)
            {
                return 0;
            }

            int collected = 0;
            while (readyBoards.Count > 0 && playerLoad.CanAccept(LoadItemType.Boards))
            {
                var board = readyBoards[readyBoards.Count - 1];
                readyBoards.RemoveAt(readyBoards.Count - 1);
                if (board != null) Destroy(board);

                if (playerLoad.TryAdd(LoadItemType.Boards, boardVisualPrefab))
                {
                    collected++;
                }
            }

            if (collected > 0) Changed?.Invoke();
            return collected;
        }

        private void Update()
        {
            if (config == null || pendingLogs.Count == 0)
            {
                return;
            }

            int capacity = config.millBoardCapacity;
            if (readyBoards.Count >= capacity)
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

        private void SpawnBoard()
        {
            GameObject visual = boardVisualPrefab != null
                ? Instantiate(boardVisualPrefab, boardStackRoot)
                : new GameObject("Board");

            visual.transform.localPosition = new Vector3(0f, 0.6f + readyBoards.Count * 0.06f, 0f);
            visual.transform.localRotation = Quaternion.identity;
            foreach (var col in visual.GetComponentsInChildren<Collider>()) col.enabled = false;
            readyBoards.Add(visual);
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
