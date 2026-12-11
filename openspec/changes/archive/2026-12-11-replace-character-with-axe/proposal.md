# Proposal

## Why

Лесоруб в игре — это примитивная glTF-модель `CesiumMan` без человеческого рига, а топор — процедурный куб на поворотном узле `AxePivot`. В проект загружены две готовые модели:

- `Assets/Blink/Art/Characters/LowPoly/FREE_HumanLowPoly` — гуманоидный персонаж с Humanoid-ригом и набором клипов `Animations_Starter_Pack` (Idle, Run, MeleeAttack_TwoHanded и др.);
- `Assets/Santutu/Assets/Beginner Axe` — статическая модель топора с материалами (рукоять + лезвие).

Сейчас модели не используются. Замена персонажа и постановка топора в руку сделают героя читаемым: видно человека в броне с настоящим топором, а не куб над безмолвным glTF-манекеном.

## What Changes

- Модель персонажа в сцене заменяется на `HumanMale_Character_FREE` (Blink LowPoly Human Male).
- Персонаж переводится на Humanoid-анимации: покой (`Idle`), бег/ходьба (`RunForward`), удар (`MeleeAttack_TwoHanded`).
- Топор `Beginner Axe` ставится в правую руку персонажа (кость `Wrist_R`) и следует за анимацией удара.
- Класс `LumberjackAnimator` (процедурное покачивание и поворот `AxePivot`) заменяется драйвером Animator-состояний; рубка по-прежнему определяется попаданием в дерево во время замаха.
- Сумка (`PlayerLoad`) привязывается к скелету персонажа, чтобы брёвна и доски на спине не отрывались при анимации.

## Capabilities

### New Capabilities
- `player-character`: модель персонажа, гуманоидный риг, анимации покоя/движения/удара и экипировка топора в руке.

### Modified Capabilities
- `player-movement`: уточняется, что за движение и удар отвечают Humanoid-клипы Animator, а не процедурная анимация примитивов.
- `log-carrying`: визуализация груза привязывается к скелету нового персонажа.

## Impact

- Сцена `LumberjackIdle`: дочерний объект `Model` (инстанс `CesiumMan.gltf`) заменяется инстансом префаба `HumanMale_Character_FREE`; `AxePivot`/`AxeMesh` удаляются, вместо них — топор на кости `Wrist_R`.
- Код: `LumberjackAnimator` заменяется компонентом `CharacterAnimatorDriver`; `PlayerCombat` вызывает `PlaySwing` через него.
- Ассеты: новый `AnimatorController` для персонажа; `Assets/Lumberjack/Models/WalkController.controller` перестаёт использоваться.
- Интерфейс, экономика и игровая петля не меняются.
