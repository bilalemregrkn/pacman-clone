# Pac-Man — Unity

A faithful Pac-Man remake built in Unity with a focus on clean architecture, SOLID principles, and modern async patterns.

---

## Tech Stack

| | |
|---|---|
| **Engine** | Unity 2022+ |
| **Language** | C# |
| **DI Framework** | [Reflex](https://github.com/gustavopsantos/Reflex) |
| **Async** | [UniTask](https://github.com/Cysharp/UniTask) |
| **Tweening** | [DOTween](http://dotween.demigiant.com/) |

---

## Architecture

### Dependency Injection
All core services are registered via `GameInstaller` using Reflex and resolved through constructor or `[Inject]` attribute injection. `SignalBus.Instance` is registered into the container at startup and never accessed statically anywhere else in game code.

### Signal Bus
Decoupled event system using typed readonly structs. Subscribers register/unsubscribe explicitly — no anonymous lambdas or event leaks.

```
BaitCollectedSignal       ScoreChangedSignal
FrightenedModeSignal      FrightenedModeWarningSignal
FrightenedModeEndedSignal ChaseModeSignal
ScatterModeSignal         GameOverSignal
GameWonSignal             PacmanMovedSignal
PacmanStartedMoveSignal
```

### Update Manager
Centralised tick loop. All game objects implement `IUpdatable` and register/unregister via `IUpdateManager`. Both add and remove are deferred to avoid mid-iteration mutation. Removal uses `RemoveAll` with a `HashSet` for O(n) performance.

### Ghost AI — State Machine
Each ghost runs a `GhostStateMachine` with five states:

| State | Behaviour |
|---|---|
| `InHouseState` | Bounces vertically inside the spawn zone |
| `JoiningGameState` | Navigates through the gate to the join cell |
| `ScatterState` | Roams randomly |
| `ChaseState` | Pursues Pac-Man via Manhattan distance |
| `FrightenedState` | Flees Pac-Man via maximum Manhattan distance |

State transitions react to `ChaseModeSignal`, `ScatterModeSignal`, `FrightenedModeSignal`, and `FrightenedModeEndedSignal`. Ghost join delays are scheduled with `UniTask.WaitForSeconds` — no per-frame timer logic.

### Frightened Mode
Triggered by collecting a Power Bait. Timer runs as a `UniTask`. At 3 seconds remaining a `FrightenedModeWarningSignal` fires, causing ghosts to blink white/blue via a `DOColor` loop. Both the warning threshold and total duration are configurable in `GameSettings`.

### Bait System
`BaitManager` owns all bait state. It spawns both grid-cell baits and midpoint baits between adjacent cells (for the classic tunnel-fill effect). Midpoint bait collection is triggered at `t >= 0.5f` of Pac-Man's movement tween to match the visual position. `BaitPower` sets `TriggersFrightened = true` — `BaitManager` fires `FrightenedModeSignal` through `ISignalBus`, keeping `BaitBase` free of signal dependencies.

### SFX System
`SFXManager` has two `AudioSource` slots:
- `_source` — one-shot sounds (`Play`)
- `_loopSource` — looping ambient sounds (`PlayLoop` / `StopLoop`)

All 24 arcade sound files are mapped in `SFXSettings`. Common dot collection alternates between `eat_dot_0` and `eat_dot_1` to match original hardware behaviour.

### Canvas System
`CanvasManager` instantiates canvas prefabs lazily on first request. After instantiation it calls `GameObjectInjector.InjectRecursive` so `[Inject]` fields on runtime-created canvases are resolved before `Appear()` is called.

---

## Project Structure

```
Assets/
├── !App (Emre)/          # Framework-level, game-agnostic systems
│   ├── CanvasManager/    # ICanvasManager, CanvasBase, CanvasSettings
│   ├── SFXManager/       # ISFXManager, SFXManager, SFXSettings, SFXType
│   ├── SignalBus/        # ISignalBus, SignalBus
│   └── UpdateManager/    # IUpdateManager, IUpdatable, UpdateManager
│
├── CMP/
│   ├── Scripts/
│   │   ├── Bait/         # BaitBase, BaitCommon, BaitPower, BaitManager
│   │   ├── BoardData/    # GridData, BrushContainer, MapVisualSettings
│   │   ├── Canvas/       # CanvasGameplay, CanvasFail, CanvasWon
│   │   ├── Game/         # GameManager, GameInstaller, GameSettings, GhostModeManager
│   │   ├── Ghost/        # Ghost, GhostMovement, GhostDisplay, GhostEyes
│   │   │   └── AiStates/ # GhostStateMachine, GhostBlackboard, all states
│   │   ├── Helper/       # AssetDatabase, Extensions, MapTextureGenerator
│   │   └── Pacman/       # Pacman, PacmanMovement
│   │
│   └── Assets/
│       └── Arcade - Pac-Man - Miscellaneous - Sound Effects/
│
└── Plugins/
    ├── Demigiant/        # DOTween
    ├── UniTask/          # UniTask
    └── Reflex/           # Reflex DI
```

---

## Key Design Decisions

**No MonoBehaviour singletons in game code.** `AssetDatabase` is lazy-initialised and loads resources on first access. All other dependencies flow through Reflex.

**`HashSet<CellType>` for movement checks.** All movable cell sets are static `HashSet` fields — O(1) lookup per ghost per frame instead of O(n) `List.Contains`.

**Deferred registration in `UpdateManager`.** Registering a new `IUpdatable` mid-tick does not execute it until the next frame, preventing unexpected same-frame double-ticks.

**`BaitBase` has zero signal dependencies.** Score, SFX, and frightened mode are all handled in `BaitManager` which owns `ISignalBus` and `ISFXManager`. `BaitBase` subclasses only declare data (`GetScore`, `GetSFXKey`, `TriggersFrightened`).

**Pac-Man midpoint bait fix.** `PacmanStartedMoveSignal` fires at `t >= 0.5f` of the movement lerp rather than at move start, so midpoint bait collection matches Pac-Man's visual position and prevents double-collecting two baits in the same frame.
