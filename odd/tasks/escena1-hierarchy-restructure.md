# Escena1 Hierarchy Restructure

## Objective

Reorganize the `Assets/Scenes/Escena1.unity` scene hierarchy so it is easy to read, safe to maintain, and consistent, without changing gameplay behavior.

## Problem

The scene already has some grouping, but the root is mixed and inconsistent:

- Systems, audio, post-processing, triggers, player, enemies, and environment objects are mixed at root level.
- Naming is inconsistent (Spanish/English and different styles).
- Decorative objects and gameplay interactables are mixed (`Grafitis` and `Objetos`).
- The Canvas contains HUD, Game Over, transition, and jumpscare FX without clear subgroups.

## Why

A clear hierarchy reduces mistakes when editing the scene, makes debugging faster, and prevents accidental breaks as the project grows.

## Scope

- Scene: `Assets/Scenes/Escena1.unity` only.
- Reorganize hierarchy (create containers, rename objects consistently, reparent objects).
- No gameplay logic changes.
- No script changes.
- No asset deletion except objects already confirmed as unused (only if explicitly confirmed during execution).

## Constraints

- Do not break Inspector references.
- Do not rename/reparent based on string lookups (none found in `Assets/Scripts`).
- Keep prefab instances intact; only reparent/rename scene instances.
- Do not mix visual decals with gameplay interactables.
- Use one naming style consistently (recommended: Spanish + PascalCase, keep `Player` / `EventSystem` only if desired; prefer consistent Spanish names where practical).
- Save the scene after each completed part.

## Target Structure (Reference)

```text
Sistemas
  GameOverManager
  EventSystem
  MusicaFondo

Jugador
  Player
    Camera
      SpotLight

Enemigos
  Bacteria

Entorno
  Backrooms
    MitadSuperior
      ...
    MitadInferior
      ...
  Props
    Camacho

Gameplay
  Interactuables
    CajaCuboEsfera
    PiezaCubo
    Vitrina
      PiezaEsfera
  Triggers
    ZonaAlertaCubo
    ZonaAlertaEsfera
  PuntosSonido
    PuntoSonido
    PuntoSonido (1)
    PuntoSonido (2)
  Jumpscares
    Jumpscare
    Jumpscare (1)
    Jumpscare (2)
    Jumpscare (3)
    Jumpscare (4)

FX
  DecalsSangre
    Sangre
    Sangre (1)
    ...
  DecalsFlechas
    Flecha
    Flecha (1)
    ...
  GraffitiCabra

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
    Transicion
      PantallaTransicion
    JumpscareFX
      ImagenSusto
      ImagenSangre
      ImagenSangre1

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

- [ ] Open `Assets/Scenes/Escena1.unity`.
- [ ] Confirm the scene loads without console errors caused by missing references.
- [ ] Confirm `git status` is clean or that only intended files are modified.
- [ ] Confirm the current hierarchy is visible and matches the expected root objects.
- [ ] (Optional but recommended) Create a safety commit/checkpoint before restructuring.

### Expected Result

- Scene opens normally.
- Baseline is known before any hierarchy changes.

### Review Checklist (Must Pass)

- [ ] Scene opens in Unity without structural errors.
- [ ] No unexpected uncommitted changes.
- [ ] You know the rollback point (git commit or backup).

---

## Part 1 — Create Top-Level Containers

### Goal

Create the final top-level structure without moving gameplay-critical children yet (except empty containers).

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
- [x] Names are consistent (same style/prefix).
- [x] No existing object was moved or renamed yet.
- [x] Scene still saves.

---

## Part 2 — Move Systems and Post-Processing

### Goal

Isolate systems/audio and post-processing volumes.

### Actions

- [x] Move `GameOverManager` into `Sistemas`.
- [x] Move `EventSystem` into `Sistemas`.
- [x] Move `musica_fondo` into `Sistemas` and rename to `MusicaFondo` (or agreed name).
- [x] Move `Global Volume` into `PostProcessing` and rename to `GlobalVolume`.
- [x] Move `Global Volume_camaraVHS` into `PostProcessing` and rename to `GlobalVolumeVHS`.
- [x] Decide `Directional Light`: if unused, remove it; if kept for debug, move to `Sistemas` and rename clearly (e.g. `DirectionalLight_Debug`, disabled).

### Expected Result

```text
Sistemas
  GameOverManager
  EventSystem
  MusicaFondo
  (optional) DirectionalLight_Debug

PostProcessing
  GlobalVolume
  GlobalVolumeVHS
```

### Review Checklist (Must Pass)

- [x] No system/volume objects remain loose at root.
- [x] Game Over references still point to the same UI object.
- [x] Background music object is still present and enabled as intended.
- [x] Post-processing volumes still exist and keep their settings.
- [x] Scene plays in editor without new console errors (user validated).

---

## Part 3 — Move Player and Enemies

### Goal

Separate player and enemy actors clearly.

### Actions

- [x] Move `Player` into `Jugador`.
- [x] Confirm `Player` keeps `Camera` and `Spot Light` children.
- [x] Move `bacteria` into `Enemigos` and rename to `Bacteria`.
- [x] Keep `camacho` untouched for now (handled in Environment part).

### Expected Result

```text
Jugador
  Player
    Camera
      Spot Light

Enemigos
  Bacteria
