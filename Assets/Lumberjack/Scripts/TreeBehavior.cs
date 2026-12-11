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
        private Coroutine shakeRoutine;
        private Vector3 trunkScale;
        private Vector3 leavesScale;
        private Vector3 leavesBasePosition;
        private Quaternion leavesBaseRotation;
        private Collider stumpCollider;
        private bool stumpColliderWasEnabled;

        [Header("Тряска при ударе")]
        [Tooltip("Длительность тряски дерева после удара, сек")]
        [SerializeField] private float shakeDuration = 0.35f;

        [Tooltip("Амплитуда смещения ствола при тряске, м")]
        [SerializeField] private float shakeAmplitude = 0.09f;

        [Tooltip("Амплитуда покачивания ствола при тряске, градусы")]
        [SerializeField] private float shakeTilt = 4f;

        /// <summary>Вызывается при срубке.</summary>
        public event Action<TreeBehavior> ChoppedDown;

        public bool IsChoppedDown => choppedDown;
        public float CurrentHealth => currentHealth;
        public float MaxHealth => config != null ? config.treeMaxHealth : 3f;

        /// <summary>Сколько ударов выдержит дерево при текущей силе удара.</summary>
        public int MaxHits => Mathf.Max(1, Mathf.CeilToInt(MaxHealth / Mathf.Max(0.0001f, config != null ? config.hitStrength : 1f)));

        private void Awake()
        {
            currentHealth = MaxHealth;
            if (trunk == null) trunk = transform;
            if (leaves == null) leaves = transform.Find("Leaves");
            if (trunk != null) trunkScale = trunk.localScale;
            if (leaves != null)
            {
                leavesScale = leaves.localScale;
                leavesBasePosition = leaves.localPosition;
                leavesBaseRotation = leaves.localRotation;
            }
            stumpCollider = trunk != null ? trunk.GetComponent<Collider>() : GetComponent<Collider>();
            if (stumpCollider != null)
            {
                stumpColliderWasEnabled = stumpCollider.enabled;
            }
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
            bool willFall = currentHealth <= 0f;
            if (willFall)
            {
                currentHealth = 0f;
                ChopDown();
            }
            else
            {
                Shake();
            }

            return true;
        }

        /// <summary>Короткая тряска дерева после удара, если оно ещё не срублено.</summary>
        private void Shake()
        {
            if (shakeRoutine != null)
            {
                StopCoroutine(shakeRoutine);
            }

            shakeRoutine = StartCoroutine(ShakeRoutine());
        }

        private System.Collections.IEnumerator ShakeRoutine()
        {
            if (leaves == null)
            {
                shakeRoutine = null;
                yield break;
            }

            Vector3 leavesBasePos = leavesBasePosition;
            Quaternion leavesBaseRot = leavesBaseRotation;

            float t = 0f;
            float duration = Mathf.Max(0.01f, shakeDuration);
            while (t < duration)
            {
                t += Time.deltaTime;
                // Затухающие колебания: частота растёт, амплитуда падает к нулю.
                float k = 1f - Mathf.Clamp01(t / duration);
                float damping = k * k;
                float phase = t * Mathf.PI * 14f;
                float offset = Mathf.Sin(phase) * shakeAmplitude * damping;
                float tilt = Mathf.Sin(phase * 0.5f) * shakeTilt * damping;

                leaves.localPosition = leavesBasePos + new Vector3(offset, 0f, 0f);
                leaves.localRotation = leavesBaseRot * Quaternion.Euler(0f, 0f, tilt);
                yield return null;
            }

            leaves.localPosition = leavesBasePos;
            leaves.localRotation = leavesBaseRot;
            shakeRoutine = null;
        }

        private void ChopDown()
        {
            if (choppedDown)
            {
                return;
            }

            choppedDown = true;

            if (shakeRoutine != null)
            {
                StopCoroutine(shakeRoutine);
                shakeRoutine = null;
            }
            if (leaves != null)
            {
                leaves.localPosition = leavesBasePosition;
                leaves.localRotation = leavesBaseRotation;
                leaves.gameObject.SetActive(false);
            }
            if (trunk != null) trunk.localScale = new Vector3(trunkScale.x, trunkScale.y * 0.25f, trunkScale.z);

            // Пенёк остаётся декорацией: его коллайдер отключён, иначе невидимая капсула
            // высотой с дерево перекрывает обзор камере и выталкивает персонажа.
            if (stumpCollider != null) stumpCollider.enabled = false;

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

            int count = gameConfig != null ? gameConfig.logsPerTree : 2;
            float flySpeed = gameConfig != null ? gameConfig.logFlySpeed : 14f;

            for (int i = 0; i < count; i++)
            {
                // Брёвна выпадают всегда: если сумка занята, они падают на землю
                // и лежат там, пока игрок не подойдёт с пустой сумкой.
                // Разносим точки спавна по кругу вокруг пня, чтобы брёвна
                // не ложились друг на друга и их было видно по отдельности.
                float angle = (360f / Mathf.Max(1, count)) * i + UnityEngine.Random.Range(-12f, 12f);
                float radius = 0.55f + UnityEngine.Random.Range(-0.08f, 0.1f);
                Vector3 offset = new Vector3(
                    Mathf.Cos(angle * Mathf.Deg2Rad) * radius,
                    0f,
                    Mathf.Sin(angle * Mathf.Deg2Rad) * radius);

                Vector3 spawn = transform.position + offset + Vector3.up * (1.2f + i * 0.15f);

                // Ориентацию берём из префаба (бревно лежит на боку), а не из дерева:
                // переданный поворот перезаписал бы её и бревно встало бы на торец.
                var log = Instantiate(logPrefab, spawn, logPrefab.transform.rotation);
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
                leaves.localPosition = leavesBasePosition;
                leaves.localRotation = leavesBaseRotation;
            }
            if (trunk != null) trunk.localScale = trunkScale;
            if (stumpCollider != null) stumpCollider.enabled = stumpColliderWasEnabled;
            respawnRoutine = null;
        }
    }
}
