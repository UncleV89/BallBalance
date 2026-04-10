# Ball Balance Pillars — Полная документация проекта

## Цель проекта

**Ball Balance Pillars** — мобильная 3D-игра (Android/iOS) в жанре казуального раннера/баланса. Игрок управляет мячом (шаром), который катится по столбам (пиларам). Задача — докатить мяч до финишной зоны, не упав вниз. Столбы реагируют на нажатие игрока и поднимаются из глубины, создавая дорогу для мяча.

---

## Технологический стек

| Компонент | Технология |
|---|---|
| Движок | Unity (Universal Render Pipeline) |
| Язык | C# |
| Рендер | URP + Custom ShaderGraph шейдеры |
| Анимации | DOTween |
| Реклама | IronSource SDK |
| Аналитика | Firebase Analytics |
| Атрибуция | Adjust SDK |
| Сохранения | BinaryFormatter + JSON/XML (SaveServices) + UnityAtoms |
| UI | TextMeshPro, Unity UI Canvas |
| Шрифты | HexiRegular, MontecatiniPro-StrettoLight |

---

## Архитектура и основные сцены

### Сцены (Assets/Scenes/)

| Сцена | Назначение |
|---|---|
| `Menu.unity` | Главное меню с кнопкой Play и (в debug-билдах) входом в редактор уровней |
| `Level.unity` | Основная игровая сцена — загружает уровни по очереди из `SOLevelSequence` |
| `BaseLevel.unity` | Облегчённая сцена для тестирования из редактора уровней |
| `EditorScene.unity` | Сцена редактора уровней (MapEditor) |
| `LevelList.unity` | Сцена выбора уровня из списка созданных в редакторе |

### Поток сцен:
```
Menu → Level (цикл уровней из SOLevelSequence) → Menu
       ↓ (debug)
       EditorScene → BaseLevel → EditorScene
```

---

## Основные скрипты и архитектура

### Namespace: `MyGame`

Все основные игровые скрипты живут в пространстве имён `MyGame` и дочерних (`MyGame.GameElements`, `MyGame.UI`, `MyGame.Tutorial`, `MyGame.Analytics`, `MyGame.Ads`).

---

### Система событий (Actions.cs)

**Файл:** `Assets/Scripts/Actions.cs`

Централизованный хаб всех игровых событий через static `Action`. Все компоненты подписываются/отписываются в `OnEnable`/`OnDisable`.

| Событие | Назначение |
|---|---|
| `OnLevelInit` | Инициализация уровня |
| `OnLevelStarted` | Уровень начался |
| `OnLevelFailed` | Уровень проигран |
| `OnLevelWon` | Уровень пройден |
| `OnLevelRestarted` | Уровень перезапущен |
| `PauseGame` | Пауза (TimeScale = 0) |
| `UnpauseGame` | Снятие паузы |
| `OnDeath` | Смерть мяча (упал или застрял) |
| `OnReviveFinished` | Воскрешение завершено |
| `OnStartRevive` | Начало воскрешения |
| `OnLevelProgress25/50/75` | Прогресс уровня (для аналитики) |
| `ShowInterstial` | Показать Interstitial рекламу |
| `ShowRewardedVideo` | Показать Rewarded рекламу |
| `ShowRewardedVideoSuccess` | Rewarded реклама просмотрена |
| `NoRewardedVideoAvailable` | Rewarded недоступна |

---

### Менеджеры (Assets/Scripts/Managers/)

#### LevelManager.cs
**Главный менеджер геймплея.** Синглтон (`LevelManager.Instance`), прикреплён к `Managers/LevelManager` в сцене `Level`.

**Ответственность:**
- Загрузка и смена уровней (из `SOLevelSequence`)
- Создание мяча (`_ballPrefab`) на `BallStartingPoint` уровня
- Управление смертью/воскрешением/победой
- Пауза/анпауза (`Time.timeScale`)
- Циклическое повторение уровней при прохождении всех
- Привязка `SmoothCamera` к мячу
- Target FPS: 60

**Ключевые методы:**
- `StartLevel()` — загружает текущий уровень и создаёт мяч
- `Restart()` — перезапуск текущего уровня
- `NextLevel()` — увеличивает прогресс и загружает следующий уровень
- `Revive()` — воскрешение: пересоздаёт мяч на позиции последнего `PillarMain`
- `SwitchToLevel(int)` — ручное переключение уровня (только в debug)

