# MenuInicio Hierarchy Restructure

## Objective

Reorganize the `Assets/Scenes/MenuInicio.unity` scene hierarchy so it is easy to read, safe to maintain, and consistent with the conventions already applied in `Escena1` and `Escena2`, without changing menu behavior.

## Problem

The root hierarchy is mixed and inconsistent:

- `Main Camera`, `Directional Light`, `EventSystem`, `Canvas`, and `MenuManager` all sit loose at root.
- The Canvas mixes the menu panel and the video screen without functional subgroups.
- Object names are inconsistent: `fondo`, `B_Inicio`, `B_Salir`, `T_Titulo`, `Text (TMP)`.
- There is no clear container for systems/UI/environment.

## Why

A clear hierarchy reduces mistakes when editing the scene, makes debugging faster, and keeps the menu scene aligned with the other scenes.

## Scope

- Scene: `Assets/Scenes/MenuInicio.unity` only.
- Reorganize hierarchy (create containers, rename objects consistently, reparent objects).
- No gameplay logic changes.
- No script changes.
- No asset deletion.

## Constraints

- Do not break Inspector references (serialized fields on `MenuInicioManager`).
- Do not rename or reparent based on string lookups unless verified in `Assets/Scripts`.
- Keep prefab instances intact; only reparent/rename scene instances.
- Use one naming style consistently (PascalCase, Spanish names where practical; keep English names where the object is already English, e.g. `Main Camera`, `Directional Light`, `EventSystem`).
- Save the scene after each completed part.

## Container Adaptation (Important)

Gameplay scenes use the 8 containers (`Sistemas`, `Jugador`, `Enemigos`, `Entorno`, `Gameplay`, `FX`, `UI`, `PostProcessing`). A menu scene has no enemies, pickups, triggers, decals, or post-processing, so creating those containers empty would only add noise.

This scene will use only the containers that actually apply:

```text
Sistemas
Jugador
Entorno
UI
```

The remaining gameplay containers (`Enemigos`, `Gameplay`, `FX`, `PostProcessing`) are intentionally NOT created.

## Target Structure (Reference)

```text
Sistemas
  MenuManager      (Transform, AudioSource, VideoPlayer, MenuInicioManager)
  EventSystem

Jugador
  Main Camera      (Camera, AudioListener)

Entorno
  Directional Light

UI
  Canvas
    Menu
      PanelMenu
        Fondo
        Titulo
        BotonInicio
          TextoInicio
        BotonSalir
          TextoSalir
    Video
      PantallaVideo
```

## Current State (Baseline)

```text
Main Camera
Directional Light
EventSystem
Canvas (RectTransform)
  PanelMenu
    fondo
    B_Inicio
      Text (TMP)
    T_Titulo
    B_Salir
      Text (TMP)
  PantallaVideo
MenuManager      (with VideoPlayer + AudioSource + MenuInicioManager)
```

## Working Rules (Apply to Every Part)

- Make one part at a time.
- After each part, save the scene and run the part review checklist.
- Do not start the next part until the current part passes review.
- If a reference becomes `Missing`, stop and fix before continuing.
- Keep a quick note of any unexpected issue found during the part.

---

## Part 0 — Pre-flight (Baseline)

### Goal

Confirm the scene is in a known good state before reorganizing.

### Actions

- [x] Open `Assets/Scenes/MenuInicio.unity`.
- [x] Confirm the scene loads without console errors caused by missing references.
- [x] Confirm `git status` is clean or that only intended files are modified.
- [x] Confirm the current hierarchy matches the baseline above.
- [x] Create a safety commit/checkpoint before restructuring (recommended).

### Review Checklist (Must Pass)

- [x] Scene opens in Unity without structural errors.
- [x] No unexpected uncommitted changes.
- [x] You know the rollback point (git commit or backup).

---

## Part 1 — Create Top-Level Containers

### Goal

Create the final top-level structure without moving existing objects yet.

### Actions

- [x] Create empty root objects: `Sistemas`, `Jugador`, `Entorno`, `UI`.
- [x] Keep names exactly consistent.
- [x] Do not delete or reparent existing objects yet.

### Expected Result

```text
Sistemas
Jugador
Entorno
UI
(existing scene objects still present)
```

### Review Checklist (Must Pass)

