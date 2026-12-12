# Scripts Single-Responsibility Refactor (Simple)

## Objective

Refactor the biggest scripts in `Assets/Scripts/` so each script has one clear responsibility, without changing gameplay behavior and without over-engineering.

## Problem

After folder modularization, scripts are easier to find, but some scripts still do too many jobs:

- `SimpleTerrorPlayer.cs` mixes movement/look/input, wake-up cinematic, footsteps, breathing, and sound stop/cursor logic.
- `BacteriaPerseguidor.cs` mixes AI state machine, patrol/investigate/chase, heartbeat audio, fog control, capture cinematic, and game-over trigger.
- `CuboClasificador1.cs` mixes cube interaction/deposit validation and the full end sequence (enemy/player shutdown, fog reset, video/panel/scene transition).

This makes changes riskier and harder to test.

## Why

Small responsibility splits make each script easier to read and modify, while keeping the project simple for a small Unity game.

## Scope

- Refactor only the 3 large scripts listed above.
- Keep existing folders (`Player/`, `Enemy/`, `Interaction/`, etc.).
- Keep gameplay behavior the same.
- Keep code simple (no new architecture patterns, no event bus, no generic managers).
- Update scene/prefab Inspector references when a split requires adding/replacing components.
- Do not refactor small scripts that are already clear unless required by a split.

## Out of Scope

- No visual redesign.
- No new gameplay features.
- No renaming of scenes.
- No namespace/assembly-definition overhaul.
- No "professional" architecture rewrite.

## Work Mode (How We Execute)

This task is executed as a pair: **user does Unity actions**, **AI does code content**.

1. AI tells the user which script file(s) to create (exact name + folder).
2. User creates the empty script(s) in Unity (so Unity generates `.meta` correctly).
3. User confirms "created".
4. AI writes the code into those files.
5. AI tells the user exactly where to add the component in the Hierarchy (scene/prefab object) and which Inspector references to wire.
6. User does the Unity wiring, runs the smoke test, and reports result.
7. AI marks the task/checklist only after user confirms the part passed.

Rules for this mode:
- AI does not ask the user to paste code manually.
- If a step is only "modify existing script", AI says "I will modify X" and does the code change.
- User only creates scripts in Unity, wires components/references in Inspector, runs Play Mode tests, and saves scenes/project.
- Do not move to the next part until the current part passes.

## Constraints (Critical)

- **One script split at a time.** Do not split multiple big scripts in the same batch.
- **No behavior changes intended.** The game should work the same after each part.
- **Do not move or rename files/folders in this task** unless strictly needed for a new script file (new files go in the existing role folder).
- When splitting a `MonoBehaviour`, Unity scene/prefab references may break if components are removed/replaced. After each split, reassign required fields in Inspector and verify there are no `Missing` components.
- Keep existing public fields/Inspector values when possible. If a field must move, copy the same value in Unity Inspector.
- Do not delete old scripts until the replacement is wired and verified.
- Save scenes/project after each part.
- If Console shows new errors or gameplay behavior changes unexpectedly, stop and fix before continuing.

## Verification Rule (Always)

After every part:

- [ ] Unity compiles with no new Console errors.
- [ ] The changed scene/prefab has no `Missing (Mono Script)` and no missing serialized references caused by the split.
- [ ] Run a quick Play Mode smoke test for the affected behavior.
- [ ] Save scene/project only after the smoke test passes.

## Target Structure (Simple)

