# Assets Folder Restructure

## Objective

Reorganize the `Assets/` folder so project assets are easy to find and maintain, using a simple structure similar in spirit to the scene hierarchy cleanup, without breaking Unity references.

## Problem

The `Assets/` root is mixed and hard to scan:

- Project assets, third-party packages, and config folders are mixed at the same level.
- Room/prop assets are split across many root folders (`backrooms`, `camacho`, `perseguidor`, `Global_escena_juego`, `recursos_cuarto_*`).
- Media assets are split (`Imagenes`, `musica`, `videos`, `Shaders`).
- Loose files live in root (`CUBO_CLASICADOR.fbx`, `Triangulo.fbx`, `ESCENA_JUEGO.unity.bak`, `Readme.asset`, `InputSystem_Actions.inputactions`).

## Why

A simple, consistent folder structure makes assets faster to find and reduces mistakes when importing or editing content.

## Scope

- Folder organization under `Assets/` only.
- Move/rename folders and assets to a clearer structure.
- No gameplay logic changes.
- No script changes.
- No asset deletion unless explicitly confirmed (except obvious junk like `.bak` moved out of `Assets/`).

## Constraints (Critical)

- **Move assets inside Unity's Project window only** (drag/drop). Do not move project assets with the OS file explorer or terminal.
- Keep `.meta` files paired with their assets (Unity handles this when moves are done inside Unity).
- Do not rename/move special Unity folders: `Editor/`, any `Resources/` folder.
- Do not restructure third-party/package folders unless confirmed safe: `TextMesh Pro/`, `VHSEffectURP/`, `TutorialInfo/`, `Settings/`.
- Keep `Scenes/` and `Scripts/` working as-is.
- Do one part at a time, save project, and check Console after each part.
- If references break or Console shows new errors, stop and fix before continuing.

## Special Folders (Do Not Touch)

- `Assets/Editor/` (Unity special folder)
- `Assets/TextMesh Pro/Resources/` (Unity special folder)
- `Assets/VHSEffectURP/Resources/` (Unity special folder)
- `Assets/Settings/` (project settings/assets; leave in place unless you know a reference needs it)
- `Assets/TextMesh Pro/` (third-party/package content)
- `Assets/VHSEffectURP/` (third-party/effect content)
- `Assets/TutorialInfo/` (template content)

## Target Structure (Simple)

```text
Assets/
  Scenes/
  Scripts/
  Art/
    Imagenes/
    Musica/
    Videos/
    Shaders/
  Entorno/
    Backrooms/
    Camacho/
    Perseguidor/
    Global/
    CuartoEsfera/
    CuartoEstrella/
    CuartoTriangulo/
    Modelos/
  Prefabs/              (optional, only if useful)
  Settings/             (keep)
  Editor/               (keep)
  TextMesh Pro/         (keep)
  VHSEffectURP/         (keep)
  TutorialInfo/         (keep)
  InputSystem_Actions.inputactions (keep or move only if confirmed safe)
  Readme.asset          (optional keep)
```

Notes:
- This is a simple target, not a strict professional taxonomy.
- Folder names can be adjusted slightly, but keep them consistent.
- Prefer grouping by how you actually work (rooms/props/media).

## Current State (Baseline)

Root folders/files (mixed):
- `backrooms/`, `camacho/`, `perseguidor/`, `Global_escena_juego/`
- `recursos_cuarto_esfera/`, `Recursos_cuarto_estrella/`, `Recursos_cuarto_triangulo/`
- `Imagenes/`, `musica/`, `videos/`, `Shaders/`
- `Scenes/`, `Scripts/`, `Settings/`, `Editor/`
- `TextMesh Pro/`, `VHSEffectURP/`, `TutorialInfo/`
- Loose root files: `CUBO_CLASICADOR.fbx`, `Triangulo.fbx`, `ESCENA_JUEGO.unity.bak`, `Readme.asset`, `InputSystem_Actions.inputactions`

## Working Rules (Apply to Every Part)

- Move one small group at a time inside Unity.
- After each move group: save project/scenes, check Console, and do a quick visual/reference check.
- Do not mass-move everything in one shot.
- Keep names consistent (prefer clear Spanish names already used in project, or simple English where already used).
- If Unity asks to "Fix" references or shows missing assets, stop and resolve immediately.
- Record any unexpected issue before continuing.

---

## Part 0 — Pre-flight (Safety)

### Goal

Confirm the project is safe to reorganize.

### Actions

- [x] Confirm you are on the correct branch and `git status` is understood.
- [x] Create a safety commit/checkpoint before moving assets.
- [x] Open the Unity project and confirm it loads without new errors.
- [x] Confirm `Scenes/` and `Scripts/` are present and unchanged.
- [x] Identify special folders that must not be moved (`Editor`, `Resources`, third-party folders).

