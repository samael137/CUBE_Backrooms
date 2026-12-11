# Scripts Folder Modularization

## Objective

Reorganize `Assets/Scripts/` into simple role-based folders so scripts are easy to find, without changing gameplay behavior or code logic.

## Problem

All scripts currently live in a single flat folder (`Assets/Scripts/`) with mixed responsibilities:

- Player, enemy, interaction, UI, environment/audio, and utility scripts are mixed together.
- It is harder to find the right script quickly and to understand which system a script belongs to.
- Some scripts are large/multi-responsibility, but the first safe improvement is organization (not refactor).

## Why

A simple folder structure reduces confusion and lowers maintenance mistakes, while keeping the project behavior unchanged. This is a low-risk organization pass before any code refactor.

## Scope

- Folder organization under `Assets/Scripts/` only.
- Move C# scripts into role-based subfolders.
- Move each script together with its `.meta` file.
- No gameplay logic changes.
- No C# code edits.
- No class renames, file renames, namespace changes, or assembly definition changes.
- No asset deletion.

## Constraints (Critical)

- **Move scripts inside Unity's Project window only** (drag/drop). Do not move scripts with OS file explorer or terminal.
- Move the `.cs` and Unity will keep the `.meta` paired when moved inside Unity. Do not separate or recreate `.meta` files.
- Do not rename `SonidoAleatorio3D1.cs` in this task (file name does not match class name `SonidoAleatorio3D`; renaming is a separate, riskier change).
- Do not "clean up" or refactor code while moving files.
- Do not touch scenes, prefabs, ScriptableObjects, or project settings unless Unity shows a reference issue caused by the move.
- Do one small batch at a time. After each batch: let Unity recompile, check Console, save project.
- If Unity shows missing script references (`Missing`) or new compile/console errors, stop and fix before continuing.
- Keep `IInteractuable.cs` as the shared interaction contract (only move it, do not change it).

## Safety Notes (Verified)

Scenes/prefabs currently using these scripts (GUID reference check):

- `Assets/Scenes/MenuInicio.unity`: `BotonHoverBorde`, `MenuInicioManager`
- `Assets/Scenes/Escena1.unity`: `BacteriaPerseguidor`, `BotonHoverBorde`, `CuboClasificador1`, `GameOverManager`, `InventarioJugador`, `LuzParpadeoBackrooms`, `PiezaColeccionable`, `PlayerInteraction`, `SimpleTerrorPlayer`, `VitrinaInteractuable`, `ZonaAlertaBacteria`
- `Assets/Scenes/Escena2.unity`: `BacteriaPerseguidor`, `CambioRapidoEscena`, `CuboClasificador1`, `GameOverManager`, `InventarioJugador`, `PiezaColeccionable`, `PlayerInteraction`, `SimpleTerrorPlayer`, `ZonaAlertaBacteria`
- `Assets/Art/Musica/prebaf_jumpscare/jumpscare.prefab`: `JumpscareTrigger`
- `Assets/Art/Musica/prefabs_areaSonido/punto_sonido.prefab`: `SonidoAleatorio3D1`

Scripts not found as scene/prefab component attachments by GUID (still do not delete/change):

- `IInteractuable.cs` (interface, referenced by code)
- `UtilidadesJuego.cs` (static helper class, referenced by code)
- `ControladorFog.cs` (runtime singleton-like behavior, may be created/used by code)
- `HorrorFlickerLight.cs` (no scene/prefab attachment found by GUID; confirm before any future cleanup)

Important behavior notes:

- `CambioRapidoEscena.cs` auto-installs itself at runtime (`RuntimeInitializeOnLoadMethod`); moving the file is safe, but do not rename/change it in this task.
- Several scripts depend on scene conventions (`Player` tag, cursor lock, Inspector references). This task must not change those conventions.

## Target Structure (Simple)

