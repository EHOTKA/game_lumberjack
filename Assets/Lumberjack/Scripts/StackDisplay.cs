using System.Collections.Generic;
using UnityEngine;

namespace Lumberjack
{
    /// <summary>
    /// Стопка визуальных предметов на споте: один предмет на одну единицу материала.
    /// Пул фиксированной длины — лишние очереди учитываются логикой, но не отображаются.
    /// </summary>
    public class StackDisplay : MonoBehaviour
    {
        [SerializeField] private GameObject itemPrefab;
        [SerializeField] private int maxVisible = 20;
        [SerializeField] private Vector3 firstSlotLocalPosition = new Vector3(0f, 0.12f, 0f);
        [SerializeField] private Vector3 slotStep = new Vector3(0f, 0.16f, 0f);
        [SerializeField] private Vector3 slotJitter = new Vector3(0.06f, 0.03f, 0.06f);
        [SerializeField] private float rotationJitterDegrees = 18f;

        private readonly List<GameObject> pool = new List<GameObject>();
        private int currentCount = -1;

        public int VisibleCount => Mathf.Max(0, currentCount);
        public int MaxVisible => maxVisible;

        private void Awake()
        {
            EnsurePool();
            SetCount(0);
        }

        public void Configure(GameObject prefab, int limit)
        {
            itemPrefab = prefab;
            maxVisible = Mathf.Max(1, limit);
            if (isActiveAndEnabled)
            {
                EnsurePool();
                ForceRefresh();
            }
        }

        private void EnsurePool()
        {
            if (itemPrefab == null || pool.Count >= maxVisible)
            {
                return;
            }

            // Кэш позиций строится один раз; объекты переиспользуются
            while (pool.Count < maxVisible)
            {
                int index = pool.Count;
                var item = Instantiate(itemPrefab, transform);
                item.name = itemPrefab.name + "_" + index;
                item.transform.localPosition = SlotPosition(index);
                item.transform.localRotation = Quaternion.Euler(
                    0f,
                    Random.Range(-rotationJitterDegrees, rotationJitterDegrees),
                    Random.Range(-4f, 4f));
                foreach (var col in item.GetComponentsInChildren<Collider>()) col.enabled = false;
                pool.Add(item);
            }
        }

        private Vector3 SlotPosition(int index)
        {
            // Кладём по 2 предмета в ряд и смещаем каждый ряд вверх.
            // Предметы разных рядов могут быть смещены по Z, чтобы стопка читалась как пирамида.
            int perLayer = 2;
            int layer = index / perLayer;
            int column = index % perLayer;

            float side = (column == 0) ? -1f : 1f;
            float lateral = side * (slotJitter.x * 0.6f);
            float depth = (layer % 2 == 0) ? -slotJitter.z : slotJitter.z;

            return firstSlotLocalPosition
                   + new Vector3(lateral, 0f, depth)
                   + slotStep * layer;
        }

        /// <summary>Показывает указанное число предметов в стопке.</summary>
        public void SetCount(int count)
        {
            count = Mathf.Clamp(count, 0, pool.Count);
            if (count == currentCount)
            {
                return;
            }

            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i] != null)
                {
                    pool[i].SetActive(i < count);
                }
            }

            currentCount = count;
        }

        private void ForceRefresh()
        {
            int keep = Mathf.Max(0, currentCount);
            currentCount = -1;
            SetCount(keep);
        }
    }
}
