using UnityEngine;

namespace Lumberjack
{
    /// <summary>
    /// Бревно после срубки: летит на землю и лежит там, пока игрок не подойдёт
    /// с пустой сумкой. Если сумка занята, брёвна не пропадают.
    /// </summary>
    public class LogFlyToPlayer : MonoBehaviour
    {
        [Tooltip("Радиус, в котором лежащее бревно подбирается автоматически, м")]
        [SerializeField] private float pickupRadius = 1.4f;

        [Tooltip("Скорость падения на землю, м/с")]
        [SerializeField] private float dropSpeed = 6f;

        [Tooltip("Высота, на которой бревно лежит на земле, м")]
        [SerializeField] private float restHeight = 0.13f;

        private PlayerLoad target;
        private GameObject bagVisual;
        private Transform targetAnchor;
        private float flySpeed;
        private float age;
        private bool landed;
        private bool flying;
        private Quaternion restRotation;
        private bool restRotationSet;

        /// <summary>Запускает падение на землю из точки спавна.</summary>
        public void Init(PlayerLoad load, Transform anchor, float speed, GameObject visualPrefab)
        {
            target = load;
            targetAnchor = anchor;
            bagVisual = visualPrefab;
            flySpeed = speed > 0f ? speed : 14f;
            age = 0f;
            landed = false;
            flying = false;

            // Бревно лежит на боку: сохраняем ориентацию префаба (меш повёрнут на 90°),
            // иначе при приземлении оно встало бы на торец без учёта этой ориентации.
            restRotation = transform.rotation;
            restRotationSet = true;
        }

        private void Update()
        {
            if (landed)
            {
                // Страховка: если бревно оказалось выше земли (например, земля
                // нашлась позже или объект появился в воздухе), продолжаем опускать.
                Vector3 cur = transform.position;
                float restY = GroundY() + restHeight;
                if (cur.y - restY > 0.02f)
                {
                    landed = false;
                    flying = false;
                }
                else
                {
                    CheckPickup();
                    return;
                }
            }

            age += Time.deltaTime;

            // Бревно опускается на землю и остаётся там лежать.
            Vector3 pos = transform.position;
            float targetY = GroundY() + restHeight;
            pos.y = Mathf.MoveTowards(pos.y, targetY, dropSpeed * Time.deltaTime);
            transform.position = pos;
            transform.Rotate(Vector3.up, 120f * Time.deltaTime, Space.World);

            if (Mathf.Abs(transform.position.y - targetY) < 0.005f)
            {
                landed = true;
                SnapToGround();
            }
        }

        /// <summary>Высота земли под бревном.</summary>
        private float GroundY()
        {
            // Луч всегда из большой высоты: иначе он может не достать до земли
            // или зацепить саму коллизию бревна.
            RaycastHit hit;
            Vector3 origin = new Vector3(transform.position.x, transform.position.y + 20f, transform.position.z);
            if (Physics.Raycast(origin, Vector3.down, out hit, 200f, ~0, QueryTriggerInteraction.Ignore))
            {
                return hit.point.y;
            }

            return 0f;
        }

        /// <summary>Ставит бревно на землю, сохраняя его ориентацию «на боку».</summary>
        private void SnapToGround()
        {
            Vector3 pos = transform.position;
            pos.y = GroundY() + restHeight;
            transform.position = pos;

            if (restRotationSet)
            {
                // Оставляем прежнюю ориентацию, но случайно повёрнутую вокруг
                // вертикали — так лежащие брёвна не выглядят выставленными по линейке.
                Vector3 euler = restRotation.eulerAngles;
                transform.rotation = Quaternion.Euler(euler.x, transform.eulerAngles.y, euler.z);
            }
        }

        /// <summary>Автоматический подбор, когда игрок рядом и сумка может принять бревно.</summary>
        private void CheckPickup()
        {
            if (target == null)
            {
                return;
            }

            float dist = Vector3.Distance(transform.position, target.transform.position);
            if (dist > pickupRadius)
            {
                return;
            }

            if (flying)
            {
                FlyToBag();
                return;
            }

            // Сумка занята другим типом груза или полна — бревно продолжаёт лежать.
            if (!target.CanAccept(LoadItemType.Logs))
            {
                return;
            }

            flying = true;
        }

        /// <summary>Полёт из точки на земле в сумку игрока.</summary>
        private void FlyToBag()
        {
            Vector3 destination = targetAnchor != null
                ? targetAnchor.position + targetAnchor.up * 0.4f
                : target.transform.position + Vector3.up * 0.5f;

            float step = flySpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, destination, step);
            transform.Rotate(Vector3.up, 360f * Time.deltaTime, Space.World);

            if ((transform.position - destination).sqrMagnitude <= 0.04f)
            {
                // Уничтожаем только если бревно действительно попало в сумку.
                if (target.TryAdd(LoadItemType.Logs, bagVisual))
                {
                    Destroy(gameObject);
                }
                else
                {
                    // Место заняли, пока бревно летело: возвращаем его на землю.
                    flying = false;
                    SnapToGround();
                }
            }
        }
    }
}