```text
Assets/
  Scripts/
    Player/
      SimpleTerrorPlayer.cs
      PlayerInteraction.cs
      InventarioJugador.cs
    Enemy/
      BacteriaPerseguidor.cs
      ZonaAlertaBacteria.cs
    Interaction/
      IInteractuable.cs
      PiezaColeccionable.cs
      VitrinaInteractuable.cs
      CuboClasificador1.cs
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

- This is intentionally simple (not a professional architecture).
- `Core/` and `Debug/` are small utility buckets to avoid mixing debug/runtime helpers with gameplay systems.
- If you prefer `Core/` instead of `Debug/` for `CambioRapidoEscena.cs`, keep it consistent and update this task before moving.

## Working Rules (Apply to Every Part)

- Move one small batch at a time inside Unity.
- After each batch: wait for compile, check Console, save project.
- Do not move everything in one shot.
- Keep file names unchanged.
- Keep script behavior unchanged (no code edits).
- If a script reference becomes `Missing` in Inspector, stop and restore/fix before continuing.
- Record any unexpected issue in `Notes / Issues Found`.

---

## Part 0 — Pre-flight (Safety)

### Goal

Confirm the project is in a safe state before moving scripts.

### Actions

- [x] Confirm you are on the correct branch and understand current `git status`. (verified: clean working tree, branch `chore/scripts-folder-modularization` created from `main`)
- [x] Create a safety checkpoint (commit or backup) before moving scripts. (safety checkpoint: clean branch from `main`; rollback = switch back to `main`)
- [x] Open the Unity project and let scripts compile. (confirmed by user)
- [x] Confirm Console has no new errors before starting. (confirmed by user)
- [x] Confirm `Assets/Scripts/` currently contains the expected scripts (19 `.cs` files). (verified by CLI)
- [x] Confirm you will move files using Unity Project window only. (confirmed by user)

### Expected Result

- Project opens normally.
- Baseline is clean/known before any move.

### Review Checklist (Must Pass)

- [x] Safety checkpoint exists.
- [x] Unity compiled scripts successfully. (confirmed by user)
- [x] No new Console errors before starting. (confirmed by user)
- [x] Move method is clear (Unity Project window only). (confirmed by user)

---

## Part 1 — Create Target Folders

### Goal

Create the folder structure first, without moving scripts yet.

### Actions

- [x] In Unity Project window, inside `Assets/Scripts/`, create folders: `Player`, `Enemy`, `Interaction`, `UI`, `Environment`, `Core`, `Debug`. (verified: 7 folders exist)
- [x] Confirm folder names match this task exactly. (verified by CLI)
- [x] Do not move any scripts yet. (verified: 19 `.cs` still in `Assets/Scripts/` root, none in subfolders)
- [x] Let Unity refresh/compile if needed. (user confirmed Console clean / saved)

### Expected Result

```text
Assets/Scripts/
  Player/
  Enemy/
  Interaction/
  UI/
  Environment/
  Core/
  Debug/
  (all existing .cs files still in Assets/Scripts root for now)
