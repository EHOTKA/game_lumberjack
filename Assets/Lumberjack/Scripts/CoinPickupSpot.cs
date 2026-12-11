using UnityEngine;

namespace Lumberjack
{
    /// <summary>Зона выдачи монет: копит награду за проданное и зачисляет её игроку при подходе.</summary>
    public class CoinPickupSpot : PickupSpot
    {
        [SerializeField] private Wallet wallet;

        /// <summary>Монеты, ждущие подбора.</summary>
        public int ReadyCoins => Pending;

        public void SetWallet(Wallet walletRef, StackDisplay display = null)
        {
            if (wallet == null) wallet = walletRef;
            if (display != null) SetStack(display);
        }

        protected override bool CanReceive()
        {
            return ResolveWallet() != null && Pending > 0;
        }

        protected override int TakeForPlayer(int amount)
        {
            Wallet target = ResolveWallet();
            if (target == null || amount <= 0)
            {
                return 0;
            }

            target.Add(amount);
            return amount;
        }

        private Wallet ResolveWallet()
        {
            if (wallet == null) wallet = FindFirstObjectByType<Wallet>();
            return wallet;
        }
    }
}