#### BaseLevelManager.cs
Упрощённый менеджер для тестовой сцены `BaseLevel` — при смерти перезагружает уровень из LevelBuilder.

#### GameSession.cs
**Синглтон** (`DontDestroyOnLoad`). Управляет глобальной системой сохранений (`SaveCollectionSO`). Автоматически сохраняет при потере фокуса, паузе и выходе.

#### MenuManager.cs
Пустой менеджер для сцены меню (готов для расширения).

---

### Управление (Assets/Scripts/InputControl/)

#### Control.cs
**Прикреплён к камере.** Обрабатывает тач/мышь: преобразует позицию касания на экране в мировые координаты через Raycast на плоскость и перемещает туда невидимый `controller` (GameObject `_touchObj`). Столбы реагируют на расстояние до контроллера.

- `IsOn` — статический флаг включения/отключения управления (отключается при победе/проигрыше)
- Проекция ограничена по Y (`_yOffsetUp`, `_yOffsetDown`)

#### AccelerationFromInput.cs
**AccelerationFromInput** — через OnTriggerStay добавляет силу мячу при зажатом нажатии, толкая его от позиции контроллера. Также управляет громкостью AudioSource (звук качения).

---

### Игровые элементы (Assets/Scripts/GameElements/)

#### Ball/BallScript.cs
Главный скрипт мяча:
- При старте случайно выбирает одну из моделей мяча (`_balls[]`)
- Звуки столкновений (pitch/volume зависят от скорости столкновения)
- **Смерть при падении**: `position.y < _heightToDie` → `Actions.OnDeath` (вызывается ровно один раз благодаря `_isDead` флагу)
- **Смерть при застревании**: если мяч стоит неподвижно (`linearVelocity.sqrMagnitude < 0.05f`) дольше `_standingTimerThreshold` (0.7 сек.) и находится на `PillarStatic` → смерть
- Rigidbody и AudioSource кешируются в `Start()` для оптимизации

#### Ball/ReviveComponent.cs
Отслеживает позицию последнего `PillarMain`, через который прошёл мяч. При `OnStartRevive` LevelManager использует эту позицию для респавна мяча.

#### FinishBox.cs
Триггер финиша: при входе мяча вызывает `Actions.OnLevelWon` + вибрацию.

#### SpeedBooster.cs
Триггер-ускоритель: при входе мяча добавляет сильный импульс вперёд (Vector3.forward).

---

### Типы столбов (Pillars)

#### Pillar.cs (базовый класс)
- **Основная механика**: столб поднимается вверх по AnimationCurve когда контроллер (палец) рядом (`_distance <= 2.5`) и нажата кнопка мыши. Без нажатия — возвращается на стартовую позицию.
- **Подсветка (GlowLerping)**: emission цвет меняется в зависимости от расстояния до контроллера
- Параметр `_GrassRand` задаёт случайное смещение шейдера травы
- При столкновении с `Destroyer` тегом — включается гравитация и столб падает

#### PillarStatic.cs (наследник Pillar)
Статический столб — **не реагирует на нажатие**, только возвращается на начальную позицию. При близости к startPos становится kinematic для оптимизации. Создаёт "мёртвую зону" — если мяч стоит только на PillarStatic, он считается застрявшим.

#### PillarSlowFalling.cs (наследник Pillar)
Столб с замедленным падением — реагирует на нажатие как обычный, но при движении вниз скорость умножается на `fallingScale` (0.5), создавая эффект более медленного опускания.

#### PillarKiller.cs
Убивающий столб — при контакте мяча сразу вызывает `Actions.OnDeath`.

#### PillarTemp.cs
Временный столб — разрушается через `timeToDeath` секунд после контакта с мячом (уничтожает компоненты Pillar и PillarTemp).

#### PillarElevated.cs
Компонент для установки столба на другую высоту (Y позицию).

#### PillarAnchor.cs
Компонент деактивации — при падении ниже `heightToDisable` отключает объект. Активен только если нет компонента Pillar (для упавших столбов).

#### Randomizer.cs
Рандомизация столба при старте: случайный Y-офсет позиции и вращение (кратное 90°).

