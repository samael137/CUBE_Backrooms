# Escena2 Hierarchy Restructure

## Objective

Reorganize the `Assets/Scenes/Escena2.unity` scene hierarchy so it is easy to read, safe to maintain, and consistent with the structure used in `Escena1`, without changing gameplay behavior.

## Problem

The root hierarchy is mixed and inconsistent:

- Systems, audio, post-processing, triggers, player, UI, and environment objects are mixed at root level.
- Naming is inconsistent (`PanelFInal`, `TextContadorPiezas`, `Image_sangre`, `zona_sonidos`, `zonaAlerta`, `parte_mitad_*`, etc.).
- Gameplay objects are mixed inside `backrooms/Objetos`.
- FX/decals are mixed inside `Grafitis`, and there are extra decal objects (`piramide`, `estrella`, stray prefab) mixed at the same level.
- The Canvas contains HUD, Game Over, final panel, transition, and jumpscare FX without clear subgroups.

## Why

A clear hierarchy reduces mistakes when editing the scene, makes debugging faster, and keeps Escena2 aligned with Escena1.

## Scope

- Scene: `Assets/Scenes/Escena2.unity` only.
- Reorganize hierarchy (create containers, rename objects consistently, reparent objects).
- No gameplay logic changes.
- No script changes.
- No asset deletion except objects already confirmed as unused (only if explicitly confirmed during execution).

## Constraints

- Do not break Inspector references.
- Do not rename/reparent based on string lookups unless verified in `Assets/Scripts`.
- Keep prefab instances intact; only reparent/rename scene instances.
- Do not mix visual decals with gameplay interactables.
- Use one naming style consistently (PascalCase, Spanish names where practical; keep `Player` / `EventSystem` if desired).
- Save the scene after each completed part.

## Target Structure (Reference)

```text
Sistemas
  GameOverManager
  EventSystem
  AudioSource (or MusicaFondo)

Jugador
  Player
    Camera
      SpotLight

Enemigos
  (enemy objects if present)

Entorno
  Backrooms
    MitadSuperior
      ...
    MitadInferior
      ...
  Props
    (none currently)

Gameplay
  Interactuables
    CajaTrianguloEstrella
    PiezaTriangulo
    PiezaEstrella
  Triggers
    ZonaAlerta
  PuntosSonido
    ...
  Jumpscares
    ...

FX
  DecalsSangre
    ...
  DecalsFlechas
    ...
  GraffitiCabra
    Cabra
  DecalsExtra (or named groups)
    Piramide
    Estrella

UI
  Canvas
    HUD
      TextoContadorPiezas
      TextoAvisoInteraccion
    GameOver
      PanelGameOver
        TextoMuerto
        BotonReiniciar
          TextoReiniciar
        BotonSalir
          TextoSalir
    Final
      PanelFinal
        ...
    Transicion
      PantallaTransicion
    JumpscareFX
      ImagenSusto

PostProcessing
  GlobalVolume
  GlobalVolumeVHS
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

- [x] Open `Assets/Scenes/Escena2.unity`.
- [x] Confirm the scene loads without console errors caused by missing references.
- [x] Confirm `git status` is clean or that only intended files are modified.
- [x] Confirm the current hierarchy is visible and matches the expected root objects.
- [x] (Optional but recommended) Create a safety commit/checkpoint before restructuring.

### Expected Result

- Scene opens normally.
- Baseline is known before any hierarchy changes.

### Review Checklist (Must Pass)

- [x] Scene opens in Unity without structural errors.
- [x] No unexpected uncommitted changes.
- [x] You know the rollback point (git commit or backup).

---

## Part 1 — Create Top-Level Containers

### Goal

Create the final top-level structure without moving existing objects yet.

### Actions

- [x] Create empty root objects: `Sistemas`, `Jugador`, `Enemigos`, `Entorno`, `Gameplay`, `FX`, `UI`, `PostProcessing`.
- [x] Keep names exactly consistent.
- [x] Do not delete or reparent existing objects yet.

### Expected Result

```text
Sistemas
Jugador
Enemigos
Entorno
Gameplay
FX
UI
PostProcessing
(existing scene objects still present)
```

### Review Checklist (Must Pass)

- [x] All 8 containers exist at root level.
- [x] Names are consistent.
- [x] No existing object was moved or renamed yet.
- [x] Scene still saves.

---

## Part 2 — Move Systems and Post-Processing

### Goal

Isolate systems/audio and post-processing volumes.

### Actions

- [x] Move `GameOverManager` into `Sistemas`.
- [x] Move `EventSystem` into `Sistemas`.
- [x] Move `Audio Source` into `Sistemas` and rename clearly (e.g. `MusicaFondo` or `AudioAmbiente`) after confirming its role.
- [x] Move `Global Volume` into `PostProcessing` and rename to `GlobalVolume`.
- [x] Move `Global Volume_camaraVHS` into `PostProcessing` and rename to `GlobalVolumeVHS`.
- [x] Decide `Directional Light`: if unused, remove it; if kept for debug, move to `Sistemas` and rename clearly (e.g. `DirectionalLight_Debug`, disabled).

### Expected Result

```text
Sistemas
  GameOverManager
  EventSystem
  MusicaFondo (or equivalent)
  (optional) DirectionalLight_Debug

