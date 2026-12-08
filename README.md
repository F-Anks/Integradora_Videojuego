# Integradora_Videojuego — Nenesh Adventure

Repositorio del proyecto **Nenesh Adventure**, videojuego 2D de acción, plataformas y aventura estilo pixel-art 8-bit con cinemática introductoria híbrida 2D/3D, desarrollado para la materia **Creación de Videojuegos** (MTI Ricardo Luna Santos).

---

## Requisitos del entorno

- **Unity Hub:** versión actualizada.
- **Unity Editor:** **`6000.6.5f1`** (exacta, según `NeneshAdventure/ProjectSettings/ProjectVersion.txt`).
- **Pipeline / Paquetes principales:** Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.6.0`), Input System (`1.20.0`), TextMeshPro / UGUI (`2.6.0`).
- **Sistema operativo recomendado:** Windows 10 / 11.
- **Git:** cliente estándar (no se requiere Git LFS; los binarios se gestionan con `.gitattributes`).

---

## Cómo instalar y abrir el proyecto en Unity Hub

1. **Clonar el repositorio y ubicarse en la rama de trabajo:**

   ```bash
   git clone https://github.com/F-Anks/Integradora_Videojuego.git
   cd Integradora_Videojuego
   git checkout Feature/level1
   ```

2. **Instalar Unity `6000.6.5f1` (si aún no la tienes):**
   - Abre **Unity Hub** -> pestaña **Installs** -> **Install Editor**.
   - Selecciona la versión **`6000.6.5f1`** (si no aparece en *Official releases*, búscala en el archivo oficial de Unity e instálala con *Open in Unity Hub*).

3. **Agregar el proyecto en Unity Hub (paso importante):**
   - En **Unity Hub**, ve a la pestaña **Projects**.
   - Haz clic en **Add** -> **Add project from disk**.
   - Selecciona la subcarpeta **`Integradora_Videojuego/NeneshAdventure`** (**no** la carpeta raíz `Integradora_Videojuego`, ya que ahí no están `Assets/`, `Packages/` ni `ProjectSettings/`).
   - Verifica que en la lista de proyectos aparezca `NeneshAdventure` asignado a la versión **`6000.6.5f1`**.

4. **Primer arranque e importación:**
   - Haz clic en `NeneshAdventure` para abrirlo en Unity.
   - Espera unos minutos mientras Unity descarga los paquetes UPM de `Packages/manifest.json` y genera la carpeta local `Library/`.
   - Si al abrir una escena aparece la ventana **TMP Importer**, pulsa **Import TMP Essentials**.

---

## Cómo ejecutar y probar el juego

### Escenas registradas en el proyecto (`EditorBuildSettings`)

| Orden | Escena | Descripción |
| :---: | :--- | :--- |
| 0 | `NeneshAdventure/Assets/Scenes/C1_IntroTupu.unity` | Cinemática inicial (01:27) con barra de progreso y botón de saltar. |
| 1 | `NeneshAdventure/Assets/Scenes/MainMenu.unity` | Menú principal animado en vivo, Mapa de Niveles, Opciones/Controles y Créditos. |
| 2 | `NeneshAdventure/Assets/Scenes/L1_Bosque.unity` | **Nivel 1 — El Bosque de Tupu**: enemigos del bosque, cueva orgánica y jefe **Gran Lobo**. |
| 3 | `NeneshAdventure/Assets/Scenes/L2_Pantano.unity` | **Nivel 2 — El Pantano**: Aldea 1 (Herrero y Mercader), lodo tóxico, ranas gigantes y jefe **Rey Rana**. |

### Flujo recomendado de prueba

1. **Abrir escena inicial:** En la ventana **Project** de Unity navega a `Assets/Scenes/` y haz doble clic en **`MainMenu.unity`** (o en **`C1_IntroTupu.unity`**).
2. **Configurar ventana Game (recomendado):** En la pestaña **Game**, selecciona una relación **`16:9`** (o **`1920x1080`**) para visualizar correctamente la cámara y la interfaz.
3. **Iniciar juego:** Pulsa el botón **Play (`▶`)** en la barra superior de Unity.
4. **Cinemática inicial (`C1_IntroTupu`):** Al iniciar desde `MainMenu` por primera vez en la sesión, la intro C1 se reproduce automáticamente. Puedes verla completa o saltarla con `Espacio`, `Esc`, `Enter` o haciendo clic en el botón **Saltar**.
5. **Menú Principal (`MainMenu`):**
   - **JUGAR NIVEL 1:** inicia directamente `L1_Bosque`.
   - **MAPA DE NIVELES:** permite elegir entre **Nivel 1 (El Bosque)** y **Nivel 2 (El Pantano)**.
   - **VER INTRO (C1):** vuelve a reproducir la cinemática cuando quieras.
   - **OPCIONES Y CONTROLES:** ajusta volumen maestro/música/SFX, cambia entre 4 idiomas (`ES` / `EN` / `JA` / `DE`) y personaliza las teclas haciendo clic sobre cada acción (guardado en `PlayerPrefs`).
6. **Probar Nivel 1 (`L1_Bosque`):**
   - Explora el bosque enfrentando jabalíes, lobos, esqueletos y saqueadores; practica combo de 3 ataques (`X`), bloqueo/parry (`C`), doble salto (`Espacio`) y dash (`Shift Izq`).
   - Recolecta recursos y mina carbón/oro (`E`), abre la mochila RPG (`Tab`) para asar carne o inspeccionar ítems y cúrate rápido con `Q`.
   - Ingresa a la cueva del bosque (`E` en el portal), derrota al jefe **Gran Lobo** al final del nivel e interactúa con la puerta/letrero de victoria para elegir **"CONTINUAR A NIVEL 2: EL PANTANO >>"** conservando oro, recursos e inventario.
7. **Probar Nivel 2 (`L2_Pantano`):**
   - Comienzas en **Aldea 1** (zona segura). Habla (`E`) con el **Herrero** para forjar mejoras de **Espada, Escudo y Armadura** usando tu oro y minerales, y con el **Mercader** para comprar pociones.
   - Al salir al pantano evita hundirte por completo en el lodo (apóyate en pasarelas y nenúfares), enfréntate a las **Ranas Gigantes** (puedes hacer *parry* a sus orbes ácidos y ten cuidado con su lengua que roba oro), explora la cueva del pantano y vence al jefe **Rey Rana**.

> **Nota para desarrolladores:** Las escenas `.unity` ya se encuentran construidas y listas para jugarse directamente. Si modificas generadores o sprites, el menú **`Nenesh/`** en la barra superior del Editor contiene las utilidades `Build 8-Bit Sprite Catalog`, `Build MainMenu Scene`, `Build L1_Bosque Scene` y `Build L2_Pantano Scene`.

---

## Controles base (PC)

| Acción | Tecla por defecto | Gamepad |
| :--- | :--- | :--- |
| **Moverse** | `A` / `D` o Flechas `←` / `→` | Stick izquierdo |
| **Saltar / Doble salto** | `Espacio` | Botón Sur (`A` / `✕`) |
| **Atacar (Combo)** | `X` | Botón Oeste (`X` / `□`) |
| **Bloquear / Parry** | `C` | `LB` / `L1` |
| **Dash** | `Shift Izquierdo` | Botón Este (`B` / `○`) |
| **Interactuar / Minar / Aldea / Portal** | `E` | Botón Norte (`Y` / `△`) |
| **Curación rápida** | `Q` | Cruceta `↑` |
| **Mochila / Inventario y Fogón** | `Tab` (o `I`) | — |
| **Pausa / Cancelar remapeo** | `ESC` | `Start` |

*(Todas las acciones principales pueden personalizarse desde **Opciones y Controles**).*

---

## Estructura del repositorio

```text
Integradora_Videojuego/
├── NeneshAdventure/        # Proyecto principal en Unity 6 (6000.6.5f1, URP)
│   ├── Assets/
│   │   ├── Art/            # Cutouts 2D/3D y sprites pixel-art 8-bit
│   │   ├── Editor/         # Builders de escenas, catálogos e importadores
│   │   ├── Scenes/         # C1_IntroTupu, MainMenu, L1_Bosque, L2_Pantano
│   │   ├── Scripts/        # Core, Player, Combat, Enemies, World, UI, Cutscenes
│   │   ├── Settings/       # Perfiles URP y configuración de renderizado
│   │   └── Shaders/        # Shaders URP cel-shaded, halftone, contorno y recortes 2D
│   ├── Packages/           # Manifiesto y lock de paquetes UPM
│   └── ProjectSettings/    # Configuración del motor, Build Settings e Input System
├── .gitattributes          # Reglas de binarios y Unity YAML Merge
├── .gitignore              # Exclusiones de Unity (Library, Temp, Logs) y contexto/
└── README.md
```

> **Nota:** La carpeta local `contexto/` (documentación original y referencias de trabajo) está excluida en `.gitignore` y no se sube al repositorio.

---

## Solución rápida de problemas

- **Unity Hub muestra un aviso de versión distinta:** instala exactamente la versión `6000.6.5f1` o asegúrate de haber agregado la subcarpeta `NeneshAdventure/` y no la raíz del repositorio.
- **Tarda en abrir la primera vez:** es normal en la compilación inicial de `Library/` y shaders URP 2D; espera a que finalice la barra de progreso antes de presionar Play.
- **Textos faltantes en UI:** si no importaste *TMP Essentials* al inicio, ve en Unity a **`Window -> TextMeshPro -> Import TMP Essential Resources`**.

---

## Flujo de ramas y hojas de ruta

- `main`: rama base limpia del repositorio.
- `Feature/level1`: desarrollo del proyecto base, cinemática `C1_IntroTupu`, Menú Principal, **Nivel 1 (`L1_Bosque`)** y **Nivel 2 (`L2_Pantano`)**.

### Regiones del proyecto

1. **Bosque (`L1_Bosque`)** — Completado: enemigos del bosque, cueva orgánica y jefe *Gran Lobo*.
2. **Pantano (`L2_Pantano`)** — Completado: Aldea 1 (Herrero y Mercader), mecánica de hundimiento en lodo, Ranas Gigantes, cueva del pantano y jefe *Rey Rana*.
3. **Montaña / Desierto / Fortaleza** — Siguientes biomas planeados en el mapa de niveles.
