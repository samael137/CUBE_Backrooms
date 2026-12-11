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

### Actions

- [ ] Create `Assets/Scripts/Player/PlayerAudio.cs` for footstep + breathing audio logic.
- [ ] Create `Assets/Scripts/Player/PlayerWakeUp.cs` for wake-up cinematic/start camera animation.
- [ ] Keep `SimpleTerrorPlayer.cs` focused on movement, mouse look, cursor toggle, and player enable/disable coordination.
- [ ] Move only the related fields/methods; keep field names/defaults where practical.
- [ ] Wire references in scenes/prefabs where `SimpleTerrorPlayer` is used (`Escena1`, `Escena2`, any prefab using it).
- [ ] Keep external calls working (`DetenerSonidos()` or equivalent behavior used by other scripts).

### Expected Result

- Player control still feels the same.
- Audio/cinematic responsibilities are no longer inside one large movement script.

### Review Checklist (Must Pass)

- [ ] Unity compiles with no new errors.
- [ ] `Player` object in `Escena1` and `Escena2` has no missing script/reference.
- [ ] Play Mode: movement and mouse look work.
- [ ] Play Mode: footsteps and breathing behave as before.
- [ ] Play Mode: wake-up cinematic behaves as before.
- [ ] Play Mode: pause/cursor toggle still works as before.
- [ ] Capture/end flow can still stop player sounds/control as before.

---

## Part 2 — Split `BacteriaPerseguidor` (Enemy)

### Goal

Separate enemy AI decision/movement from capture/game-over sequence.

### Actions

- [ ] Create `Assets/Scripts/Enemy/BacteriaCaptura.cs` for capture sequence (camera impact, player disable handoff, game-over trigger, final disable).
- [ ] Keep `BacteriaPerseguidor.cs` focused on AI states (patrol/investigate/chase), target detection, movement, and chase/audio/fog updates.
- [ ] Connect AI to capture script with a simple direct reference (no events system).
- [ ] Move only capture-related fields/methods; keep AI tuning fields in the AI script.
- [ ] Wire references in `Escena1` and `Escena2` bacteria objects.

### Expected Result

- Bacteria behavior is unchanged.
- Capture cinematic/game-over logic is isolated from AI movement logic.

### Review Checklist (Must Pass)

- [ ] Unity compiles with no new errors.
- [ ] Bacteria object in `Escena1` and `Escena2` has no missing script/reference.
- [ ] Play Mode: bacteria patrols normally.
- [ ] Play Mode: alert zones still make bacteria investigate.
- [ ] Play Mode: chase starts and works as before.
- [ ] Play Mode: capture sequence still triggers game over correctly.
- [ ] No new NullReferenceException in Console during chase/capture.

---

## Part 3 — Split `CuboClasificador1` (Interaction)

### Goal

Separate cube deposit/interaction logic from end-sequence/transition logic.

### Actions

- [ ] Create `Assets/Scripts/Interaction/CuboClasificadorSecuencia.cs` for end sequence (stop enemies/player/audio, fog reset, video/panel transition, scene load/final panel).
- [ ] Keep `CuboClasificador1.cs` focused on interaction text/state, receiving carried piece, deposit validation, and "all pieces deposited" check.
- [ ] Connect cube interaction to sequence script with a simple direct reference.
- [ ] Move only end-sequence fields/methods; keep deposit logic in the cube interaction script.
- [ ] Wire references in `Escena1` and `Escena2` cube objects.

### Expected Result

- Deposit flow stays the same.
- End sequence logic is isolated from interaction logic.

### Review Checklist (Must Pass)

- [ ] Unity compiles with no new errors.
- [ ] Cube object in `Escena1` and `Escena2` has no missing script/reference.
- [ ] Play Mode: pickup does not count until deposit.
- [ ] Play Mode: first deposit counts correctly.
- [ ] Play Mode: second deposit counts correctly.
- [ ] Play Mode: final deposit triggers the same end sequence as before.
- [ ] Transition video/panel/scene change still works as configured.

---

## Part 4 — Final Cleanup and Validation

### Goal

Confirm the refactor is simple, consistent, and did not break gameplay.

### Actions

- [ ] Remove only dead code left behind by the split (if clearly unused).
- [ ] Confirm no duplicated logic remains between old/new split scripts.
- [ ] Confirm each new script has one clear responsibility and a clear name.
- [ ] Save project and scenes.
- [ ] Run full smoke test in `MenuInicio`, `Escena1`, and `Escena2`.

### Final Review Checklist (Must Pass)

- [ ] Unity compiles with no new errors.
- [ ] No missing script references in changed scenes/prefabs.
- [ ] Player movement/look/audio/wake-up work.
- [ ] Pickup → carry → deposit cube flow works.
- [ ] Correct piece icon shows for the deposited piece.
- [ ] Bacteria patrol/chase/capture works.
- [ ] Jumpscare/audio/fog behavior still works.
- [ ] Game over / restart works.
- [ ] Cube end transition works.

---

## Progress Log

- [x] Part 0 — Pre-flight (Safety)
- [ ] Part 1 — Split `SimpleTerrorPlayer`
- [ ] Part 2 — Split `BacteriaPerseguidor`
- [ ] Part 3 — Split `CuboClasificador1`
- [ ] Part 4 — Final cleanup and validation

## Notes / Issues Found

- Part 0: marcado como OK por confirmación del usuario (smoke test manual en Unity). Verificado por mí solo el estado git: rama `chore/scripts-single-responsibility-refactor`, working tree limpio.