```

### Review Checklist (Must Pass)

- [x] Player hierarchy is unchanged internally.
- [x] Player camera and spotlight are still children of Player/Camera as before.
- [x] Bacteria references (if any) remain valid in Inspector (references are by component/fileID, not name).
- [x] Enter Play Mode: player spawns/works normally, camera works, no missing reference errors (user validated).

---

## Part 4 — Reorganize Environment (Backrooms + Props)

### Goal

Keep environment geometry/props separated and readable.

### Actions

- [x] Move `backrooms` into `Entorno`.
- [x] Rename `backrooms` children to `MitadSuperior` and `MitadInferior` (or keep equivalent clear names).
- [x] Keep duplicated prefab names inside halves as-is unless you also update prefab naming safely; do not break prefab instances.
- [x] Create `Props` under `Entorno`.
- [x] Move `camacho` into `Entorno/Props` and rename to `Camacho`.

### Expected Result

```text
Entorno
  Backrooms
    MitadSuperior
      ...
    MitadInferior
      ...
  Props
    Camacho
```

### Review Checklist (Must Pass)

- [x] Backrooms geometry remains in place visually.
- [x] No mesh/collider objects disappeared from the scene.
- [x] Camacho remains in the same world position.
- [x] Play Mode: environment looks the same, collisions/navigation are unchanged.

---

## Part 5 — Reorganize Gameplay (Interactables, Triggers, Sounds, Jumpscares)

### Goal

Group gameplay logic by function.

### Actions

- [x] Create `Gameplay/Interactuables`.
- [x] Move `Caja_Cubo_Esfera` into `Interactuables`.
- [x] Move `Pieza_Cubo` into `Interactuables`.
- [x] Move `vitrina` into `Interactuables` (keep `Pieza_Esfera` as child of `vitrina`).
- [x] Create `Gameplay/Triggers`.
- [x] Move `zona_alerta_cubo` and `zona_alerta_esfera` into `Triggers` (rename consistently, e.g. `ZonaAlertaCubo`, `ZonaAlertaEsfera`).
- [x] Move `zona_sonidos` into `Gameplay` and rename to `PuntosSonido`; rename children consistently (`PuntoSonido`, `PuntoSonido1/2` or keep numbered style but consistent).
- [x] Move `jumpscares` into `Gameplay` and rename container/children consistently.

### Expected Result

```text
Gameplay
  Interactuables
    CajaCuboEsfera
    PiezaCubo
    Vitrina
      PiezaEsfera
  Triggers
    ZonaAlertaCubo
    ZonaAlertaEsfera
  PuntosSonido
    ...
  Jumpscares
    ...
```

### Review Checklist (Must Pass)

- [x] `Pieza_Esfera` is still a child of `Vitrina` (critical).
- [x] Interactable objects keep their components (colliders/scripts) and Inspector references.
- [x] Trigger objects keep their colliders/scripts and references.
- [x] Jumpscare objects keep their references (image/audio/targets) intact.
- [x] Sound points keep their components.
- [x] Play Mode: pickup, triggers, sounds, and jumpscares still work.

---

## Part 6 — Reorganize FX / Decals

### Goal

Separate visual world FX from gameplay.

### Actions

- [x] Create `FX/DecalsSangre`, `FX/DecalsFlechas`, `FX/GraffitiCabra` (or a similar clear structure).
- [x] Move `Grafitis/cabra` to `FX/GraffitiCabra` (or keep object name `Cabra` under that group).
- [x] Move all children from `Grafitis/sangres` to `FX/DecalsSangre`.
- [x] Move all children from `Grafitis/flechas` to `FX/DecalsFlechas`.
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
```

### Review Checklist (Must Pass)

- [x] All blood decals are present (same count as before).
- [x] All arrow decals are present (same count as before).
- [x] Cabra decal remains in the same world position.
- [x] No gameplay object was accidentally moved into `FX`.
- [x] Play Mode: visuals look the same.

---

## Part 7 — Reorganize UI Canvas

### Goal

Make the Canvas readable by function.

### Actions

- [x] Move `Canvas` under `UI` (or keep `Canvas` root but grouped; preferred: `UI/Canvas`).
- [x] Create UI groups under Canvas: `HUD`, `GameOver`, `Transicion`, `JumpscareFX`.
- [x] Move `TextContadorPiezas` and `TextoAvisoInteraccion` into `HUD`.
- [x] Move `Panel_GameOver` into `GameOver`.
- [x] Move `PantallaTransicion` into `Transicion`.
- [x] Move `Imagen_susto`, `Image_sangre`, `Image_sangre1` into `JumpscareFX`.
- [x] Rename UI objects consistently (recommended): `TextoAvisoInteraccion`, `TextoContadorPiezas`, `PanelGameOver`, `TextoMuerto`, `BotonReiniciar`, `BotonSalir`, `TextoReiniciar`, `TextoSalir`, `PantallaTransicion`, `ImagenSusto`, `ImagenSangre`, `ImagenSangre1`.
- [x] Do not break UI object references used by scripts.

### Expected Result

```text
UI
  Canvas
    HUD
    GameOver
    Transicion
    JumpscareFX
```

### Review Checklist (Must Pass)

- [x] All UI elements still exist (none lost during reparent).
- [x] Script references to UI (counter, interaction text, game over panel, jumpscare image, transition screen) are still assigned.
- [x] Canvas still renders correctly.
- [x] Play Mode: HUD shows, interaction text appears, game over screen works, jumpscare/transition visuals still work.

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
- [x] Enemy behavior starts as before (user validated).
- [x] UI (HUD, game over, transition) works (user validated).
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
