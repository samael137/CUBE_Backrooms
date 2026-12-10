# Guía de Estructura — Escena1 (CUBE Backrooms)

Esta guía explica cómo está organizada la jerarquía de `Assets/Scenes/Escena1.unity` y cómo agregar nuevos objetos de forma ordenada.

---

## 1) Estructura actual (raíz)

La raíz de la escena debe contener **solo** estos contenedores:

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

No dejar objetos sueltos en la raíz (salvo casos temporales de debug, y luego moverlos o eliminarlos).

---

## 2) Para qué sirve cada contenedor

### `Sistemas`
Objetos de lógica global, managers y audio general.

Ejemplos actuales:
- `GameOverManager`
- `EventSystem`
- `MusicaFondo`

Qué agregar aquí:
- Managers nuevos (`AudioManager`, `SpawnManager`, etc.)
- Sistemas globales que no pertenecen al mapa ni al jugador

### `Jugador`
Todo lo relacionado al jugador.

Estructura actual:
```text
Jugador
  Player
    Camera
      Spot Light
```

Qué agregar aquí:
- Objetos hijos del player (herramientas, linterna extra, etc.) dentro de `Player` o `Camera` según corresponda
- No poner pickups ni triggers del mapa aquí

### `Enemigos`
Actores enemigos/NPC hostiles.

Estructura actual:
```text
Enemigos
  Bacteria
```

Qué agregar aquí:
- Nuevos enemigos (`Bacteria2`, `Watcher`, etc.)
- Puntos internos del enemigo solo si son hijos de ese enemigo

### `Entorno`
Geometría y props del mapa (lo visual/estructural del mundo).

Estructura actual:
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

Qué agregar aquí:
- Nuevas piezas del mapa dentro de `Backrooms/MitadSuperior` o `MitadInferior`
- Objetos decorativos/props del mundo dentro de `Props` (mesas, sillas, estatuas, etc.)

No agregar aquí:
- triggers de gameplay
- objetos recogibles
- UI

### `Gameplay`
Objetos con lógica de juego (interacción, triggers, sonidos, jumpscares).

Estructura actual:
```text
Gameplay
  Interactuables
    CajaCuboEsfera
    PiezaCubo
    Vitrina
      PiezaEsfera
  Triggers
    ZonaAlertaEsfera
    ZonaAlertaCubo
  PuntosSonido
    ...
  Jumpscares
    ...
```

Qué agregar aquí:
- Objetos recogibles/interactuables en `Interactuables`
- Zonas trigger (alertas, eventos, cambios de estado) en `Triggers`
- Emisores/puntos de sonido en `PuntosSonido`
- Jumpscares en `Jumpscares`

### `FX`
Efectos visuales/decoración de ambiente (decals, grafitis, marcas).

Estructura actual:
```text
FX
  DecalsSangre
    ...
  DecalsFlechas
    ...
  GraffitiCabra
    Cabra
```

Qué agregar aquí:
- Manchas/sangre en `DecalsSangre`
- Flechas/marcas direccionales en `DecalsFlechas`
- Grafitis en un grupo propio (`GraffitiCabra`, `GraffitiX`, etc.)

No agregar aquí:
- objetos que el jugador recoge
- triggers con lógica de gameplay

### `UI`
Interfaz de usuario (Canvas y sus elementos).

Estructura actual:
```text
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
```

Qué agregar aquí:
- Textos/iconos del HUD en `HUD`
- Pantallas/paneles de estado en su grupo (`GameOver`, `Transicion`, etc.)
- Efectos visuales de UI (imagenes de susto/sangre) en `JumpscareFX`

### `PostProcessing`
Volúmenes y efectos globales de post-procesado.

Estructura actual:
```text
PostProcessing
  GlobalVolume
  GlobalVolumeVHS
```

Qué agregar aquí:
- Nuevos `Volume` globales/locales de post-proceso (nombrados claramente)

---

## 3) Convención de nombres (recomendada)

Usar **PascalCase** (sin espacios raros, sin guiones bajos innecesarios).

### Contenedores
- `Sistemas`, `Jugador`, `Enemigos`, `Entorno`, `Gameplay`, `FX`, `UI`, `PostProcessing`
- Subgrupos: `Interactuables`, `Triggers`, `PuntosSonido`, `Jumpscares`, `DecalsSangre`, `DecalsFlechas`

### Objetos
- Claro y descriptivo: `PiezaCubo`, `ZonaAlertaEsfera`, `PanelGameOver`, `TextoContadorPiezas`
- Evitar nombres ambiguos: `obj1`, `trigger`, `new game object`

### Cuándo conservar nombre original
- Nombres especiales de Unity/sistemas cuando conviene: `Player`, `EventSystem`, `Main Camera`/`Camera` (según el proyecto)
- Prefabs internos con nombres repetidos dentro de módulos grandes (ej. piezas del backrooms) se pueden dejar si renombrarlos rompe o no aporta valor

### Prefabs en escena
- Renombrar la **instancia** en la escena está bien (no cambia el prefab original)
- Mantener un nombre consistente entre instancias (`PuntoSonido1`, `PuntoSonido2` o `PuntoSonido_01` solo si todo el grupo usa ese formato)

---

## 4) Dónde agregar cosas nuevas (reglas rápidas)

| Quiero agregar... | Dónde va |
|---|---|
| Un manager nuevo | `Sistemas` |
| Música/ambiente global | `Sistemas` |
| Un enemigo nuevo | `Enemigos` |
| Una pared/pieza del mapa | `Entorno/Backrooms/...` |
| Un prop decorativo | `Entorno/Props` |
| Un objeto que se puede agarrar | `Gameplay/Interactuables` |
| Una zona que dispara evento | `Gameplay/Triggers` |
| Un sonido puntual en el mapa | `Gameplay/PuntosSonido` |
| Un jumpscare | `Gameplay/Jumpscares` |
| Sangre/flechas/graffiti | `FX/...` |
| Texto/botón/panel de UI | `UI/Canvas/...` |
| Un volume de post-proceso | `PostProcessing` |

---

## 5) Checklist antes de guardar la escena

- [ ] El objeto nuevo está en el contenedor correcto (no en raíz).
- [ ] El nombre es claro y consistente (PascalCase).
- [ ] Si es prefab, la instancia quedó bien ubicada (y no se rompieron referencias).
- [ ] Si es UI, está dentro del grupo correcto del `Canvas`.
- [ ] Si es gameplay, conserva sus colliders/scripts/referencias.
- [ ] Se probó en Play Mode y no hay errores nuevos en consola.
- [ ] La escena se guardó.

---

## 6) Errores comunes a evitar

- Dejar objetos nuevos sueltos en la raíz.
- Mezclar decals (`FX`) con objetos interactuables (`Gameplay`).
- Renombrar por nombre en código (evitar `GameObject.Find` por nombres frágiles).
- Meter props dentro de `Gameplay` o triggers dentro de `Entorno` sin motivo.
- Hacer muchos cambios sin probar en Play Mode.

---

## 7) Regla simple

Si dudas dónde poner algo, preguntate:

1. **¿Es sistema global?** → `Sistemas`
2. **¿Es parte del mundo/mapa?** → `Entorno`
3. **¿Afecta la jugabilidad?** → `Gameplay`
4. **¿Es solo visual/FX?** → `FX`
5. **¿Es interfaz?** → `UI`

Con eso, la escena se mantiene ordenada y escalable.
