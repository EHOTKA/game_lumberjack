# Design

## Context

Сейчас визуал героя — это инстанс `CesiumMan.gltf` (gltfast, Humanoid-риг отсутствует) в дочернем объекте `Model` у `LumberjackPlayer`. Ходьба — единственный клип `WalkController`, темп которого управляется параметром `Speed` из `CharacterAnimationDriver`. Удар — процедурный поворот узла `AxePivot` компонентом `LumberjackAnimator`, а сам топор — куб `AxeMesh`.

Новые ассеты:

| Ассет | Путь | Риг |
|---|---|---|
| Персонаж | `Assets/Blink/Art/Characters/LowPoly/FREE_HumanLowPoly/Prefabs_Humans/HumanMale_Character_FREE.prefab` | Humanoid (аватар из `HumanMale_Character.fbx`) |
| Клипы | `Assets/Blink/Art/Animations/Animations_Starter_Pack/**` | Humanoid, ретаргетятся на аватар персонажа |
| Топор | `Assets/Santutu/Assets/Beginner Axe/Prefabs/Axe.prefab` | статическая модель, без рига |

Кость правой кисти персонажа — `Wrist_R` внутри `Armature`.

См. `specs/player-movement` и `specs/player-character`.

## Goals / Non-Goals

**Goals:**
- В игре стоит новый гуманоидный персонаж вместо `CesiumMan`.
- Топор `Beginner Axe` держится в правой руке и движется вместе с рукой.
- Покой, движение и удар играются Humanoid-клипами с корректным переходом в покой/ходьбу после удара.
- Сумка и груз остаются привязанными к персонажу.

**Non-Goals:**
- Бег/спринт, прыжки, роллы и прочие клипы Starter Pack, не участвующие в игровой петле.
- Смена брони/одежды, настройка IK для точной хватки топора.
- Изменение баланса (скорости, урона, кулдауна).

## Decisions

### 1. Humanoid-ретаргет вместо процедурной анимации
Персонаж и клипы уже в формате Humanoid, поэтому новый `AnimatorController` напрямую ссылается на клипы Starter Pack, а аватар персонажа ретаргетит их. Альтернатива — переписать процедурную анимацию под скиннинг: бо́льше кода и менее читаемый результат.

### 2. Состояния Animator: `Idle` ↔ `Locomotion` + триггер `Attack`
- Параметр `Speed` (float) управляет переходом `Idle` → `Locomotion` при `Speed > 0.1` и обратно.
- `Locomotion` — клип `RunForward`, темп которого задаётся `Speed` (0..1, как и раньше), чтобы скорость анимации соответствовала движению.
- Параметр `Attack` (Trigger) из любого состояния переходит в `Attack` (клип `MeleeAttack_TwoHanded`, не зацикленный) и по `Has Exit Time` возвращается в `Locomotion` при `Speed > 0.1`, иначе в `Idle`.
- Root Motion выключен: движение выполняет `CharacterController` в `PlayerController`.

### 3. Топор как дочерний объект кости `Wrist_R`
Префаб `Axe.prefab` инстанцируется в сцену и родителем назначается `Wrist_R`, с локальными смещением/поворотом/масштабом под размер кисти. Так топор следует за анимацией бесплатно, без IK и скриптов. Альтернативы: IK-хватка (точнее, но сложнее) или отдельный «weapon bone» (требует правки скелета).

### 4. Замена `LumberjackAnimator` на тонкий драйвер
Новый `CharacterAnimatorDriver` на объекте модели: читает `PlayerController.PlanarSpeed` в параметр `Speed` и предоставляет `PlaySwing()`, выставляющий триггер `Attack`. `PlayerCombat` продолжает решать, было ли попадание, и вызывает драйвер — интерфейс `PlaySwing` сохраняется.

### 5. Сумка на скелете
`bagRoot` переносится на кость `Spine2_M` (область спины), слоты груза остаются локальными относительно неё. Скрипты `PlayerLoad` не меняются.

## Risks / Trade-offs

| Риск | Митигация |
|---|---|
| Клипы Starter Pack могут быть рассчитаны на другой масштаб | Проверка в Play Mode; при необходимости — масштаб корня модели |
| `MeleeAttack_TwoHanded` — двуручный замах, а топор в одной руке | Топор ставится на `Wrist_R`; клип двухручный, но рукоять удерживается правой рукой, поза читается как замах |
| Поворот топора в кисти зависит от ориентации скелета Blink | Подбор локальных `Rotation`/`Position`/`Scale` в сцене + проверка скриншотом |
| Триггер `Attack` теряется при быстром повторном нажатии | `LumberjackAnimator` уже блокировал движение на время замаха; кулдаун `PlayerCombat` не даёт нажатиям идти чаще |
| Старый `WalkController` остаётся в проекте | Не удаляем: используется как откат |

## Migration Plan

- Откат: вернуть инстанс `CesiumMan.gltf` в `Model`, вернуть `WalkController` и `LumberjackAnimator`, удалить `CharacterAnimatorDriver` и новый контроллер.
- Порядок применения: импорт/проверка материалов → замена модели → контроллер Animator → драйвер → топор в руке → сумка на скелете → проверка в Play Mode.
