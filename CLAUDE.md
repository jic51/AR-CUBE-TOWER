# AR Cube Tower — reglas del proyecto

Juego AR de apilar cubos. Unity 6000.3.6f1 · ARFoundation 6.3.2 · URP 17 · Android · IL2CPP · ARM64.

**La fuente de verdad es [`BITACORA.md`](BITACORA.md).** Este archivo solo tiene las reglas de trabajo; la historia, las decisiones y los hallazgos están allí.

---

## Rutina de cada sesión

1. **Al iniciar:** `git fetch`, comparar con lo local y **releer `BITACORA.md` antes de tocar nada**.
2. **Durante:** contrastar lo que dice la bitácora contra el código real. Todo hallazgo nuevo se anota.
3. **Al cerrar:** actualizar `BITACORA.md` + commit + **push a `main`**.

El objetivo es que la bitácora baste para retomar el proyecto desde cualquier máquina.

## Git

- **Push siempre a `main`.** El usuario lo autorizó explícitamente. No crear ramas ni pull requests salvo que los pida.
- **Nunca `git add -A`.** Unity reescribe archivos por su cuenta mientras está abierto y `-A` los mete en el commit sin que nadie lo decida. Añadir archivo por archivo.
- **Verificar el push de verdad.** `git push` puede imprimir `Everything up-to-date` después de un fallo real, y ya pasó dos veces por causas distintas. La comprobación válida es comparar `git ls-remote origin main` contra `git rev-parse HEAD` **y mirar en qué rama se está**: si el contenedor se reinició, puede haber arrancado en otra rama.
- **Si el pull toca `ProjectSettings/` o `Packages/`, cerrar Unity antes.** Unity los tiene en memoria y los reescribe al guardar; el pull se rechaza.
- **Mensajes de commit:** en español, sin acentos ni eñes, cuerpo explicando el porqué y no solo el qué.
- **No subir nada mientras el usuario está subiendo desde el Mac.** Las dos máquinas empujan a `main` y un commit de aquí en mitad de su `push` se lo rechaza. Esperar a que confirme.

### El repositorio en el Mac del usuario

Costó media sesión encontrarlo, así que queda escrito:

- **La carpeta se llama `AR_Tower_Game`, no `AR-CUBE-TOWER`**, y vive en `/Users/jicv_91/Desktop/Jose Projects/Unity Projects/AR_Tower_Game`. La ruta **tiene espacios**: cualquier comando que la use necesita comillas.
- Un `find` desde `~` no la encuentra si Desktop está en iCloud, porque no sigue los enlaces. Lo que sí funciona: `mdfind -name BITACORA.md`.
- En la misma carpeta padre está `SampleLayered1`, que es el proyecto del SDK de anuncios y tiene su propia bitácora. No confundirlos.
- Ya está configurado allí: token de GitHub en el llavero (`credential.helper osxkeychain`) y `pull.rebase false`. No hace falta volver a explicarlo.
- **El Mac llegó al 2027-01-01 con tres meses de retraso sobre `main`** (estaba en `2f12ac2`, del 30 de septiembre). Antes de dar por buena cualquier prueba en el teléfono, comprobar desde qué commit se compiló.

## Qué nunca va al repositorio

- Keystores y contraseñas de firma (`*.keystore`, `*.jks`, `*.p12`, `*.pepk`, `keystore.properties`) — ya están en `.gitignore`
- Videos de desarrollo (`Assets/Videos/*.mp4`) — un archivo de 399 MB rompió el push inicial
- Fotogramas extraídos de videos de juego

## Límites del entorno en la nube

**No hay Unity, ni compilador de C# (`dotnet`/`mono`/`mcs`), ni Android SDK, ni `adb`, ni emulador.** Desde aquí **no se puede compilar, construir el APK ni probar la app**. Decirlo claro en vez de insinuar que algo quedó verificado.

Lo que sí hay: `ffmpeg` (repaso de videos de juego), Node y Python (análisis estático).

**El código escrito aquí sale sin compilar.** Hay que decirlo en cada entrega, siempre. La deuda de cinco sesiones se saldó el 2027-01-01: todo lo acumulado pasó por Unity de una vez y **compiló limpio, sin un solo error**. Eso no cambia la regla — cambia lo que se puede esperar de ella si se trabaja con cuidado.

## Convenciones del código

- **Nombres en español** (`GruaController`, `CalcularGemas`, `_enRescate`), comentarios en español explicando el porqué.
- **Textos del juego en inglés.** Decidido el 2026-09-21: la interfaz queda solo en inglés. Nada de español en pantalla.
- **Interfaz nueva en UI Toolkit** (`Assets/Scripts/UI/`), con los colores y tipografías de la landing en `Assets/Resources/UI/Tema.uss`. Quedan tres pantallas en uGUI: menú principal, pausa y selección de niveles.
- **Iconos dibujados con `Painter2D`** (`Iconos.cs`), no PNG: por licencias y porque escalan sin perder nitidez.
- `LevelManager.NivelSeleccionado` **cuenta desde 0**. El nivel que ve el jugador es `NivelSeleccionado + 1`.

## Decisiones cerradas — no volver a discutirlas

Están todas en `BITACORA.md`, en *Decisiones permanentes*. Las que más se olvidan:

- **ID de la app:** `io.github.jic51.arcubetower`. Irreversible desde la primera subida a Play.
- **Sin cuentas de usuario** por ahora, y por tanto sin tabla global de récords. Van juntas, en la v2.
- **Las vidas se pagan al perder**, no al empezar la partida.
- **El reloj del dispositivo es un riesgo asumido.** Los hallazgos 7, 14 y N1 no son fallos pendientes.
- **Anuncios: autopromoción** en el lanzamiento.

## Cómo responder al usuario

No es programador senior y lo pidió explícitamente: **qué, dónde y cómo**. Pasos concretos, dónde hacer clic, qué debería ver. Las guías que tienen que sobrevivir a la sesión van a un archivo del repositorio (`COMO-*.md`), no solo al chat.

Sin preámbulos ni resúmenes de cierre. Editar solo lo que cambia.

## Agentes disponibles

- **`revisor-video`** — repasa un video de juego fotograma a fotograma y reporta lo que falla. Es el único canal de verificación real del proyecto.
- **`auditor-bitacora`** — contrasta lo que afirma `BITACORA.md` contra el código y reporta lo que ya no es cierto.