#### PillarLighting.cs
Более старая система освещения столбов — обновляет emission через SetColor для всех столбов по расстоянию.

---

### Эффекты (Assets/Scripts/GameElements/Effects/)

#### WinEffect.cs
Создаёт эффект победы (instanciирует `EffectPrefab` на позиции FinishBox при `OnLevelWon`).

#### DarkOut.cs
При смерти мяча анимирует затемнение материала через `DOColor(Color.black)`.

---

### Коллекционные предметы (Collects)

#### _Collect.cs (абстрактный базовый)
Подбираемый предмет — отключается при падении ниже `heightToDisable`, срабатывает триггер при контакте с Player → вызывает `OnCollectAction()`.

#### CollectScore.cs
Наследник `_Collect` — увеличивает статический счёт `_Collect.score` на `gainingScore`.

---

### Система UI (Assets/Scripts/UI/)

#### UIStateMachineController.cs
Стейт-машина UI с тремя состояниями:
- `Level` — игровой HUD
- `Win` — экран победы
- `Loss` — экран проигрыша

Каждое состояние реализует `IUIState` (OnEnter/OnExit), переключая панели.

#### LevelScreensController.cs
Контроллер для сцены Level — связывает UI с LevelManager. Управляет переключением панелей, кнопками рестарта, пропуска уровня (debug), ручного рестарта (с показом interstitial).

#### LevelUIState.cs / WinLevelState.cs / LostLevelState.cs
Конкретные реализации `IUIState` — показывают/скрывают свои панели. При выходе из Win/Lost состояний показывают Interstitial рекламу.

#### LevelNumberLabel.cs
Отображает номер текущего уровня через TextMeshPro.

#### NextLevelButton.cs
Кнопка "Следующий уровень" — вызывает `LevelManager.NextLevel()`.

#### ReviveButton.cs
Кнопка воскрешения — расходует один `_revivals` (IntVariable из UnityAtoms) и вызывает `Actions.OnStartRevive`.

#### SelectLevelController.cs
Debug-панель для ручного выбора уровня по номеру (только в debug-билдах).

#### MenuUIController.cs
Контроллер UI меню — кнопка Play загружает сцену "Level". Кнопка редактора скрыта в релизных билдах.

#### AdUnavailableLabel.cs, FPSCounter.cs, TutorialHoldButton.cs
Вспомогательные UI-компоненты.

---

### Система туториала (Assets/Scripts/Tutorial/)

#### TutorialStep.cs
Триггер-зона, показывающая UI-подсказку один раз. При входе мяча в триггер — ставит игру на паузу и создаёт UI prefab.

#### TutorialPanel.cs  
Постоянная панель-подсказка, привязанная к триггер-зоне. Скрывается при выходе мяча из зоны.

#### TutorialConstantInfo.cs
Информационная панель — показывается в триггер-зоне, ставит игру на паузу при отпускании пальца и показывает подсказку.

---

### Система сохранений

#### Система 1: SaveManagerPlayer (Legacy)
**Файл:** `Assets/Scripts/Utils/SaveManagerPlayer.cs`
- BinaryFormatter → `.gpr` файл в `Application.persistentDataPath`
- Хранит `GameProgress` (lastLevel, completedLevels)

#### Система 2: SaveServices + SaveCollectionSO (Новая)
**Файлы:** `Assets/Scripts/Utils/SaveLoad/`
- `IDataSaver` → интерфейс (JSON/XML)
- `SaveServices` — статический класс сохранения/загрузки
- `SaveCollectionSO` — ScriptableObject, управляющий коллекцией через UnityAtoms
- Автоматическое сохранение через `GameSession` (OnApplicationPause/Focus/Quit)

#### GameProgress.cs
Сериализуемый класс прогресса:
- `lastLevel` — номер последнего уровня
- `completedLevels` — Dictionary<string, bool>

---

### Система уровней

#### SOLevelSequence.cs
ScriptableObject (`Resources/LevelSequence`):
- `LevelFileNames` — список имён файлов уровней
- `LevelPrefabs` — список prefab-ов уровней в порядке прохождения

