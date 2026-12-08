using System;
using UnityEngine;

namespace Lumberjack
{
    /// <summary>Дерево: прочность, срубка, восстановление по таймеру.</summary>
    [DefaultExecutionOrder(-50)]
    public class TreeBehavior : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private Transform trunk;
        [SerializeField] private Transform leaves;

        private float currentHealth;
        private bool choppedDown;
        private Coroutine respawnRoutine;
        private Vector3 trunkScale;
        private Vector3 leavesScale;

        /// <summary>Вызывается при срубке.</summary>
        public event Action<TreeBehavior> ChoppedDown;

        public bool IsChoppedDown => choppedDown;
        public float CurrentHealth => currentHealth;
        public float MaxHealth => config != null ? config.treeMaxHealth : 3f;

        private void Awake()
        {
            currentHealth = MaxHealth;
            if (trunk == null) trunk = transform;
            if (leaves == null) leaves = transform.Find("Leaves");
            if (trunk != null) trunkScale = trunk.localScale;
            if (leaves != null) leavesScale = leaves.localScale;
        }

        public void SetConfig(GameConfig gameConfig)
        {
            if (config == null)
            {
                config = gameConfig;
                currentHealth = MaxHealth;
            }
        }

        /// <summary>Обрабатывает удар. Возвращает true, если удар засчитан.</summary>
        public bool TakeHit(float strength)
        {
            if (choppedDown)
            {
                return false;
            }

            currentHealth -= strength;
            if (currentHealth <= 0f)
            {
                currentHealth = 0f;
                ChopDown();
            }

            return true;
        }

        private void ChopDown()
        {
            if (choppedDown)
            {
                return;
            }

            choppedDown = true;

            if (leaves != null) leaves.gameObject.SetActive(false);
            if (trunk != null) trunk.localScale = new Vector3(trunkScale.x, trunkScale.y * 0.25f, trunkScale.z);

            SpawnLogs();
            ChoppedDown?.Invoke(this);

            if (respawnRoutine != null) StopCoroutine(respawnRoutine);
            respawnRoutine = StartCoroutine(RespawnAfterDelay());
        }

        /// <summary>Брёвна из награды дерева летят в сумку лесоруба.</summary>
        private void SpawnLogs()
        {
            var refs = SceneRefs.Get();
            GameObject logPrefab = refs != null ? refs.LogPrefab : null;
            GameConfig gameConfig = config != null ? config : (refs != null ? refs.Config : null);
            PlayerLoad load = refs != null ? refs.PlayerLoad : null;

            if (load == null)
            {
                load = FindFirstObjectByType<PlayerLoad>();
            }

            if (logPrefab == null || load == null)
            {
                Debug.LogWarning("TreeBehavior: нет префаба бревна или сумки игрока — срубка без трофеев.", this);
                return;
            }

            int count = gameConfig != null ? gameConfig.logsPerTree : 3;
            float flySpeed = gameConfig != null ? gameConfig.logFlySpeed : 14f;

            for (int i = 0; i < count; i++)
            {
                if (load.IsFull)
                {
                    break;
                }

                Vector3 spawn = transform.position + new Vector3(
                    UnityEngine.Random.Range(-0.3f, 0.3f),
                    1.2f + i * 0.2f,
                    UnityEngine.Random.Range(-0.3f, 0.3f));

                var log = Instantiate(logPrefab, spawn, transform.rotation);
                foreach (var col in log.GetComponentsInChildren<Collider>()) col.enabled = false;

                var fly = log.GetComponent<LogFlyToPlayer>();
                if (fly == null) fly = log.AddComponent<LogFlyToPlayer>();
                fly.Init(load, load.transform, flySpeed, logPrefab);
            }
        }

        private System.Collections.IEnumerator RespawnAfterDelay()
        {
            float delay = config != null ? config.treeRespawnTime : 8f;
            yield return new WaitForSeconds(delay);
            Restore();
        }

        /// <summary>Восстанавливает дерево к полной прочности и обычному виду.</summary>
        public void Restore()
        {
            choppedDown = false;
            currentHealth = MaxHealth;
            if (leaves != null)
            {
                leaves.gameObject.SetActive(true);
                leaves.localScale = leavesScale;
            }
            if (trunk != null) trunk.localScale = trunkScale;
            respawnRoutine = null;
        }
    }
}