```

### Review Checklist (Must Pass)

- [x] All 7 folders exist. (verified by CLI)
- [x] No script files moved yet. (verified by CLI)
- [x] Console shows no new errors. (confirmed by user)

---

## Part 2 — Move Player and Interaction Scripts

### Goal

Move the core player/interaction scripts first (most used across scenes).

### Actions

- [x] Move `SimpleTerrorPlayer.cs` to `Assets/Scripts/Player/`. (verified)
- [x] Move `PlayerInteraction.cs` to `Assets/Scripts/Player/`. (verified)
- [x] Move `InventarioJugador.cs` to `Assets/Scripts/Player/`. (verified)
- [x] Move `IInteractuable.cs` to `Assets/Scripts/Interaction/`. (verified)
- [x] Move `PiezaColeccionable.cs` to `Assets/Scripts/Interaction/`. (verified)
- [x] Move `VitrinaInteractuable.cs` to `Assets/Scripts/Interaction/`. (verified)
- [x] Move `CuboClasificador1.cs` to `Assets/Scripts/Interaction/`. (verified)
- [x] After the batch, wait for compile and check Console. (confirmed by user)

### Expected Result

- Player and interaction scripts are grouped by role.
- No file names changed.

### Review Checklist (Must Pass)

- [x] Unity compiles after the move (no missing script/compile errors). (confirmed by user)
- [x] `IInteractuable` still resolves (no broken references in interactable scripts). (confirmed by user)
- [x] Open `Escena1` and `Escena2`: Player, interaction, inventory, collectible, vitrina, and cube objects still have their scripts attached. (confirmed by user)
- [x] Console shows no new errors. (confirmed by user)

---

## Part 3 — Move Enemy and Environment Scripts

### Goal

Move enemy/threat and atmosphere scripts.

### Actions

- [x] Move `BacteriaPerseguidor.cs` to `Assets/Scripts/Enemy/`. (verified)
- [x] Move `ZonaAlertaBacteria.cs` to `Assets/Scripts/Enemy/`. (verified)
- [x] Move `ControladorFog.cs` to `Assets/Scripts/Environment/`. (verified)
- [x] Move `JumpscareTrigger.cs` to `Assets/Scripts/Environment/`. (verified)
- [x] Move `HorrorFlickerLight.cs` to `Assets/Scripts/Environment/`. (verified)
- [x] Move `LuzParpadeoBackrooms.cs` to `Assets/Scripts/Environment/`. (verified)
- [x] Move `SonidoAleatorio3D1.cs` to `Assets/Scripts/Environment/` (do **not** rename file/class). (verified)
- [x] After the batch, wait for compile and check Console. (confirmed by user)

### Expected Result

- Enemy and environment scripts are grouped by role.
- `SonidoAleatorio3D1.cs` keeps its original file name.

### Review Checklist (Must Pass)

- [x] Unity compiles after the move. (confirmed by user)
- [x] `Escena1` / `Escena2`: bacteria and alert zones still have scripts attached. (confirmed by user)
- [x] Prefab `Assets/Art/Musica/prebaf_jumpscare/jumpscare.prefab` still has `JumpscareTrigger` attached. (confirmed by user)
- [x] Prefab `Assets/Art/Musica/prefabs_areaSonido/punto_sonido.prefab` still has `SonidoAleatorio3D1` attached. (confirmed by user)
- [x] Console shows no new errors. (confirmed by user)

---

## Part 4 — Move UI, Core, and Debug Scripts

### Goal

Move remaining UI and utility/debug scripts.

### Actions

- [x] Move `MenuInicioManager.cs` to `Assets/Scripts/UI/`. (verified)
- [x] Move `GameOverManager.cs` to `Assets/Scripts/UI/`. (verified)
- [x] Move `BotonHoverBorde.cs` to `Assets/Scripts/UI/`. (verified)
- [x] Move `UtilidadesJuego.cs` to `Assets/Scripts/Core/`. (verified)
- [x] Move `CambioRapidoEscena.cs` to `Assets/Scripts/Debug/`. (verified)
- [x] After the batch, wait for compile and check Console. (confirmed by user)

### Expected Result

- UI scripts are in `UI/`.
- Shared helper is in `Core/`.
- Debug scene switcher is isolated in `Debug/`.

### Review Checklist (Must Pass)

- [x] Unity compiles after the move. (confirmed by user)
- [x] `MenuInicio.unity` still has `MenuInicioManager` and `BotonHoverBorde` attached. (confirmed by user)
- [x] `Escena1` / `Escena2` still have `GameOverManager` attached. (confirmed by user)
- [x] Console shows no new errors. (confirmed by user)

---

## Part 5 — Final Validation (No Logic Changes)

### Goal

Confirm the modularization did not break references or gameplay flow.

### Actions

- [ ] Confirm `Assets/Scripts/` root has no loose `.cs` files left (only folders).
- [ ] Save project.
- [ ] Check Console (no new missing-reference/compile errors).
- [ ] Open `MenuInicio.unity`, `Escena1.unity`, and `Escena2.unity`.
- [ ] Run a quick Play Mode smoke test:
  - [ ] Menu loads and main buttons work.
  - [ ] Player moves/looks/interacts in game scene.
  - [ ] Pickup/collectible updates inventory.
  - [ ] Enemy/chase or alert trigger behaves as before.
  - [ ] Jumpscare trigger behaves as before.
  - [ ] Game over / restart flow works.
  - [ ] Cube/end transition flow still works (if reachable in test).

### Final Review Checklist (Must Pass)

- [ ] All scripts are organized into role folders.
- [ ] No script file names were changed.
- [ ] No code logic was changed.
- [ ] No missing script references introduced by the move.
- [ ] Scenes/prefabs still open and basic smoke tests pass.

---

## Progress Log

- [x] Part 0 — Pre-flight (Safety)
- [x] Part 1 — Create target folders
- [x] Part 2 — Move player and interaction scripts
- [x] Part 3 — Move enemy and environment scripts
- [x] Part 4 — Move UI, core, and debug scripts
- [ ] Part 5 — Final validation

## Notes / Issues Found

- Part 0: `git status` limpio, rama `chore/scripts-folder-modularization` creada desde `main`. Confirmados 19 `.cs` en `Assets/Scripts/`. Usuario confirmó: Unity compila, Console sin errores, y los moves se harán solo desde Project window de Unity. Parte 0 completa.
- Part 1: verificadas por CLI las 7 carpetas (`Player`, `Enemy`, `Interaction`, `UI`, `Environment`, `Core`, `Debug`) dentro de `Assets/Scripts/`; los 19 `.cs` siguen en la raíz de `Assets/Scripts/` y no hay scripts dentro de subcarpetas. Usuario confirmó Console limpia y proyecto guardado. Parte 1 completa.
- Part 2: verificado por filesystem que `SimpleTerrorPlayer`, `PlayerInteraction`, `InventarioJugador` están en `Assets/Scripts/Player/` y `IInteractuable`, `PiezaColeccionable`, `VitrinaInteractuable`, `CuboClasificador1` están en `Assets/Scripts/Interaction/`. Los otros 12 scripts siguen en la raíz. Usuario confirmó revisión en jerarquía/escenas y Console limpia. Parte 2 completa.
- Part 3: verificado por filesystem que `BacteriaPerseguidor` y `ZonaAlertaBacteria` están en `Assets/Scripts/Enemy/`, y `ControladorFog`, `JumpscareTrigger`, `HorrorFlickerLight`, `LuzParpadeoBackrooms`, `SonidoAleatorio3D1` están en `Assets/Scripts/Environment/`. Quedan 5 scripts en la raíz (los de Parte 4). Usuario confirmó revisión y Console limpia. Parte 3 completa.
- Part 4: verificado por filesystem que `MenuInicioManager`, `GameOverManager`, `BotonHoverBorde` están en `Assets/Scripts/UI/`, `UtilidadesJuego` en `Assets/Scripts/Core/` y `CambioRapidoEscena` en `Assets/Scripts/Debug/`. No quedan `.cs` sueltos en la raíz de `Assets/Scripts/`. Usuario confirmó prueba y Console limpia. Parte 4 completa.