#### Карты (Prefabs/Levels/MainLevels/New/)
**84 карты-уровня** (Map 1 — Map 50 с вариациями). Каждый уровень — prefab с:
- Сеткой столбов (PillarMain, PillarStatic, PillarEnemy)
- BallStartingPoint
- FinishBox (финишная зона)
- Опциональные элементы: SpeedBooster, коллекционные предметы

#### PillarLifter.cs
**Оптимизатор столбов.** Singleton, управляет видимостью и активностью столбов:
- Столбы организованы в строки (rows) по `width` столбов
- Эллиптическая зона вокруг мяча — столбы в зоне активны, вне зоны — падают
- Параболическая "зона предвидения" — столбы впереди мяча остаются активными
- При активации строки вызывает `CollectDropper.Drop()` для коллекционных предметов

#### CollectDropper.cs
Управляет активацией коллекционных предметов при активации столбов.

---

### Реклама (Assets/Scripts/Ads/)

#### IronSourceManager.cs
Полная интеграция IronSource SDK:
- Interstitial — показываются по событию `ShowInterstial` (при переходе между уровнями)
- Rewarded Video — показываются по событию `ShowRewardedVideo` (для воскрешений)
- App Key настроен для Android

#### WatchRewardedAndAddRevivesAction.cs
AtomAction (UnityAtoms) — при просмотре rewarded видео добавляет `_revivesToAdd` (5) воскрешений в IntVariable.

---

### Аналитика (Assets/Scripts/Analytics/)

#### FirebaseSetup.cs
Интеграция Firebase Analytics. Отправляет события:
- `level_start` (LevelName)
- `level_finished` (LevelName)
- `level_failed` (LevelName)
- `level_restarted` (LevelName)
- `revived` (LevelName)

#### AnalyticsManager.cs
Singleton для менеджера аналитики (`DontDestroyOnLoad`).

---

### Камера

#### SmoothCamera.cs
Плавное следование камеры за мячом по оси Z с Lerp. Позиция x/y фиксирована.

#### CameraScaler.cs
Адаптация камеры под разные соотношения экранов (аналог Canvas Scaler для камеры). Поддерживает ConstantWidth, ConstantHeight, MatchWidthOrHeight, Expand, Shrink.

---

### Утилиты (Assets/Scripts/Utils/)

| Файл | Назначение |
|---|---|
| `Helper.cs` | Поиск компонентов во всей активной сцене |
| `FPSDisplay.cs` | Отображение FPS на экране |
| `TextLabelUpdater.cs` | Автообновление текстовых меток |
| `CommandManager.cs` | Менеджер команд |
| `SceneObjectLister.cs` | Листинг объектов в сцене |

---

### Редактор уровней (Assets/MapEditor/)

Полноценный кастомный редактор для создания уровней в Unity:

| Папка | Содержимое |
|---|---|
| `Scripts/` | Логика редактора (LevelBuilder, SaveManagerEditor, Level.cs) |
| `EditorUI/` | UI интерфейс редактора |
| `LevelBuilder/` | Компоненты конструктора уровней |
| `LevelEditor/` | Дополнительные скрипты редактора |
| `Materials/` | Материалы для предпросмотра |
| `Sprites/` | Иконки и спрайты редактора |
| `Scenes/` | Сцены редактора |

#### Level.cs (MapEditor/Scripts/)
Сериализуемый класс данных уровня — хранит параметры столбов и объектов для редактора.

#### SaveManagerEditor.cs
Сохранение/загрузка уровней из редактора.

---

## Ресурсы (Assets)

### Модели (Assets/Models/)

#### Мячи (Models/Balls/) — 11 скинов:
| Имя | Описание |
|---|---|
| BaseBall | Бейсбольный мяч |
| BasketBall | Баскетбольный мяч |
| BraiBall | Мяч-мозг |
| DiscoBall | Дискотечный шар |
| GolfBall | Мяч для гольфа |
| PentaBall | Пентагональный мяч |
| RockBall | Каменный шар (основной) |
| SoccerBall | Футбольный мяч |
| TennisBall | Теннисный мяч |
| VolleyBall | Волейбольный мяч |
| WoodStickBall | Деревянный шар |

#### Столбы (Models/Pillars/)
- `PillarMain` — основной (реагирует на нажатие)
- `PillarStatic` — статический (не реагирует)
- `PillarEnemy` — враждебный (убивает)

