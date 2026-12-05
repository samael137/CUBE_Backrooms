# Console Errors Cleanup (Escena1)

## Objective

Remove console errors/warnings visible when opening/running `Escena1` so the project has a clean baseline before scene hierarchy restructuring.

## Problem

When opening `Escena1`, the console shows:

1. **Real render error (root cause):**
   - `ArgumentException: Texture using Explicit size mode was create with either width or height at zero.`
   - Source: `Assets/VHSEffectURP/VHSRendererFeature.cs` (around line ~348, `CreateTexture(...)`).
   - This breaks the render graph and triggers cascading errors:
     - `Render Graph Execution error`
     - `InvalidOperationException: ... ZBinningJob ...`

2. **Performance/quality warnings (URP shadows):**
   - `Reduced additional punctual light shadows resolution ... to make 16-18 shadow maps fit in the 2048x2048 shadow atlas.`
   - Cause: too many shadow-casting punctual lights active in the same frame.

## Why

- The VHS error is a real bug and pollutes the console with cascading errors.
- Shadow warnings indicate unnecessary shadow cost/configuration issues.
- A clean console is required before hierarchy refactor so new errors are easy to detect.

## Scope

- Fix the VHS renderer zero-size guard.
- Reduce/remove shadow atlas warnings in `Escena1`.
- No gameplay changes intended.

## Constraints

- Do not break the VHS visual effect.
- Do not increase shadow cost blindly.
- Prefer disabling unnecessary shadows over increasing atlas size.
- Validate in Unity after each part.
- Do this work on a separate branch (recommended: `fix/console-errors-escena1`), not directly on `main`.

## Working Rules (Apply to Every Part)

- Do one part at a time.
- After each part, check Console in Unity.
- Do not continue if a new error appears.
- Save assets/scene after each completed part.

---

## Part 0 — Baseline / Reproduce

### Goal

Confirm the exact errors and capture a clean baseline.

### Actions

- [x] Create/switch to a separate branch for this fix (recommended: `fix/console-errors-escena1`).
- [x] Open `Assets/Scenes/Escena1.unity`.
- [x] Open Console and Clear it.
- [x] Reproduce by reopening scene / entering Play Mode / focusing Game View as needed.
- [x] Confirm these errors appear:
  - [x] VHS zero-size texture `ArgumentException` (points to `VHSRendererFeature.cs`)
  - [x] `Render Graph Execution error`
  - [x] `ZBinningJob` InvalidOperationException (cascade)
  - [x] Shadow atlas reduction warnings

### Expected Result

- Errors are reproduced and understood before changing code/settings.

### Review Checklist (Must Pass)

- [ ] You can identify which error is root cause (VHS zero-size texture).
- [ ] You have a baseline screenshot/note of console messages.

---

## Part 1 — Fix VHS Render Feature Zero-Size Guard (Code)

### Goal

Prevent `VHSRendererFeature` from creating render textures when camera texture size is invalid (0 width/height).

### Target File

- `Assets/VHSEffectURP/VHSRendererFeature.cs`

### Actions

- [x] Open `VHSRendererFeature.cs`.
- [x] In `RecordRenderGraph(...)`, after getting `camTexDesc`, add a guard:
  - [x] If `camTexDesc.width <= 0 || camTexDesc.height <= 0`, return early.
- [x] Guard derived sizes used for texture creation:
  - [x] `halfWidth/halfHeight` must be > 0 before use.
  - [x] `lrWidth/lrHeight` must be > 0 before creating noise texture.
- [x] Guard blur pyramid loop:
  - [x] Skip/stop when `w <= 0 || h <= 0`.
  - [x] Ensure no `renderGraph.CreateTexture(...)` is called with zero dimensions.
- [x] Keep existing VHS behavior unchanged for valid sizes.

### Suggested Guard (reference)

```csharp
TextureDesc camTexDesc = renderGraph.GetTextureDesc(resourcesData.cameraColor);
if (camTexDesc.width <= 0 || camTexDesc.height <= 0)
    return;

int halfWidth = camTexDesc.width / 2;
int halfHeight = camTexDesc.height / 2;
if (halfWidth <= 0 || halfHeight <= 0)
    return;

int lrWidth = Mathf.Max(1, Mathf.Min(640, halfWidth));
int lrHeight = Mathf.Max(1, Mathf.Min(480, halfHeight));
```

(Use the safest form that preserves current behavior.)