PostProcessing
  GlobalVolume
  GlobalVolumeVHS
```

### Review Checklist (Must Pass)

- [x] No system/volume objects remain loose at root.
- [x] Game Over references still point to the same UI object.
- [x] Audio object is still present and enabled as intended.
- [x] Post-processing volumes still exist and keep their settings.
- [x] Scene plays in editor without new console errors (user validated).

---

## Part 3 — Move Player and Enemies

### Goal

Separate player and enemy actors clearly.

### Actions

- [x] Move `Player` into `Jugador`.
- [x] Confirm `Player` keeps `Camera` and `Spot Light` children.
- [x] If an enemy object exists in this scene (e.g. `Bacteria`), move it into `Enemigos` and rename consistently.
- [x] If no enemy object exists, leave `Enemigos` empty.

### Expected Result

```text
Jugador
  Player
    Camera
      Spot Light

Enemigos
  (enemy objects if present)
```

### Review Checklist (Must Pass)

- [x] Player hierarchy is unchanged internally.
- [x] Camera and spotlight remain under Player/Camera as before.
- [x] Any enemy references remain valid in Inspector.
- [x] Enter Play Mode: player/camera works, no missing reference errors (user validated).

---

## Part 4 — Reorganize Environment (Backrooms)

### Goal

Keep environment geometry readable and consistent with Escena1.

### Actions

- [x] Move `backrooms` into `Entorno`.
- [x] Rename `backrooms` children to `MitadSuperior` and `MitadInferior` (or keep equivalent clear names).
- [x] Keep duplicated prefab names inside halves as-is unless you also update prefab naming safely; do not break prefab instances.
- [x] Create `Props` under `Entorno` if needed (can remain empty for now).

### Expected Result

```text
Entorno
  Backrooms
    MitadSuperior
      ...
    MitadInferior
      ...
  Props
```

### Review Checklist (Must Pass)

- [x] Backrooms geometry remains in place visually.
- [x] No mesh/collider objects disappeared from the scene.
- [x] Play Mode: environment looks the same, collisions/navigation are unchanged (user validated).

---

## Part 5 — Reorganize Gameplay (Interactables, Triggers, Sounds, Jumpscares)

### Goal

Group gameplay logic by function.

### Actions

- [x] Create `Gameplay/Interactuables`.
- [x] Move `Caja_Triangulo_Estrella` into `Interactuables` (rename consistently, e.g. `CajaTrianguloEstrella`).
- [x] Move `Pieza_Triangulo` into `Interactuables` (rename consistently, e.g. `PiezaTriangulo`).
- [x] Move `Pieza_Estrella` into `Interactuables` (rename consistently, e.g. `PiezaEstrella`).
- [x] Create `Gameplay/Triggers`.
- [x] Move `zonaAlerta` into `Triggers` (rename consistently, e.g. `ZonaAlerta`).
- [x] Move `zona_sonidos` into `Gameplay` and rename to `PuntosSonido`; rename children consistently.
- [x] Move `jumpscares` into `Gameplay` and rename container/children consistently.

### Expected Result

```text
Gameplay
  Interactuables
    CajaTrianguloEstrella
    PiezaTriangulo
    PiezaEstrella
  Triggers
    ZonaAlerta
  PuntosSonido
    ...
  Jumpscares
    ...