#### Другие модели
- `Clouds.fbx` — облака
- `Finish/` — объекты финиша с анимацией и volumetric light
- `Collects/Crystal/` — коллекционный кристалл

---

### Звуки (Assets/Sounds/)

| Папка | Содержимое |
|---|---|
| `Ball/` | Звуки ударов мяча (Kick1-2.wav, RockHit1-4.mp3) |
| `Environment/` | Ветер |
| `Finish/` | Звуки победы, бонусов, магические эффекты |
| `Magic/` | Магические/эфирные эффекты |
| Корень | `Ball Balance Pillars.mp3` (фоновая музыка), `Rolling Rock.mp3` (звук качения) |

---

### Шейдеры (Assets/Shaders/)

| Шейдер | Назначение |
|---|---|
| `ToonShading.shadergraph` | Toon-стилизация (+ `ToonRamp.hlsl`) |
| `GrassWithFog.shadergraph` | Шейдер травы с туманом (для столбов) |
| `Fog.shadergraph` | Эффект тумана |
| `FogSurface.shadergraph` | Поверхностный туман |
| `Clouds.shadergraph` | Шейдер облаков |
| `EmissionWithFog 1.shadergraph` | Emission с туманом |
| `Skybox_Mat.mat` | Материал скайбокса |

---

### Префабы (Assets/Prefabs/)

| Папка | Содержимое |
|---|---|
| `GameElements/Balls/` | RockBall.prefab |
| `GameElements/Pillars/` | PillarMain, PillarStaticHigh/Low, PillarEnemy, FinishBoxFX |
| `GameElements/` | FinishBox, SpeedBooster, WinEffect, Clouds |
| `Control/` | BallPointFocus, LevelLoader, controller |
| `Managers/` | BaseLevelManager, MenuManagers, Level/ |
| `UI/` | Main Camera, Tutorial.prefab, BaseLevel/, Level/, MenuLevel/ |
| `Levels/MainLevels/` | 84+ карт уровней (Map 1 — Map 50 с вариациями) |
| `Levels/MainLevels/New/` | Новые карты |
| `Tutorial/` | Коллайдеры и панели туториала |

---

### Материалы (Assets/Materials/)

- `FogMat.mat`, `FogMat 1.mat`, `FogMat 2.mat` — материалы тумана  
- `Pillars.physicMaterial` — физический материал столбов

---

### Пакеты и настройки

#### Настройки рендера (Assets/Settings/)
- 3 профиля качества URP: Low, Medium, High
- Forward Renderer с Post Processing
- `google-services.json` — конфигурация Firebase

#### Сторонние пакеты
| Пакет | Назначение |
|---|---|
| Adjust SDK | Атрибуция |
| Firebase | Аналитика |
| IronSource | Реклама (Interstitial + Rewarded) |
| DOTween | Анимации |
| TextMesh Pro | UI текст |
| UnityAtoms | Реактивные переменные, events, SO-архитектура |
| ExternalDependencyManager | Управление зависимостями Android/iOS |
| CameraScaler | Адаптация камеры под экраны |

---

## Данные (Assets/Data/)

- `Ads/` — конфигурация рекламы
- `Save/` — конфигурация сохранений
- `RemainingRevivesIntVariable.asset` — UnityAtoms IntVariable: количество оставшихся воскрешений

---

## Игровой цикл (Game Loop)

```
1. Запуск → Menu (MenuUIController)
2. Нажатие Play → загрузка сцены "Level"
3. LevelManager.Start() → StartLevel()
   a. Загрузка GameProgress из SaveManagerPlayer
   b. Определение текущего уровня (_currentLevelNumber)
   c. Инстанцирование Level Prefab
   d. Инстанцирование мяча на BallStartingPoint
   e. Привязка камеры к мячу
   f. UI → LevelPanel
   g. Событие OnLevelStarted (Firebase logging)

4. Геймплей:
   - Игрок нажимает на экран → Control перемещает controller
   - Pillar.PillarsMoving() → столбы поднимаются рядом с controller
   - Мяч катится по столбам к FinishBox
   - PillarLifter оптимизирует: столбы далеко от мяча падают

5. Победа: мяч входит в FinishBox
   → Actions.OnLevelWon
   → WinEffect, виброотклик
   → WinPanel UI (кнопка Next Level)
   → Interstitial реклама

6. Поражение: мяч падает (y < heighToDie) или застревает
   → Actions.OnDeath → Actions.OnLevelFailed
   → LossPanel UI
   → Кнопки: Restart / Revive (если есть воскрешения)

7. Воскрешение (если есть revivals):
   → ReviveButton → Actions.OnStartRevive
   → LevelManager.Revive() → пересоздание мяча на позиции последнего PillarMain

8. Next Level:
   → GameProgress.lastLevel++
   → SaveManagerPlayer.Save()
   → Зацикливание уровней после прохождения всех
```

