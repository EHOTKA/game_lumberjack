using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lumberjack
{
    /// <summary>Сумка лесоруба: слоты с грузом на спине, один тип груза за раз.</summary>
    public class PlayerLoad : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private Transform bagRoot;
        [SerializeField] private Vector3 firstSlotLocalPosition = new Vector3(0f, 0.15f, -0.32f);

        private readonly List<GameObject> slots = new List<GameObject>();

        /// <summary>Вызывается при изменении содержимого сумки.</summary>
        public event Action<int> Changed;

        public int Count => slots.Count;
        public int Capacity => config != null ? config.bagCapacity : 10;
        public bool IsFull => Count >= Capacity;
        public LoadItemType Type { get; private set; } = LoadItemType.None;

        private void Awake()
        {
            if (bagRoot == null) bagRoot = transform;
        }

        public void SetConfig(GameConfig gameConfig)
        {
            if (config == null) config = gameConfig;
        }

        public void SetBagRoot(Transform root)
        {
            if (root != null) bagRoot = root;
        }

        /// <summary>Может ли сумка принять предмет такого типа.</summary>
        public bool CanAccept(LoadItemType type)
        {
            if (type == LoadItemType.None || IsFull)
            {
                return false;
            }

            return Count == 0 || Type == type;
        }

        /// <summary>Пытается положить предмет в сумку. Возвращает false, если места нет или тип не совпадает.</summary>
        public bool TryAdd(LoadItemType type, GameObject visualPrefab)
        {
            if (!CanAccept(type))
            {
                return false;
            }

            int index = slots.Count;
            GameObject visual = null;
            if (visualPrefab != null)
            {
                visual = Instantiate(visualPrefab, bagRoot);

                // Сохраняем собственные пропорции каждого префаба (бревно, доска, монета)
                Vector3 sourceScale = visualPrefab.transform.localScale;
                float bagScale = type == LoadItemType.Boards ? 0.55f : 0.75f;

                visual.transform.localRotation = visualPrefab.transform.localRotation;
                visual.transform.localScale = sourceScale * bagScale;

                // Высота стопки берётся из реального размера предмета, поэтому
                // предметы лежат целиком и не перекрывают друг друга
                float itemHeight = BagItemHeight(visual);
                // Зазор между слоями, чтобы каждая единица читалась отдельно
                float gap = type == LoadItemType.Boards ? itemHeight * 0.8f : 0.02f;
                float layerHeight = itemHeight + gap;

                visual.transform.localPosition = SlotPosition(index, layerHeight);
                foreach (var col in visual.GetComponentsInChildren<Collider>()) col.enabled = false;
            }

            slots.Add(visual);
            Type = type;
            Changed?.Invoke(Count);
            return true;
        }

        /// <summary>Забирает весь груз. Возвращает число предметов.</summary>
        public int TakeAll()
        {
            int count = slots.Count;
            foreach (var visual in slots)
            {
                if (visual != null) Destroy(visual);
            }

            slots.Clear();
            Type = LoadItemType.None;
            Changed?.Invoke(Count);
            return count;
        }

        /// <summary>Высота предмета в сумке по его реальным габаритам.</summary>
        private float BagItemHeight(GameObject visual)
        {
            var renderer = visual.GetComponentInChildren<Renderer>(true);
            return renderer != null ? renderer.bounds.size.y : 0.06f;
        }

        /// <summary>
        /// Раскладка на спине: одна единица на ряд, ряды растут ВВЕРХ на высоту предмета.
        /// Ширина слота берётся из размера префаба, поэтому предметы не перекрывают друг друга.
        /// </summary>
        private Vector3 SlotPosition(int layer, float layerHeight)
        {
            Vector3 basePosition = firstSlotLocalPosition
                                   + new Vector3(0f, layer * layerHeight, 0f);

            // Небольшой сдвиг по глубине через ряд, чтобы стопка читалась поштучно
            if (layer > 0)
            {
                basePosition.z += (layer % 2 == 0 ? 0.012f : -0.012f);
            }

            return basePosition;
        }
    }
}
