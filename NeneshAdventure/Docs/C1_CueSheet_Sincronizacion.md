# Guion Técnico y Cue Sheet de Sincronización — Cinemática Inicial (C1)

- **Proyecto:** Nenesh Adventure (`Unity 6000.6.5f1`, URP Híbrido 2D + 3D)
- **Escena en Unity:** `Assets/Scenes/C1_IntroTupu.unity`
- **Duración exacta:** `01:27.00` (`87.00 segundos` / `2,610 frames` a `30.00 fps`)
- **Audio incluido en el video base:** Solo música instrumental y efectos ambientales/Foley (con *ducking* automático en las ventanas de voz). **Cero voces pregrabadas**, listo para grabar encima o conectar `.wav`/`.ogg` en el Inspector de `C1IntroCutsceneDirector`.

---

## 1. Tabla maestra de tomas y ventanas de voz (`30.00 fps`)

| Toma | Código de Cue en Unity | Inicio (`MM:SS.ff`) | Fin (`MM:SS.ff`) | Frames (`30 fps`) | Ventana hablada recomendada | Personaje / Voz | Guía de actuación y sincronización visual |
|---|---|---|---|---|---|---|---|
| **T1** | `NARRATOR_01_VALLEY_INTRO` | `00:00.00` | `00:09.00` | `0 – 270` | **`00:00.80 – 00:08.40`** (`7.6 s`, ~16–20 palabras) | **Narrador** | Tono cálido de cuento medieval. Presenta el valle y el nombre de la aldea **Tupu** mientras la cámara hace zoom lento entre montañas, ciervos y aves. |
| **T2** | `NARRATOR_02_VILLAGE_LIFE` | `00:09.00` | `00:18.00` | `270 – 540` | **`00:09.60 – 00:17.40`** (`7.8 s`, ~17–22 palabras) | **Narrador** | Explica la rutina pacífica de los aldeanos (comiendo en la mesa, forjando/trabajando y cargando cajas por la plaza). |
| **T3** | `NARRATOR_03_NENESH_AND_SICSE` | `00:18.00` | `00:30.00` | `540 – 900` | **`00:18.60 – 00:29.40`** (`10.8 s`, ~22–28 palabras) | **Narrador** | En `00:18.0–00:21.6` Nenesh pasa discretamente al fondo sin presentarlo; en **`00:21.6`** la cámara lo enfoca trabajando, y en **`00:25.2`** pasa a su cabra **Sicse** persiguiendo a una gallina. |
| **T4** | `NARRATOR_04_SHADOW_CAPTURE` | `00:30.00` | `00:43.00` | `900 – 1290` | **`00:37.00 – 00:42.80`** (`5.8 s`, ~12–15 palabras) | **Narrador** | *Silencio de voz en `00:30.0–00:36.9`* (Sicse sale al bosque, se tropieza en **`00:33.5`**, la gallina desaparece en los arbustos en **`00:34.5`** y Sicse la busca). En **`00:37.0`** entra el narrador cuando emergen las sombras, capturan a Sicse en **`00:41.4`**, y **debe terminar de hablar en `00:42.80`**. |
| **T5** | `VOICE_05_WOMAN_SCREAM_ALERT` | `00:43.00` | `00:53.00` | `1290 – 1590` | **`00:47.60 – 00:52.40`** (`4.8 s`) | **Aldeana rubia** | En **`00:44.40`** cae la roca gigante sobre la torre alta y todos saltan sorprendidos. En **`00:47.40`** entra a primer plano la aldeana rubia llevándose las manos al rostro y **grita alertando al pueblo (`00:47.6–00:52.4`)**. |
| **T6** | *(Sin voz obligatoria / gritos de ambiente opcionales)* | `00:53.00` | `01:04.00` | `1590 – 1920` | *(Ambiente opcional `00:53.5 – 01:03.5`)* | **Ambiente / Saqueadores** | Montaje rítmico en el borde del bosque: en `00:53.0` irrumpen los saqueadores, en `00:56.8` pelean y roban sacos/barriles, y en `01:00.4` prenden fuego a la aldea. |
| **T7a** | `VOICE_07_NENESH_CALL_SHOCK` | `01:04.00` | `01:07.40` | `1920 – 2022` | **`01:04.80 – 01:07.10`** (`2.3 s`) | **Nenesh** | Busca desesperado llamando a Sicse (`01:04.8–01:06.0`) y suelta una exclamación de sorpresa justo en **`01:06.10`** (`!`). |
| **T7b–c** | `VOICE_07_SICSE_SACK_BLEAT` | `01:07.40` | `01:13.90` | `2022 – 2217` | **`01:08.00 – 01:13.50`** (`5.5 s`) | **Sicse / Saqueador** | En `01:07.4–01:12.2` Sicse saca la cabeza del saco forcejeando con el saqueador (balidos bravos + quejidos). En **`01:12.2`** ve a Nenesh, se alegra (balido tierno corto) y baja la guardia. |
| **T7d** | `VOICE_07_RAIDER_TIE_LAUGH` | `01:13.90` | `01:18.00` | `2217 – 2340` | **`01:14.00 – 01:16.80`** (`2.8 s`) | **Saqueador** | En **`01:14.0`** la hunde en el saco, en **`01:14.5`** amarra la soga (risa burlona / esfuerzo) y en **`01:15.4`** sale corriendo hacia el bosque. |
| **T8** | *(Cierre musical + Freeze-Frame limpio)* | `01:18.00` | `01:27.00` | `2340 – 2610` | *(Exclamación opcional de furia en `01:20.2`)* | **Nenesh** *(opcional)* | En **`01:19.3`** toma la tapa de barril, en **`01:20.2`** toma el palo, en **`01:21.3`** corre hacia el bosque y en **`01:24.00` (`frame 2520`)** la imagen queda **congelada limpia** durante `3.00 s` con la aldea en llamas, gente huyendo y la gallina volando al fondo. |

---

## 2. Cómo conectar las voces grabadas dentro de Unity 6

1. Abre la escena `Assets/Scenes/C1_IntroTupu.unity`.
2. Selecciona el objeto **`C1IntroCutsceneDirector`** en la jerarquía.
3. En el Inspector, despliega **`Voice Cue Slots`** (ya vienen preconfigurados los 8 bloques con su `StartTime` exacto).
4. Arrastra cada archivo `.wav` o `.ogg` grabado al campo **`External Voice Clip`** correspondiente (por idioma o mediante `Unity Localization` Asset Tables para Español, Inglés, Japonés y Alemán).