---

## Известные TODO и технический долг

1. **SaveManagerPlayer, GameProgress** — используют статические зависимости (глобальное состояние)
2. ~~**GameObject.Find**~~ — ✅ Решено: LevelManager теперь синглтон, UI скрипты используют `LevelManager.Instance`
3. **MenuManager.cs** — пустой (заглушка)
4. **Две системы сохранений** — Legacy (SaveManagerPlayer/BinaryFormatter) и новая (SaveServices/UnityAtoms), работают параллельно
5. ~~**SceneLoader.cs конфликт FPS**~~ — ✅ Решено: FPS настройка убрана из SceneLoader
6. **BinaryFormatter** — устаревший для сериализации, потенциально небезопасный

---

## 🔧 Внешние сервисы и интеграция с издателем

> **Статус:** Все сервисы ОТКЛЮЧЕНЫ для тестирования через Inspector-флаги.
> При публикации — включить и заменить ключи на новые от издателя.

---

### 1. IronSource / LevelPlay — Реклама

**Что делает:** Показывает рекламу в игре и приносит доход.

**Типы рекламы в игре:**
- **Interstitial** — полноэкранная реклама между уровнями (при проигрыше / переходе к след. уровню)
- **Rewarded Video** — видео, которое игрок смотрит добровольно ради воскрешения

**Файл:** `Assets/Scripts/Ads/IronSourceManager.cs`

**Настройки в Inspector:**
| Поле | Описание | Текущее значение |
|---|---|---|
| `Enable Ads` | Вкл/выкл рекламу | ❌ ВЫКЛ (для тестирования) |
| `App Key` | Уникальный ключ приложения в IronSource | `1eac9f525` (СТАРЫЙ, нужен новый) |
| `Between Interstial Time` | Минимальный перерыв между interstitial (сек) | 30 |

**При публикации:**
1. Издатель создаёт приложение в IronSource / LevelPlay
2. Получаешь новый App Key
3. Вписываешь в Inspector → `App Key`
4. Включаешь `Enable Ads` ✅

**⚠️ Спросить у издателя:** "Даёте App Key для IronSource/LevelPlay? Или используете другую рекламную сеть?"

---

### 2. Firebase — Аналитика

**Что делает:** Собирает статистику о том, как игроки проходят игру.

**Какие события отправляет:**
- `level_start` — начал уровень
- `level_finished` — прошёл уровень
- `level_failed` — проиграл
- `level_restarted` — перезапустил уровень
- `revived` — использовал воскрешение

**Файл:** `Assets/Scripts/Analytics/FirebaseSetup.cs`

**Настройки в Inspector:**
| Поле | Описание | Текущее значение |
|---|---|---|
| `Enable Analytics` | Вкл/выкл аналитику | ❌ ВЫКЛ (для тестирования) |

**Конфигурационные файлы (заменить при публикации):**
- `Assets/Settings/google-services.json` — основной конфиг
- `Assets/StreamingAssets/google-services-desktop.json` — копия для desktop
- `Assets/Plugins/Android/FirebaseApp.androidlib/res/values/google-services.xml` — Android-версия

**Текущий проект Firebase:** `ball-pillars` (ID: `217769743740`, пакет: `com.akpublish.rock.go.tile`) — принадлежит СТАРОМУ издателю.

