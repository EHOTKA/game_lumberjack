using UnityEngine;

namespace Lumberjack
{
    /// <summary>Зона выдачи пилорамы: копит готовые доски и отдаёт их игроку при подходе.</summary>
    public class MillPickupSpot : PickupSpot
    {
        [SerializeField] private PlayerLoad playerLoad;
        [SerializeField] private GameObject boardVisualPrefab;

        /// <summary>Готовые доски ждут подбора.</summary>
        public int ReadyBoards => Pending;

        public void SetRefs(PlayerLoad load, GameObject boardPrefab, StackDisplay display = null)
        {
            if (playerLoad == null) playerLoad = load;
            if (boardVisualPrefab == null && boardPrefab != null) boardVisualPrefab = boardPrefab;
            if (display != null) SetStack(display);
        }

        protected override bool CanReceive()
        {
            PlayerLoad load = ResolveLoad();
            return load != null && load.CanAccept(LoadItemType.Boards);
        }

        protected override int TakeForPlayer(int amount)
        {
            PlayerLoad load = ResolveLoad();
            if (load == null)
            {
                return 0;
            }

            int given = 0;
            for (int i = 0; i < amount; i++)
            {
                if (!load.CanAccept(LoadItemType.Boards))
                {
                    break;
                }

                if (!load.TryAdd(LoadItemType.Boards, boardVisualPrefab))
                {
                    break;
                }

                given++;
            }

            return given;
        }

        private PlayerLoad ResolveLoad()
        {
            if (playerLoad == null) playerLoad = FindFirstObjectByType<PlayerLoad>();
            return playerLoad;
        }
    }
}