```text
Assets/Scripts/
  Player/
    SimpleTerrorPlayer.cs          (movement, look, cursor/camera control)
    PlayerAudio.cs                 (footsteps, breathing)
    PlayerWakeUp.cs                (wake-up/start cinematic)
    PlayerInteraction.cs
    InventarioJugador.cs

  Enemy/
    BacteriaPerseguidor.cs         (AI: patrol, investigate, chase)
    BacteriaCaptura.cs             (capture sequence, camera impact, game over trigger)
    ZonaAlertaBacteria.cs

  Interaction/
    IInteractuable.cs
    PiezaColeccionable.cs
    VitrinaInteractuable.cs
    CuboClasificador1.cs           (cube interaction, deposit/validation)
    CuboClasificadorSecuencia.cs   (end sequence: cleanup, video/panel/scene)

  UI/
    MenuInicioManager.cs
    GameOverManager.cs
    BotonHoverBorde.cs

  Environment/
    ControladorFog.cs
    JumpscareTrigger.cs
    HorrorFlickerLight.cs
    LuzParpadeoBackrooms.cs
    SonidoAleatorio3D1.cs

  Core/
    UtilidadesJuego.cs

  Debug/
    CambioRapidoEscena.cs
```

Notes:

- Keep names simple and descriptive.
- If a split becomes risky/confusing, use fewer files (better 2 clear scripts than 3 messy ones).
- `MenuInicioManager.cs` stays as-is in this task (it is big but scene-contained); only split it in a future task if needed.

## Current Responsibilities (Baseline)

- `SimpleTerrorPlayer.cs`: input/movement, camera look, head bob, footstep audio, breathing audio, wake-up cinematic, cursor toggle, stop-sounds helper.
- `BacteriaPerseguidor.cs`: state machine AI, player detection, patrol/investigation/chase, heartbeat/proximity audio, fog chase blend, capture sequence, camera/player disable, game-over call.
- `CuboClasificador1.cs`: interaction prompt/state, deposit validation, all-pieces check, enemy/player/audio/fog cleanup, transition video/panel, scene load.

---

## Part 0 — Pre-flight (Safety)

### Goal

Start from a known-good baseline before refactoring.

### Actions

- [x] Confirm git branch/status is understood (work on the intended branch).
- [x] Open Unity project and let scripts compile.
- [x] Confirm Console has no new errors before starting.
- [x] Quick Play Mode smoke test baseline:
  - [x] Player moves/looks.
  - [x] Pickup/deposit cube flow works.
  - [x] Bacteria patrol/chase/capture works.
  - [x] Menu/game over flow works.

### Review Checklist (Must Pass)

- [x] Baseline is playable.
- [x] No new Console errors before refactor.
- [x] You know the rollback point (git commit/branch).

---

## Part 1 — Split `SimpleTerrorPlayer` (Player)

### Goal

Keep player control simple by separating movement/look from audio and wake-up cinematic.

### Step-by-step

#### 1A — Files to create (user creates in Unity)
User creates these empty scripts in Unity (so `.meta` is generated correctly):
- [x] `Assets/Scripts/Player/PlayerAudio.cs`
- [x] `Assets/Scripts/Player/PlayerWakeUp.cs`

When both are created, user says: **"scripts creados"**.

#### 1B — Code changes (AI does)
After user confirmation:
- [x] AI writes code for `PlayerAudio.cs` (footsteps + breathing).
- [x] AI writes code for `PlayerWakeUp.cs` (wake-up cinematic).
- [x] AI modifies `SimpleTerrorPlayer.cs` to keep movement/look/cursor/coordination and delegate audio/wake-up.
- [x] AI keeps `DetenerSonidos()` working on `SimpleTerrorPlayer` (external calls must not break).

#### 1C — Unity wiring (user does in Inspector)
In `Escena1` and `Escena2` (and Player prefab if used), on the **Player object that already has `SimpleTerrorPlayer`**:
- [x] Add component `PlayerAudio`.
- [x] Add component `PlayerWakeUp`.
- [x] In `PlayerAudio`, copy/wire values that used to be on `SimpleTerrorPlayer`:
  - `audioPasos`
  - `clipPaso`
  - `volumenPasos`
  - `audioRespiracion`
  - `clipRespiracion`
  - `volumenReposo`
  - `volumenCorriendo`
- [x] In `PlayerWakeUp`, copy/wire:
  - `animacionDespertar`
  - `duracionLevantarse`
- [x] In `SimpleTerrorPlayer`, wire new references:
  - `playerAudio` -> `PlayerAudio` component (same Player object)
  - `playerWakeUp` -> `PlayerWakeUp` component (same Player object)
