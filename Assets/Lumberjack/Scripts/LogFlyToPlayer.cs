using UnityEngine;

namespace Lumberjack
{
    /// <summary>Бревно, которое летит в сумку игрока после срубки дерева.</summary>
    public class LogFlyToPlayer : MonoBehaviour
    {
        private PlayerLoad target;
        private GameObject bagVisual;
        private Transform targetAnchor;
        private float speed;
        private float age;

        public void Init(PlayerLoad load, Transform anchor, float flySpeed, GameObject visualPrefab)
        {
            target = load;
            bagVisual = visualPrefab;
            targetAnchor = anchor;
            speed = flySpeed > 0f ? flySpeed : 14f;
            age = 0f;
        }

        private void Update()
        {
            if (target == null)
            {
                Destroy(gameObject);
                return;
            }

            age += Time.deltaTime;

            Vector3 destination = targetAnchor != null
                ? targetAnchor.position + targetAnchor.up * 0.4f
                : target.transform.position + Vector3.up * 0.5f;

            float step = speed * Time.deltaTime * Mathf.Clamp01(0.3f + age * 2f);
            transform.position = Vector3.MoveTowards(transform.position, destination, step);
            transform.Rotate(Vector3.up, 360f * Time.deltaTime, Space.World);

            if ((transform.position - destination).sqrMagnitude <= 0.04f)
            {
                target.TryAdd(LoadItemType.Logs, bagVisual);
                Destroy(gameObject);
            }
        }
    }
}