**При публикации:**
1. Создать новый проект в [Firebase Console](https://console.firebase.google.com)
2. Добавить приложение с **новым Bundle ID**
3. Скачать `google-services.json` и заменить 3 файла
4. Включить `Enable Analytics` ✅

**⚠️ Спросить у издателя:** "Нужна ли Firebase Analytics? Если да, кто создаёт проект — я или вы?"

---

### 3. Adjust — Атрибуция (трекинг установок)

**Что делает:** Отслеживает откуда пришёл каждый игрок (из рекламы Facebook, Google, TikTok и т.д.). Нужен издателю для оптимизации рекламных кампаний.

**Как используется в игре:** В `IronSourceManager.cs` при показе рекламы отправляет данные о доходе в Adjust (`ImpressionDataReadyEvent`).

**Файлы:**
- `Assets/Adjust/` — SDK (целая папка)
- Токен настроен на **префабе Adjust** в Inspector (поле `App Token`)

**При публикации:**
- Если издатель использует Adjust → заменить App Token на новый
- Если издатель использует другую систему (AppsFlyer, Singular) → удалить папку Adjust, удалить `using com.adjust.sdk` из IronSourceManager.cs
- Если атрибуция не нужна → удалить

**⚠️ Спросить у издателя:** "Используете Adjust или другую систему атрибуции (AppsFlyer, Singular)?"

---

### 4. Bundle ID — Уникальное имя приложения

**Что это:** "Паспорт" приложения в Google Play / App Store. Должен быть уникальным.

**Текущее значение:** `com.akpublish.rock.go.tile` — принадлежит старому издателю (akpublish).

**Где менять:** Unity → Edit → Project Settings → Player → Other Settings → **Package Name**

**⚠️ Спросить у издателя:** "Какой Bundle ID (Package Name) использовать?"

---

### 5. Company Name

**Текущее значение:** `Time Crystal`

**Где менять:** Unity → Edit → Project Settings → Player → **Company Name**

---

### 6. Keystore (Android)

**Что это:** Цифровая подпись приложения. У каждого издателя свой Keystore. **Нельзя** публиковать с чужим Keystore.

**Где менять:** Unity → Edit → Project Settings → Player → Publishing Settings → **Keystore**

**⚠️ Спросить у издателя:** "Присылаете свой Keystore или я создаю новый?"

---

### 📋 Чек-лист для общения с новым издателем

```
1. [ ] Какой Bundle ID использовать? (com.???.???)
2. [ ] Даёте App Key для IronSource/LevelPlay? Или другая рекламная сеть?
3. [ ] Используете Adjust? Или AppsFlyer / Singular / другое?
4. [ ] Нужна ли Firebase Analytics? Кто создаёт проект?
5. [ ] Присылаете Keystore или я создаю новый?
6. [ ] Какое Company Name указывать?
7. [ ] Нужны ли ещё какие-то SDK (например, push-уведомления)?
```

### 🗑️ Файлы для удаления (перед публикацией)

- `Assets/IronSource/DemoScene/` — демо-сцена IronSource SDK (чужие тестовые ключи)
- `Assets/Adjust/ExampleGUI/` — демо-пример Adjust SDK
- `Assets/Scripts/Utils/Else/FPSDisplay.cs` — дублирует FPSCounter.cs

---

## Changelog

| Дата | Описание |
|---|---|
| 2026-04-07 | Первичный анализ проекта и создание полной документации. Проведён аудит всех скриптов, ресурсов, сцен и архитектуры. |
| 2026-04-07 | Рефакторинг и оптимизация: (1) BallScript — кеширование Rigidbody/AudioSource, _isDead флаг, [SerializeField] private; (2) Pillar — кеш Renderer, FixedUpdate для физики; (3) PillarLighting — кеш MeshRenderer/Material; (4) LevelManager — синглтон Instance, сброс _Collect.score; (5) 5 UI скриптов — GameObject.Find → Instance; (6) SceneLoader — убран конфликт FPS; (7) PillarSlowFalling — fixedDeltaTime; (8) PillarLifter — Vector3 → Mathf.Sqrt; (9) CollectDropper — width вместо 16; (10) TurnOffTutorialCollider — кеш; (11) TutorialPanelActivator — InvokeRepeating; (12) Удалён мёртвый код и .rej файл |
| 2026-04-10 | Отключение внешних сервисов для тестирования: IronSource (реклама) и Firebase (аналитика) теперь выключаются через Inspector-флаги. App Key вынесен в SerializeField. Добавлена полная документация по внешним сервисам и чек-лист для общения с новым издателем. |
| 2026-04-10 | Подготовка проекта к полной миграции на GitHub как отдельного нового проекта. |

