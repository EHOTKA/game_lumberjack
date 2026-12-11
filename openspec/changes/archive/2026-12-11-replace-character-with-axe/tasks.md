# Tasks

## 1. Подготовка ассетов персонажа и топора

- [x] 1.1 Убедиться, что `HumanMale_Character.fbx`, `Axe.fbx` и клипы Starter Pack импортированы без ошибок; проверить в консоли Unity отсутствие ошибок импорта.
- [x] 1.2 Убедиться, что материалы персонажа и топора корректно отображаются в URP. Материалы персонажа (`Armor`, `Body`, `Eyes`, `Hair`, `Underwear`) были на шейдере `Standard` и рендерились розовым — переведены на `Universal Render Pipeline/Lit` с сохранением текстур и цветов.

## 2. Замена модели персонажа в сцене

- [x] 2.1 Удалить инстанс `Model` (`CesiumMan.gltf`) из `LumberjackPlayer` в сцене `LumberjackIdle`.
- [x] 2.2 Добавить инстанс префаба `HumanMale_Character_FREE` дочерним объектом `CharacterModel`; локальная поза нулевая, ступни стоят на земле (CharacterController высотой 2).
- [x] 2.3 Проверить в Play Mode, что персонаж стоит на земле, двигается и поворачивается по направлению движения.

## 3. Контроллер анимаций

- [x] 3.1 Создать `Assets/Lumberjack/Models/LumberjackHumanoid.controller` с состояниями `Idle`, `Locomotion` (`RunForward`) и `Attack` (`MeleeAttack_TwoHanded`).
- [x] 3.2 Настроить параметры `Speed` (float) и `Attack` (trigger) и переходы: `Idle` ↔ `Locomotion` по `Speed`, `Any State` → `Attack` по `Attack`, `Attack` → `Idle`/`Locomotion` по `Has Exit Time` (0.92).
- [x] 3.3 Назначить контроллер в Animator модели; выключить Root Motion. Встроенный демо-контроллер `LowPolyHumanAnimator` (одно состояние `Idle`, без параметров) заменён.
- [x] 3.4 Реализовать `CharacterAnimatorDriver` (скорость в `Speed`, `PlaySwing` в триггер `Attack` с блокировкой движения на 0.85 с) и перенастроить `PlayerCombat` на него; компиляция без ошибок.
- [x] 3.5 Убрать `LumberjackAnimator` с `LumberjackPlayer` и удалить скрипт; процедурные покачивание/замах больше не выполняются. Также удалён неиспользуемый `CharacterAnimationDriver` и старый `WalkController`.

## 4. Топор в руке

- [x] 4.1 Добавить топор `Beginner Axe` дочерним объектом кости `Wrist_R`; подобраны локальные позиция, поворот и масштаб 0.85 (длина ~0.55 м) — рукоять в ладони, лезвие направлено вперёд.
- [x] 4.2 Удалить узел `AxePivot` и куб `AxeMesh` из сцены.
- [x] 4.3 Проверить в Play Mode, что топор в руке, следует за анимацией удара и не отстаёт при ходьбе.

## 5. Сумка на скелете

- [x] 5.1 Перенести узел `Bag` на кость `Spine2_M` (мир Y ≈ 2.30, за спиной), выровнять поворот по персонажу, обновить `firstSlotLocalPosition` на `(0, 0.06, -0.02)`.
- [x] 5.2 Проверить в Play Mode, что брёвна на спине укладываются стопкой от середины спины вверх и следуют за телом при движении и ударе.

## 6. Проверка и документация

- [x] 6.1 Пройдена проверка в Play Mode: Idle проигрывается, удар запускается и возвращает в покой, движение разблокируется автоматически, переход в `Locomotion` работает; ошибок в консоли нет.
- [x] 6.2 `openspec validate replace-character-with-axe --strict` проходит.

## Workflow follow-up

- Заархивировать change после проверки.