### Review Checklist (Must Pass)

- [x] Safety checkpoint exists (commit/backup).
- [x] Project opens normally in Unity.
- [x] No new Console errors before starting.
- [x] Special folders are identified.

---

## Part 1 — Create Top-Level Folders

### Goal

Create the simple target structure before moving assets.

### Actions

- [x] In Unity Project window, create top-level folders: `Art`, `Entorno` (and `Prefabs` only if you want it now).
- [x] Inside `Art`, create: `Imagenes`, `Musica`, `Videos`, `Shaders` (or keep existing names style, but be consistent).
- [x] Inside `Entorno`, create: `Backrooms`, `Camacho`, `Perseguidor`, `Global`, `CuartoEsfera`, `CuartoEstrella`, `CuartoTriangulo`, `Modelos`.
- [x] Do not move assets yet.

### Review Checklist (Must Pass)

- [x] New folders exist in Unity.
- [x] No assets moved yet.
- [x] Console shows no new errors.

---

## Part 2 — Organize Media Assets (Safe Batch)

### Goal

Group media assets into `Art/` without touching third-party folders.

### Actions

- [x] Move `Imagenes/` content/folder into `Art/Imagenes/` (inside Unity).
- [x] Move `musica/` content/folder into `Art/Musica/` (inside Unity).
- [x] Move `videos/` content/folder into `Art/Videos/` (inside Unity).
- [x] Move `Shaders/` into `Art/Shaders/` (or keep `Shaders/` at root if you prefer; pick one and be consistent).
- [x] Save project and check Console.

### Review Checklist (Must Pass)

- [x] Media folders are in their target location.
- [x] No missing material/texture/video/audio references in Console.
- [x] Menu/scene visuals still find their assets (quick smoke check).

---

## Part 3 — Organize Environment/Room Assets

### Goal

Group room/prop assets under `Entorno/`.

### Actions

- [ ] Move `backrooms/` -> `Entorno/Backrooms/`.
- [ ] Move `camacho/` -> `Entorno/Camacho/`.
- [ ] Move `perseguidor/` -> `Entorno/Perseguidor/`.
- [ ] Move `Global_escena_juego/` -> `Entorno/Global/`.
- [ ] Move `recursos_cuarto_esfera/` -> `Entorno/CuartoEsfera/`.
- [ ] Move `Recursos_cuarto_estrella/` -> `Entorno/CuartoEstrella/`.
- [ ] Move `Recursos_cuarto_triangulo/` -> `Entorno/CuartoTriangulo/`.
- [ ] Move loose root FBX files (`CUBO_CLASICADOR.fbx`, `Triangulo.fbx`) into `Entorno/Modelos/` (or the most relevant room folder).
- [ ] Save project and check Console after each small batch.

### Review Checklist (Must Pass)

- [ ] Room/prop assets are grouped under `Entorno/`.
- [ ] No new missing prefab/material/model references.
- [ ] `Escena1` and `Escena2` still open and key objects look correct.

---

## Part 4 — Clean Root (Careful)

### Goal

Leave `Assets/` root clean without touching risky files.

### Actions

- [ ] Move `ESCENA_JUEGO.unity.bak` out of `Assets/` (or delete only if you are sure it is not needed).
- [ ] Decide what to do with `Readme.asset` (keep at root or move to `TutorialInfo/`/docs area) — only if safe.
- [ ] Keep `InputSystem_Actions.inputactions` in place unless you verify it is safe to move.
- [ ] Confirm no project asset folders remain duplicated (old empty folders removed only if empty).

### Review Checklist (Must Pass)

- [ ] No `.bak` junk inside `Assets/`.
- [ ] Root contains only expected top-level folders/files.
- [ ] No new Console errors.

---

## Part 5 — Final Validation

### Goal

Confirm the restructure did not break the project.

### Actions

- [ ] Save project.
- [ ] Check Console (no new missing-reference errors).
- [ ] Open `MenuInicio`, `Escena1`, and `Escena2`.
- [ ] Quick Play Mode smoke test on main scenes (menu loads, scene transitions/assets present).

### Final Review Checklist (Must Pass)

- [ ] Assets are organized in a simple, consistent structure.
- [ ] Special/third-party folders were not broken.
- [ ] No missing references introduced by the move.
- [ ] Scenes open and basic smoke tests pass.

---

## Progress Log

- [x] Part 0 — Pre-flight (Safety)
- [x] Part 1 — Create top-level folders
- [x] Part 2 — Organize media assets
- [ ] Part 3 — Organize environment/room assets
- [ ] Part 4 — Clean root (careful)
- [ ] Part 5 — Final validation

## Notes / Issues

- 