### Expected Result

- No `ArgumentException` from `VHSRendererFeature` when scene opens.
- No cascading `Render Graph Execution error` / `ZBinningJob` errors caused by that pass.

### Review Checklist (Must Pass)

- [x] Unity compiles without errors.
- [x] Open `Escena1` and clear console: VHS zero-size error does not appear.
- [x] No render-graph cascade errors appear.
- [x] VHS effect still works in Game View (visual check, user confirmed no issues).

---

## Part 2 — Fix Shadow Atlas Warnings (Lights)

### Goal

Reduce active shadow-casting punctual lights so URP does not need to downscale shadow maps aggressively.

### Recommended Strategy (best first)

- Disable shadows on lights that do not need them.
- Keep shadows only where they matter (e.g. player flashlight / key dramatic light).

### Actions

- [x] In Unity, identify punctual lights (Point/Spot) with **Shadows enabled** affecting `Escena1`.
- [x] Prioritize lights coming from backrooms prefabs/instances (they are the likely source of 16-18 shadow maps).
- [x] For ceiling/fill/decorative lights:
  - [x] Set `Shadows = No Shadows` (or Soft/Hard only where truly needed). (Applied in `Assets/backrooms/prefab/foco.prefab`.)
- [x] Keep shadows enabled only for important lights (minimum necessary).
- [ ] If needed after that, lower shadow resolution on remaining shadow lights.
- [ ] Only as last resort, increase URP Shadow Atlas size.

### Expected Result

- Console no longer shows `Reduced additional punctual light shadows resolution...` warnings (or they are significantly reduced).

### Review Checklist (Must Pass)

- [x] Scene lighting still looks acceptable (user validated).
- [x] No new visual artifact breaks gameplay readability (user validated).
- [x] Shadow atlas warning is gone or reduced to an acceptable level (user validated).
- [x] Performance is same or better.

---

## Part 3 — Final Console Validation

### Goal

Confirm console is clean before hierarchy restructuring.

### Actions

- [x] Save modified code/assets/scene.
- [x] Clear Console.
- [x] Reopen `Escena1`.
- [x] Enter Play Mode once.
- [x] Exit Play Mode.

### Expected Result

- Console is clean (no errors; warnings resolved or consciously accepted).

### Review Checklist (Must Pass)

- [x] No `VHSRendererFeature` zero-size error.
- [x] No render graph cascade errors.
- [x] No shadow atlas reduction warnings (preferred).
- [x] Scene is ready for hierarchy restructuring (Part 0 of `escena1-hierarchy-restructure.md`).

## Progress Log

- [x] Part 0 — Baseline / reproduce
- [x] Part 1 — Fix VHS zero-size guard (code fixed; user confirmed console errors/cascade gone)
- [x] Part 2 — Fix shadow atlas warnings (disabled shadows in `foco.prefab`; user validated look is acceptable)
- [x] Part 3 — Final console validation (user confirmed original errors/warnings no longer appear)

## Notes / Issues Found

- **Baseline confirmed (Escena1):** console fills to **999+** messages repeatedly.
- Errors observed:
  - `ArgumentException: Texture using Explicit size mode was create with either width or height at zero.` at `Assets/VHSEffectURP/VHSRendererFeature.cs:348` (root cause).
  - `Render Graph Execution error` (cascade).
  - `InvalidOperationException: The previously scheduled job ZBinningJob ...` in `ForwardLights.PreSetup` / URP RenderGraph (cascade, caused by broken render graph after first error).
- Shadow atlas warnings (`Reduced additional punctual light shadows resolution... 2048x2048, 16-18 shadow maps`) also observed previously.
- **Part 1 fix applied:** added zero-size guards in `RecordRenderGraph` and capped blur pyramid iterations to valid levels before pass creation. User confirmed: no more console errors and console no longer fills to 999+.
- **Pending visual confirmation:** VHS effect still looks normal in Game View.
- **Part 2 fix applied:** disabled shadow casting on `Assets/backrooms/prefab/foco.prefab` light (`m_Shadows.m_Type: 2 -> 0`) to avoid many shadow maps from repeated ceiling lights. User tested and confirmed it looks good and does not negatively affect the scene.
- **Part 3 validation:** user confirmed original console errors/warnings are gone. A separate unrelated warning remains: `BoxCollider does not support negative scale...` on `zona_alerta_cubo` (negative scale on BoxCollider), to fix separately.
