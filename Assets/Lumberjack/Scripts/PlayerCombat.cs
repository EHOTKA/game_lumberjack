using UnityEngine;
using UnityEngine.InputSystem;

namespace Lumberjack
{
    /// <summary>Атака топором: ближайшее дерево в радиусе получает удар. Кулдаун между ударами.</summary>
    public class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private LumberjackAnimator animator;

        private InputAction attackAction;
        private float nextAttackTime;

        public TreeBehavior CurrentTarget { get; private set; }

        private void Awake()
        {
            if (animator == null) animator = GetComponent<LumberjackAnimator>();
            if (inputActions != null) attackAction = inputActions.FindAction("Attack", false);
        }

        public void SetConfig(GameConfig gameConfig)
        {
            if (config == null) config = gameConfig;
        }

        public void SetInputAsset(InputActionAsset asset)
        {
            if (inputActions == null && asset != null)
            {
                inputActions = asset;
                attackAction = inputActions.FindAction("Attack", false);
            }
        }

        private void OnEnable() => attackAction?.Enable();
        private void OnDisable() => attackAction?.Disable();

        private void Update()
        {
            if (attackAction == null || !attackAction.WasPressedThisFrame())
            {
                return;
            }

            if (Time.time < nextAttackTime)
            {
                return;
            }

            float cooldown = config != null ? config.attackCooldown : 0.5f;
            nextAttackTime = Time.time + cooldown;

            if (animator != null) animator.PlaySwing();

            TreeBehavior tree = FindTarget();
            CurrentTarget = tree;
            if (tree == null)
            {
                // Нет дерева рядом — собираем доски на пилораме или монеты на споте продажи
                bool collected = false;

                var mill = FindFirstObjectByType<MillSpot>();
                if (mill != null && mill.PlayerInside && mill.ReadyBoards > 0)
                {
                    collected |= mill.CollectBoards() > 0;
                }

                if (!collected)
                {
                    foreach (var spot in FindObjectsByType<SellSpot>(FindObjectsSortMode.None))
                    {
                        if (spot.PendingCoins > 0 && spot.CollectCoins() > 0)
                        {
                            break;
                        }
                    }
                }

                return;
            }

            float strength = config != null ? config.hitStrength : 1f;
            tree.TakeHit(strength);
        }

        private TreeBehavior FindTarget()
        {
            float radius = config != null ? config.interactRadius : 1.8f;
            float forwardOffset = config != null ? config.interactForwardOffset : 0.8f;
            Vector3 center = transform.position + transform.forward * forwardOffset + Vector3.up * 0.5f;

            var hits = Physics.OverlapSphere(center, radius, ~0, QueryTriggerInteraction.Collide);
            TreeBehavior best = null;
            float bestDist = float.MaxValue;
            foreach (var hit in hits)
            {
                var tree = hit.GetComponentInParent<TreeBehavior>();
                if (tree == null || tree.IsChoppedDown)
                {
                    continue;
                }

                float d = Vector3.Distance(transform.position, tree.transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = tree;
                }
            }

            return best;
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position + transform.forward * config.interactForwardOffset + Vector3.up * 0.5f, config.interactRadius);
        }
    }
}
