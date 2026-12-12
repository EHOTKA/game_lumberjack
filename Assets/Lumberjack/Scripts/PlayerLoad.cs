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

        /// <summary>Шаг стопки в локальном пространстве сумки; фиксируется по первой единице серии.</summary>
        private float stackStep;

        /// <summary>Вызывается при изменении содержимого сумки.</summary>
        public event Action<int> Changed;

        public int Count => slots.Count;
        public int Capacity => config != null ? config.bagCapacity : 10;
        public bool IsFull => Count >= Capacity;
        public LoadItemType Type { get; private set; } = LoadItemType.None;

        private void Awake()
        {
            if (bagRoot == null) bagRoot = transform;

            // Сумка всегда стартует пустой: вычищаем визуалы, попавшие в сцену
            // без записи в slots (например, сохранённые вручную при отладке).
            ClearStrayVisuals();
        }

        /// <summary>Удаляет дочерние визуалы сумки, которые не отслеживаются в слотах.</summary>
        private void ClearStrayVisuals()
        {
            for (int i = bagRoot.childCount - 1; i >= 0; i--)
            {
                Transform child = bagRoot.GetChild(i);
                if (slots.Contains(child.gameObject))
                {
                    continue;
                }

                if (Application.isPlaying)
                {
                    Destroy(child.gameObject);
                }
                else
                {
                    DestroyImmediate(child.gameObject);
                }
            }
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

                // Шаг стопки фиксируется по первому предмету серии. Высота берётся из
                // локальных габаритов, а не из мирового AABB: сумка наклонена вместе
                // с костью, и мировой AABB у плоских досок завышается наклоном.
                if (stackStep <= 0f)
                {
                    // Зазор задаётся отдельно по типу груза: у плоских досок нужен
                    // заметный просвет, чтобы слои читались, а у толстых брёвен
                    // его достаточно минимального, иначе стопка разъезжается.
                    float gapFactor = type == LoadItemType.Boards ? 1.12f : 1.02f;
                    stackStep = BagItemThickness(visual) * gapFactor;
                }

                visual.transform.localPosition = SlotPosition(index, stackStep);
                foreach (var col in visual.GetComponentsInChildren<Collider>()) col.enabled = false;
            }

            slots.Add(visual);
            Type = type;
            Changed?.Invoke(Count);
            return true;
        }

        /// <summary>Убирает один предмет с вершины стопки. Возвращает true, если что-то убрано.</summary>
        public bool RemoveOne()
        {
            if (slots.Count == 0)
            {
                return false;
            }

            int last = slots.Count - 1;
            var visual = slots[last];
            slots.RemoveAt(last);
            if (visual != null) Destroy(visual);

            if (slots.Count == 0)
            {
                Type = LoadItemType.None;
                stackStep = 0f;
            }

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
            stackStep = 0f;
            Changed?.Invoke(Count);
            return count;
        }

        /// <summary>
        /// Вертикальный размер предмета в сумке.
        /// Для укладки берётся наименьший габарит, повёрнутый вертикально: предметы
        /// в сумке укладываются «плашмя», поэтому важна именно их толщина, а не
        /// раздутый наклоном сумки мировой AABB.
        /// </summary>
        private float BagItemThickness(GameObject visual)
        {
            var renderer = visual.GetComponentInChildren<Renderer>(true);
            if (renderer == null)
            {
                return 0.06f;
            }

            // Габариты с учётом масштаба, под которым предмет лежит в сумке.
            Vector3 lossy = visual.transform.lossyScale;
            Vector3 size = renderer.localBounds.size;
            Vector3 scaled = new Vector3(
                Mathf.Abs(size.x * lossy.x),
                Mathf.Abs(size.y * lossy.y),
                Mathf.Abs(size.z * lossy.z));

            // Наименьший габарит соответствует толщине лежащего предмета.
            float thin = Mathf.Min(scaled.x, Mathf.Min(scaled.y, scaled.z));
            return thin > 0.0001f ? thin : 0.06f;
        }

        /// <summary>
        /// Раскладка на спине: одна единица на ряд, ряды растут ВВЕРХ ровной стопкой.
        /// Без смещения по глубине, иначе предметы в стопке расходятся вперёд-назад.
        /// </summary>
        private Vector3 SlotPosition(int layer, float layerHeight)
        {
            return firstSlotLocalPosition + new Vector3(0f, layer * layerHeight, 0f);
        }
    }
}
