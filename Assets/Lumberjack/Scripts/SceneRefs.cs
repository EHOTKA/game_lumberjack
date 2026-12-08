using System;
using UnityEngine;

namespace Lumberjack
{
    /// <summary>
    /// Ссылки на сценовые объекты, которые находят деревья и прочие системы.
    /// Статический экземпляр заполняется в Awake и не зависит от порядка объектов в сцене.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class SceneRefs : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private PlayerLoad playerLoad;
        [SerializeField] private SellSpot sellSpot;
        [SerializeField] private MillSpot millSpot;
        [SerializeField] private GameObject logPrefab;
        [SerializeField] private GameObject boardPrefab;

        private static SceneRefs instance;

        public GameConfig Config => config;
        public PlayerLoad PlayerLoad => playerLoad;
        public SellSpot SellSpot => sellSpot;
        public MillSpot MillSpot => millSpot;
        public GameObject LogPrefab => logPrefab;
        public GameObject BoardPrefab => boardPrefab;

        /// <summary>Возвращает ссылки сцены или null, если сцена не настроена.</summary>
        public static SceneRefs Get()
        {
            if (instance != null)
            {
                return instance;
            }

            instance = FindFirstObjectByType<SceneRefs>();
            return instance;
        }

        private void Awake()
        {
            instance = this;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        public void Configure(GameConfig gameConfig, PlayerLoad load, SellSpot spot, GameObject log, MillSpot mill = null, GameObject board = null)
        {
            if (gameConfig != null) config = gameConfig;
            if (load != null) playerLoad = load;
            if (spot != null) sellSpot = spot;
            if (log != null) logPrefab = log;
            if (mill != null) millSpot = mill;
            if (board != null) boardPrefab = board;
        }
    }
}