- [x] Confirm existing refs still set: `camara`, `controller`, `luzLinterna`.
- [x] Confirm no `Missing (Mono Script)` and no empty required refs.

#### 1D — Smoke test (user does)
- [x] Unity compiles with no new errors.
- [x] Play Mode: movement and mouse look work.
- [x] Play Mode: footsteps and breathing behave as before.
- [x] Play Mode: wake-up cinematic behaves as before.
- [x] Play Mode: cursor/camera control still works as before.
- [x] Capture/end flow can still stop player sounds/control as before.

#### 1E — Close part (AI does after user confirms)
- [x] AI marks Part 1 checkboxes/progress when user reports "Part 1 OK".

### Expected Result

- Player control still feels the same.
- Audio/cinematic responsibilities are no longer inside one large movement script.

---

## Part 2 — Split `BacteriaPerseguidor` (Enemy)

### Goal

Separate enemy AI decision/movement from capture/game-over sequence.

### Step-by-step

#### 2A — Files to create (user creates in Unity)
User creates this empty script in Unity:
- [x] `Assets/Scripts/Enemy/BacteriaCaptura.cs`

When created, user says: **"script creado"**.

#### 2B — Code changes (AI does)
After user confirmation:
- [x] AI writes code for `BacteriaCaptura.cs` (capture sequence, camera impact, player disable handoff, game-over trigger).
- [x] AI modifies `BacteriaPerseguidor.cs` to keep AI states/movement/audio-fog/chase logic and delegate capture.
- [x] AI keeps `DesactivarEnemigo()` working (used by `CuboClasificador1`).

#### 2C — Unity wiring (user does in Inspector)
In `Escena1` and `Escena2`, on the **Bacteria object that already has `BacteriaPerseguidor`**:
- [x] Add component `BacteriaCaptura`.
- [x] Wire capture-related references moved to `BacteriaCaptura` (camera/player/head/zoom/timing/audio refs as applicable).
- [x] In `BacteriaPerseguidor`, wire reference to `BacteriaCaptura` (same object).
- [x] Confirm AI tuning refs still set (jugador, camaraJugador, patrol points/settings, animator, audio, fog settings).
- [x] Confirm no `Missing (Mono Script)` and no empty required refs.

#### 2D — Smoke test (user does)
- [x] Unity compiles with no new errors.
- [x] Bacteria patrols normally.
- [x] Alert zones still make bacteria investigate.
- [x] Chase starts and works as before.
- [x] Capture sequence still triggers game over correctly.
- [x] No new NullReferenceException during chase/capture.

#### 2E — Close part (AI does after user confirms)
- [x] AI marks Part 2 checkboxes/progress when user reports "Part 2 OK".

### Expected Result

- Bacteria behavior is unchanged.
- Capture cinematic/game-over logic is isolated from AI movement logic.

---

## Part 3 — Split `CuboClasificador1` (Interaction)

### Goal

Separate cube deposit/interaction logic from end-sequence/transition logic.

### Step-by-step

#### 3A — Files to create (user creates in Unity)
User creates this empty script in Unity:
- [x] `Assets/Scripts/Interaction/CuboClasificadorSecuencia.cs`

When created, user says: **"script creado"**.

#### 3B — Code changes (AI does)
After user confirmation:
- [x] AI writes code for `CuboClasificadorSecuencia.cs` (end sequence: cleanup, fog reset, video/panel/scene transition).
- [x] AI modifies `CuboClasificador1.cs` to keep interaction/deposit/validation/all-pieces check and delegate end sequence.
- [x] AI keeps deposit behavior identical (count only on deposit).

