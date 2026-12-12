using UnityEngine;

namespace Lumberjack
{
    /// <summary>Все настраиваемые параметры геймплея (баланс правится без изменения кода).</summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "Lumberjack/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Персонаж")]
        [Tooltip("Скорость движения лесоруба, м/с")]
        public float moveSpeed = 4f;

        [Tooltip("Скорость поворота модели лицом по направлению движения, град/с")]
        public float turnSpeed = 720f;

        [Tooltip("Кулдаун между ударами топором, сек")]
        public float attackCooldown = 0.5f;

        [Tooltip("Радиус зоны взаимодействия перед лесорубом, м")]
        public float interactRadius = 1.8f;

        [Tooltip("Насколько вперёд от лесоруба смещён центр зоны взаимодействия, м")]
        public float interactForwardOffset = 0.8f;

        [Header("Дерево")]
        [Tooltip("Полная прочность дерева в единицах")]
        public float treeMaxHealth = 3f;

        [Tooltip("Сила одного удара топором")]
        public float hitStrength = 1f;

        [Tooltip("Время восстановления срубленного дерева, сек")]
        public float treeRespawnTime = 8f;

        [Tooltip("Сколько брёвен даёт одно срубленное дерево")]
        public int logsPerTree = 2;

        [Header("Бревно / Транспорт")]
        [Tooltip("Скорость движения брёвен по дорожке, м/с")]
        public float logSpeed = 3.5f;

        [Header("Сумка")]
        [Tooltip("Сколько брёвен помещается в сумку лесоруба")]
        public int bagCapacity = 10;

        [Tooltip("Начальная скорость полёта бревна к сумке, м/с")]
        public float logFlySpeed = 14f;

        [Header("Пилорама")]
        [Tooltip("Сколько секунд пилится одно бревно в доску")]
        public float boardMillTime = 5f;

        [Tooltip("Цена одной доски на споте продажи, монет")]
        public int boardPrice = 4;

        [Tooltip("Сколько готовых досок хранится на пилораме")]
        public int millBoardCapacity = 20;

        [Tooltip("Сколько брёвен максимум рисуется в стопке на пилораме")]
        public int millMaxVisible = 20;

        [Tooltip("Сколько досок максимум рисуется в стопке на споте продажи")]
        public int sellMaxVisible = 10;

        [Tooltip("Сколько монет максимум рисуется в стопке на споте продажи")]
        public int coinMaxVisible = 30;

        [Header("Продажа")]
        [Tooltip("Цена одного бревна, монет")]
        public int pricePerLog = 1;

        [Tooltip("Сколько секунд продаётся одна доска")]
        public float sellCooldown = 5f;

        [Header("Экономика")]
        [Tooltip("Стартовый баланс монет")]
        public int startingCoins = 0;
    }
}
