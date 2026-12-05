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
_Sistemas
  GameOverManager
  EventSystem
  MusicaFondo

_Jugador
  Player
    Camera
      SpotLight

_Enemigos
  Bacteria

_Entorno
  Backrooms
    MitadSuperior
      ...
    MitadInferior
      ...
  Props
    Camacho

_Gameplay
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

_FX
  DecalsSangre
    Sangre
    Sangre (1)
    ...
  DecalsFlechas
    Flecha
    Flecha (1)
    ...
  GraffitiCabra

_UI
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

_PostProcessing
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

- [ ] Create empty root objects: `_Sistemas`, `_Jugador`, `_Enemigos`, `_Entorno`, `_Gameplay`, `_FX`, `_UI`, `_PostProcessing`.
- [ ] Keep names exactly consistent.
- [ ] Do not delete or reparent existing objects yet.

### Expected Result

```text
_Sistemas
_Jugador
_Enemigos
_Entorno
_Gameplay
_FX
_UI
_PostProcessing
(existing scene objects still present)
```

### Review Checklist (Must Pass)

- [ ] All 8 containers exist at root level.
- [ ] Names are consistent (same style/prefix).
- [ ] No existing object was moved or renamed yet.
- [ ] Scene still saves.

---

## Part 2 — Move Systems and Post-Processing

### Goal

Isolate systems/audio and post-processing volumes.

### Actions

- [ ] Move `GameOverManager` into `_Sistemas`.
- [ ] Move `EventSystem` into `_Sistemas`.
- [ ] Move `musica_fondo` into `_Sistemas` and rename to `MusicaFondo` (or agreed name).
- [ ] Move `Global Volume` into `_PostProcessing` and rename to `GlobalVolume`.
- [ ] Move `Global Volume_camaraVHS` into `_PostProcessing` and rename to `GlobalVolumeVHS`.
- [ ] Decide `Directional Light`: if unused, remove it; if kept for debug, move to `_Sistemas` and rename clearly (e.g. `DirectionalLight_Debug`, disabled).

### Expected Result

```text
_Sistemas
  GameOverManager
  EventSystem
  MusicaFondo
  (optional) DirectionalLight_Debug

_PostProcessing
  GlobalVolume
  GlobalVolumeVHS
```

### Review Checklist (Must Pass)

- [ ] No system/volume objects remain loose at root.
- [ ] Game Over references still point to the same UI object.
- [ ] Background music object is still present and enabled as intended.
- [ ] Post-processing volumes still exist and keep their settings.
- [ ] Scene plays in editor without new console errors.

---

## Part 3 — Move Player and Enemies

### Goal

Separate player and enemy actors clearly.

### Actions

- [ ] Move `Player` into `_Jugador`.
- [ ] Confirm `Player` keeps `Camera` and `Spot Light` children.
- [ ] Move `bacteria` into `_Enemigos` and rename to `Bacteria`.
- [ ] Keep `camacho` untouched for now (handled in Environment part).

### Expected Result

```text
_Jugador
  Player
    Camera
      Spot Light

_Enemigos
  Bacteria
```

### Review Checklist (Must Pass)

- [ ] Player hierarchy is unchanged internally.
- [ ] Player camera and spotlight are still children of Player/Camera as before.
- [ ] Bacteria references (if any) remain valid in Inspector.
- [ ] Enter Play Mode: player spawns/works normally, camera works, no missing reference errors.

---

## Part 4 — Reorganize Environment (Backrooms + Props)

### Goal

Keep environment geometry/props separated and readable.

### Actions

- [ ] Move `backrooms` into `_Entorno`.
- [ ] Rename `backrooms` children to `MitadSuperior` and `MitadInferior` (or keep equivalent clear names).
- [ ] Keep duplicated prefab names inside halves as-is unless you also update prefab naming safely; do not break prefab instances.
- [ ] Create `Props` under `_Entorno`.
- [ ] Move `camacho` into `_Entorno/Props` and rename to `Camacho`.

### Expected Result

```text
_Entorno
  Backrooms
    MitadSuperior
      ...
    MitadInferior
      ...
  Props
    Camacho
```

### Review Checklist (Must Pass)

- [ ] Backrooms geometry remains in place visually.
- [ ] No mesh/collider objects disappeared from the scene.
- [ ] Camacho remains in the same world position.
- [ ] Play Mode: environment looks the same, collisions/navigation are unchanged.

---

## Part 5 — Reorganize Gameplay (Interactables, Triggers, Sounds, Jumpscares)

### Goal

Group gameplay logic by function.

### Actions