- [x] All 4 containers exist at root level.
- [x] Names are consistent.
- [x] No existing object was moved or renamed yet.
- [x] Scene still saves.

---

## Part 2 — Move Systems

### Goal

Isolate manager and event system objects.

### Actions

- [x] Move `MenuManager` into `Sistemas`.
- [x] Move `EventSystem` into `Sistemas`.
- [x] Do not rename `MenuManager` or `EventSystem`.

### Expected Result

```text
Sistemas
  MenuManager
  EventSystem
```

### Review Checklist (Must Pass)

- [x] Both objects are inside `Sistemas`.
- [x] `MenuManager` keeps `AudioSource`, `VideoPlayer`, and `MenuInicioManager` components.
- [x] `MenuInicioManager` serialized references (`panelMenu`, `pantallaVideo`, `videoPlayer`, clips) are still assigned.
- [x] Play Mode: menu still loads, no missing reference errors.

---

## Part 3 — Camera and Environment

### Goal

Separate camera and lighting.

### Actions

- [x] Move `Main Camera` into `Jugador`.
- [x] Move `Directional Light` into `Entorno`.
- [x] Do not rename these objects.

### Expected Result

```text
Jugador
  Main Camera

Entorno
  Directional Light
```

### Review Checklist (Must Pass)

- [x] `Main Camera` is inside `Jugador` and keeps `Camera` + `AudioListener`.
- [x] `Directional Light` is inside `Entorno` and keeps its `Light` + extra component.
- [x] No loose camera/light remains at root.
- [x] Play Mode: menu camera and lighting look the same.

---

## Part 4 — Reorganize UI

### Goal

Make the Canvas readable by function.

### Actions

- [ ] Move `Canvas` under `UI` (so it becomes `UI/Canvas`).
- [ ] Create UI groups under Canvas: `Menu` and `Video`.
- [ ] Move `PanelMenu` into `Menu`.
- [ ] Move `PantallaVideo` into `Video`.
- [ ] Rename inside `PanelMenu`:
  - `fondo` → `Fondo`
  - `T_Titulo` → `Titulo`
  - `B_Inicio` → `BotonInicio`
  - `B_Salir` → `BotonSalir`
  - `Text (TMP)` inside `BotonInicio` → `TextoInicio`
  - `Text (TMP)` inside `BotonSalir` → `TextoSalir`
- [ ] Do not break UI object references used by `MenuInicioManager` (`panelMenu`, `pantallaVideo`).
- [ ] Save the scene.

### Expected Result

```text
UI
  Canvas
    Menu
      PanelMenu
        Fondo
        Titulo
        BotonInicio
          TextoInicio
        BotonSalir
          TextoSalir
    Video
      PantallaVideo
```

### Review Checklist (Must Pass)

- [ ] All UI elements still exist (none lost during reparent).
- [ ] `MenuInicioManager` references (`panelMenu` = `PanelMenu`, `pantallaVideo` = `PantallaVideo`) still assigned.
- [ ] Buttons still trigger `IniciarJuego` / `SalirDelJuego`.
- [ ] Canvas renders correctly.
- [ ] Play Mode: menu shows, both buttons work, video screen still activates.

---

## Part 5 — Final Cleanup and Validation

### Goal

Confirm the scene is clean, consistent, and safe.

### Actions

- [ ] Remove empty old containers left behind (only if empty and no longer needed).
- [ ] Confirm no loose objects remain at root except the intended top-level containers.
- [ ] Confirm naming consistency across the scene.
- [ ] Save scene.
- [ ] Run a full Play Mode smoke test.

### Final Expected Root

```text
Sistemas
Jugador
Entorno
UI
```

### Final Review Checklist (Must Pass)

- [ ] Root contains only the intended top-level containers.
- [ ] No `Missing` references in inspected components.
- [ ] Menu shows correctly.
- [ ] "Iniciar" plays the intro/backrooms video sequence and transitions to `Escena1`.
- [ ] "Salir" plays the transferencia video (if set) then exits.
- [ ] Scene saves cleanly.

---

## Progress Log

- [x] Part 0 — Pre-flight
- [x] Part 1 — Top-level containers
- [x] Part 2 — Systems
- [x] Part 3 — Camera and environment
- [ ] Part 4 — UI
- [ ] Part 5 — Final cleanup and validation