#### 3C — Unity wiring (user does in Inspector)
In `Escena1` and `Escena2`, on the **Cubo object that already has `CuboClasificador1`**:
- [x] Add component `CuboClasificadorSecuencia`.
- [x] Wire sequence references moved to `CuboClasificadorSecuencia` (`nombreEscenaDestino`, `panelFinal`, `pantallaTransicion`, `videoTransicion`, etc. as used).
- [x] In `CuboClasificador1`, wire reference to `CuboClasificadorSecuencia` (same object).
- [x] Confirm deposit refs still set (`huecos` / deposit setup).
- [x] Confirm no `Missing (Mono Script)` and no empty required refs.

#### 3D — Smoke test (user does)
- [x] Unity compiles with no new errors.
- [x] Pickup does not count until deposit.
- [x] First deposit counts correctly.
- [x] Second deposit counts correctly.
- [x] Final deposit triggers the same end sequence as before.
- [x] Transition video/panel/scene change still works as configured.

#### 3E — Close part (AI does after user confirms)
- [x] AI marks Part 3 checkboxes/progress when user reports "Part 3 OK".

### Expected Result

- Deposit flow stays the same.
- End sequence logic is isolated from interaction logic.

---

## Part 4 — Final Cleanup and Validation

### Goal

Confirm the refactor is simple, consistent, and did not break gameplay.

### Actions

- [x] Remove only dead code left behind by the split (if clearly unused).
- [x] Confirm no duplicated logic remains between old/new split scripts.
- [x] Confirm each new script has one clear responsibility and a clear name.
- [x] Save project and scenes.
- [x] Run full smoke test in `MenuInicio`, `Escena1`, and `Escena2`.

### Final Review Checklist (Must Pass)

- [x] Unity compiles with no new errors.
- [x] No missing script references in changed scenes/prefabs.
- [x] Player movement/look/audio/wake-up work.
- [x] Pickup → carry → deposit cube flow works.
- [x] Correct piece icon shows for the deposited piece.
- [x] Bacteria patrol/chase/capture works.
- [x] Jumpscare/audio/fog behavior still works.
- [x] Game over / restart works.
- [x] Cube end transition works.

---

## Progress Log

- [x] Part 0 — Pre-flight (Safety)
- [x] Part 1 — Split `SimpleTerrorPlayer`
- [x] Part 2 — Split `BacteriaPerseguidor`
- [x] Part 3 — Split `CuboClasificador1`
- [x] Part 4 — Final cleanup and validation

## Notes / Issues Found

- Part 0: marcado como OK por confirmación del usuario (smoke test manual en Unity). Verificado por mí solo el estado git: rama `chore/scripts-single-responsibility-refactor`, working tree limpio.
- Part 1: marcado como OK por confirmación del usuario. Verificado por mí en repo: existen `PlayerAudio.cs`/`PlayerWakeUp.cs` (+ `.meta`), `SimpleTerrorPlayer.cs` delega audio/wake-up y mantiene `DetenerSonidos()` público; `Escena1.unity` y `Escena2.unity` tienen cambios de wiring. No pude correr Unity/Play Mode desde acá.
- Part 2: marcado como OK por confirmación del usuario. Verificado por mí en repo: `BacteriaCaptura.cs` existe (+ `.meta`), `BacteriaPerseguidor.cs` mantiene `DesactivarEnemigo()` e `InvestigarLugar()` públicos y delega captura; `Escena1.unity` y `Escena2.unity` tienen referencia a `BacteriaCaptura`. No pude correr Unity/Play Mode desde acá.
- Part 3: marcado como OK por confirmación del usuario. Verificado por mí en repo: `CuboClasificadorSecuencia.cs` existe (+ `.meta`), `CuboClasificador1.cs` delega a `ActivarSecuencia()` y mantiene la lógica de depósito; `Escena1.unity` y `Escena2.unity` tienen referencia a `CuboClasificadorSecuencia`. Incidencia reportada (contador no visible) no fue por el split: Console mostró “Pieza depositada…”; el usuario la corrigió del lado UI/escena. No pude correr Unity/Play Mode desde acá.
- Part 4: marcado como OK por confirmación del usuario. Revisión de código (7 scripts) sin duplicación ni dead code evidente; contratos externos intactos. No pude correr Unity/Play Mode desde acá.