- [ ] Create `_Gameplay/Interactuables`.
- [ ] Move `Caja_Cubo_Esfera` into `Interactuables`.
- [ ] Move `Pieza_Cubo` into `Interactuables`.
- [ ] Move `vitrina` into `Interactuables` (keep `Pieza_Esfera` as child of `vitrina`).
- [ ] Create `_Gameplay/Triggers`.
- [ ] Move `zona_alerta_cubo` and `zona_alerta_esfera` into `Triggers` (rename consistently, e.g. `ZonaAlertaCubo`, `ZonaAlertaEsfera`).
- [ ] Move `zona_sonidos` into `_Gameplay` and rename to `PuntosSonido`; rename children consistently (`PuntoSonido`, `PuntoSonido1/2` or keep numbered style but consistent).
- [ ] Move `jumpscares` into `_Gameplay` and rename container/children consistently.

### Expected Result

```text
_Gameplay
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

- [ ] `Pieza_Esfera` is still a child of `Vitrina` (critical).
- [ ] Interactable objects keep their components (colliders/scripts) and Inspector references.
- [ ] Trigger objects keep their colliders/scripts and references.
- [ ] Jumpscare objects keep their references (image/audio/targets) intact.
- [ ] Sound points keep their components.
- [ ] Play Mode: pickup, triggers, sounds, and jumpscares still work.

---

## Part 6 — Reorganize FX / Decals

### Goal

Separate visual world FX from gameplay.

### Actions

- [ ] Create `_FX/DecalsSangre`, `_FX/DecalsFlechas`, `_FX/GraffitiCabra` (or a similar clear structure).
- [ ] Move `Grafitis/cabra` to `_FX/GraffitiCabra` (or keep object name `Cabra` under that group).
- [ ] Move all children from `Grafitis/sangres` to `_FX/DecalsSangre`.
- [ ] Move all children from `Grafitis/flechas` to `_FX/DecalsFlechas`.
- [ ] Remove now-empty `Grafitis` container if it is empty.

### Expected Result

```text
_FX
  DecalsSangre
    ...
  DecalsFlechas
    ...
  GraffitiCabra
    Cabra
```

### Review Checklist (Must Pass)

- [ ] All blood decals are present (same count as before).
- [ ] All arrow decals are present (same count as before).
- [ ] Cabra decal remains in the same world position.
- [ ] No gameplay object was accidentally moved into `_FX`.
- [ ] Play Mode: visuals look the same.

---

## Part 7 — Reorganize UI Canvas

### Goal

Make the Canvas readable by function.

### Actions

- [ ] Move `Canvas` under `_UI` (or keep `Canvas` root but grouped; preferred: `_UI/Canvas`).
- [ ] Create UI groups under Canvas: `HUD`, `GameOver`, `Transicion`, `JumpscareFX`.
- [ ] Move `TextContadorPiezas` and `TextoAvisoInteraccion` into `HUD`.
- [ ] Move `Panel_GameOver` into `GameOver`.
- [ ] Move `PantallaTransicion` into `Transicion`.
- [ ] Move `Imagen_susto`, `Image_sangre`, `Image_sangre1` into `JumpscareFX`.
- [ ] Rename UI objects consistently (recommended): `TextoAvisoInteraccion`, `TextoContadorPiezas`, `PanelGameOver`, `TextoMuerto`, `BotonReiniciar`, `BotonSalir`, `TextoReiniciar`, `TextoSalir`, `PantallaTransicion`, `ImagenSusto`, `ImagenSangre`, `ImagenSangre1`.
- [ ] Do not break UI object references used by scripts.

### Expected Result

```text
_UI
  Canvas
    HUD
    GameOver
    Transicion
    JumpscareFX
```

### Review Checklist (Must Pass)

- [ ] All UI elements still exist (none lost during reparent).
- [ ] Script references to UI (counter, interaction text, game over panel, jumpscare image, transition screen) are still assigned.
- [ ] Canvas still renders correctly.
- [ ] Play Mode: HUD shows, interaction text appears, game over screen works, jumpscare/transition visuals still work.

---

## Part 8 — Final Cleanup and Validation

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
_Sistemas
_Jugador
_Enemigos
_Entorno
_Gameplay
_FX
_UI
_PostProcessing
```

### Final Review Checklist (Must Pass)

- [ ] Root contains only the intended top-level containers.
- [ ] No `Missing` references in inspected components.
- [ ] Player movement/camera works.
- [ ] Interactions/pickups work.
- [ ] Triggers/sounds/jumpscares work.
- [ ] Enemy behavior starts as before.
- [ ] UI (HUD, game over, transition) works.
- [ ] Scene saves cleanly.

## Progress Log

- [ ] Part 0 — Pre-flight
- [ ] Part 1 — Top-level containers
- [ ] Part 2 — Systems and post-processing
- [ ] Part 3 — Player and enemies
- [ ] Part 4 — Environment
- [ ] Part 5 — Gameplay
- [ ] Part 6 — FX / decals
- [ ] Part 7 — UI / Canvas
- [ ] Part 8 — Final cleanup and validation

## Notes / Issues Found

- (add notes here during execution)