```

### Review Checklist (Must Pass)

- [x] Interactable objects keep their components (colliders/scripts) and Inspector references.
- [x] Trigger objects keep their colliders/scripts and references.
- [x] Jumpscare objects keep their references (image/audio/targets) intact.
- [x] Sound points keep their components.
- [x] Play Mode: pickups, triggers, sounds, and jumpscares still work (user validated).

---

## Part 6 — Reorganize FX / Decals

### Goal

Separate visual world FX from gameplay.

### Actions

- [x] Create `FX/DecalsSangre`, `FX/DecalsFlechas`, `FX/GraffitiCabra` (or a similar clear structure).
- [x] Move `Grafitis/cabra` to `FX/GraffitiCabra` (or keep object name `Cabra` under that group).
- [x] Move all children from `Grafitis/sangres` to `FX/DecalsSangre`.
- [x] Move all children from `Grafitis/flechas` to `FX/DecalsFlechas`.
- [x] Move/organize extra decal objects currently inside `Grafitis` (`piramide`, `estrella`, and any stray decal prefab) into clear FX groups (e.g. `FX/DecalsExtra` or specific groups). Do not leave them loose in `Grafitis`.
- [x] Remove now-empty `Grafitis` container if it is empty.

### Expected Result

```text
FX
  DecalsSangre
    ...
  DecalsFlechas
    ...
  GraffitiCabra
    Cabra
  DecalsExtra
    Piramide
    Estrella
    (any other decal moved out of Grafitis)
```

### Review Checklist (Must Pass)

- [x] All blood decals are present (same count as before).
- [x] All arrow decals are present (same count as before).
- [x] Cabra/piramide/estrella decals remain in the same world positions.
- [x] No gameplay object was accidentally moved into `FX`.
- [x] Play Mode: visuals look the same (user validated).

---

## Part 7 — Reorganize UI Canvas

### Goal

Make the Canvas readable by function.

### Actions

- [x] Move `Canvas` under `UI` (preferred: `UI/Canvas`).
- [x] Create UI groups under Canvas: `HUD`, `GameOver`, `Final`, `Transicion`, `JumpscareFX` (adjust only if scene needs a different group).
- [x] Move `TextContadorPiezas` and `TextoAvisoInteraccion` into `HUD`.
- [x] Move `Panel_GameOver` into `GameOver`.
- [x] Move `PanelFInal` into `Final` and rename consistently to `PanelFinal` (verify references before/after).
- [x] Move `PantallaTransicion` into `Transicion`.
- [x] Move `Imagen_susto` into `JumpscareFX`.
- [x] Rename UI objects consistently (recommended): `TextoAvisoInteraccion`, `TextoContadorPiezas`, `PanelGameOver`, `TextoMuerto`, `BotonReiniciar`, `BotonSalir`, `TextoReiniciar`, `TextoSalir`, `PanelFinal`, `PantallaTransicion`, `ImagenSusto`.
- [x] Do not break UI object references used by scripts.

### Expected Result

```text
UI
  Canvas
    HUD
    GameOver
    Final
    Transicion
    JumpscareFX
```

### Review Checklist (Must Pass)

- [x] All UI elements still exist (none lost during reparent).
- [x] Script references to UI (counter, interaction text, game over panel, final panel, jumpscare image, transition screen) are still assigned.
- [x] Canvas still renders correctly.
- [x] Play Mode: HUD shows, interaction text appears, game over/final screen works, jumpscare/transition visuals still work (user validated).

---

## Part 8 — Final Cleanup and Validation

### Goal

Confirm the scene is clean, consistent, and safe.

### Actions

- [x] Remove empty old containers left behind (only if empty and no longer needed).
- [x] Confirm no loose objects remain at root except the intended top-level containers.
- [x] Confirm naming consistency across the scene.
- [x] Save scene.
- [x] Run a full Play Mode smoke test (user validated).

### Final Expected Root

```text
Sistemas
Jugador
Enemigos
Entorno
Gameplay
FX
UI
PostProcessing
```

### Final Review Checklist (Must Pass)

- [x] Root contains only the intended top-level containers.
- [x] No `Missing` references in inspected components (user validated).
- [x] Player movement/camera works (user validated).
- [x] Interactions/pickups work (user validated).
- [x] Triggers/sounds/jumpscares work (user validated).
- [x] Enemy behavior (if present) starts as before (user validated).
- [x] UI (HUD, game over, final, transition) works (user validated).
- [x] Scene saves cleanly.

## Progress Log

- [x] Part 0 — Pre-flight
- [x] Part 1 — Top-level containers
- [x] Part 2 — Systems and post-processing
- [x] Part 3 — Player and enemies
- [x] Part 4 — Environment
- [x] Part 5 — Gameplay
- [x] Part 6 — FX / decals
- [x] Part 7 — UI / Canvas
- [x] Part 8 — Final cleanup and validation

## Notes / Issues Found

- (add notes here during execution)
