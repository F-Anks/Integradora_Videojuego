# Integradora_Videojuego — Nenesh Adventure

Repositorio del proyecto **Nenesh Adventure**, videojuego 2D de acción, aventura y plataformas con cinemáticas 3D híbridas (estilo Cuphead × Hi-Fi Rush), desarrollado para la materia **Creación de Videojuegos** (MTI Ricardo Luna Santos).

## Estructura del repositorio

```text
Integradora_Videojuego/
├── NeneshAdventure/        # Proyecto principal en Unity 6 (6000.6.5f1, URP)
│   ├── Assets/
│   │   ├── Art/Cutouts/    # Láminas 2D transparentes para diorama 2D/3D
│   │   ├── Editor/         # Herramientas de armado de escena y sincronización de .meta
│   │   ├── Scenes/         # Escenas de Unity
│   │   ├── Scripts/        # Lógica del juego, paleta (Palette.cs), audio y cinemáticas
│   │   ├── Settings/       # Perfiles URP y configuración de renderizado
│   │   └── Shaders/        # Shaders URP cel-shaded, halftone, contorno y recortes 2D
│   ├── Packages/           # Manifiesto y lock de paquetes UPM
│   └── ProjectSettings/    # Configuración del motor, calidad e Input System
├── .gitattributes          # Reglas de binarios y Unity YAML Merge
├── .gitignore              # Exclusiones de Unity (Library, Temp, Logs) y carpeta local contexto/
└── README.md
```

> **Nota:** La carpeta local `contexto/` (documentación original y referencias de trabajo) está excluida en `.gitignore` y no se sube al repositorio.

## Requisitos del entorno

- **Unity:** `6000.6.5f1` (Universal Render Pipeline)
- **Assets binarios:** Se versionan con atributos `binary` en Git normal (sin Git LFS), procurando mantener texturas y modelos optimizados (< 50 MB por archivo).

## Flujo de ramas y desarrollo

- `main`: rama base limpia del repositorio.
- `Feature/level1`: desarrollo del proyecto base, cinemática inicial híbrida 2D/3D y **Nivel 1 (Bosque + Aldea + Gran Lobo)**.

### Regiones planeadas (4 niveles)

1. **Bosque** — Nivel introductorio, cueva opcional y jefe *Gran Lobo*.
2. **Desierto** — Efecto de quemadura solar (mitigado en sombra de oasis) y jefe *Hombre de Arena*.
3. **Montaña** — Efecto de congelamiento sin traje de cuero completo (daño ×2 tras 8 s y cada 4 s adicionales) y jefe *Yeti Gigante*.
4. **Fortaleza** — Trampas, piso inestable, puertas de teletransporte y jefe final *Emperador Malik*.

## Controles base (PC)

- **Movimiento:** Flechas o `A` / `D`
- **Saltar / Doble salto:** `Z`
- **Atacar:** `X`
- **Bloquear / Parry:** `C`
- **Dash:** `Shift`
- **Interactuar:** `E`
- **Inventario:** `Tab`
- **Pausa:** `ESC`
