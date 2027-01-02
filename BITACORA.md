# Bitácora — AR Tower Game

Registro de trabajo del proyecto. Se actualiza al cierre de cada sesión.

**Repositorio:** https://github.com/jic51/AR-CUBE-TOWER
**Stack:** Unity 6.0.3 · ARFoundation 6.3.2 · URP 17.0 · Android
**Guía de pruebas en dispositivo:** [`COMO-PROBAR-EN-EL-TELEFONO.md`](COMO-PROBAR-EN-EL-TELEFONO.md) — pasos concretos, sin consola
**Guía de mudanza fuera de OneDrive:** [`COMO-MOVER-EL-PROYECTO.md`](COMO-MOVER-EL-PROYECTO.md)
**Guía de la keystore de Android:** [`COMO-CREAR-LA-KEYSTORE.md`](COMO-CREAR-LA-KEYSTORE.md) — crearla y, sobre todo, respaldarla
**Qué falta para publicar:** sección *MVP — qué falta para publicar*, más abajo
**Reglas de trabajo del proyecto:** [`CLAUDE.md`](CLAUDE.md) — se carga solo en cada sesión

---

## Rutina de trabajo

| Momento | Acción |
|---|---|
| **Al iniciar** | Traer el repo (`git fetch`), comparar lo que hay en GitHub con lo local y **releer esta bitácora antes de tocar nada**. Si lo que llega toca `ProjectSettings/` o `Packages/`, **cerrar Unity antes del `git pull`**: Unity los tiene en memoria y los reescribe al guardar |
| **Durante** | Contrastar lo que dice la bitácora contra el código real: lo que sigue pendiente, lo que ya está hecho y todo hallazgo nuevo se anota aquí |
| **Al cerrar** | Actualizar esta bitácora + commit + **push a `main`** |

El objetivo de esta rutina es que la bitácora sea suficiente para retomar el proyecto desde cualquier máquina sin depender de la memoria de nadie.

**Dónde vive el proyecto:** en `C:\Dev\AR-CUBE-TOWER`, **nunca** dentro de OneDrive, Dropbox, Google Drive ni Documentos sincronizados — ver el incidente del 2026-09-21. El respaldo es GitHub, no la nube del sistema operativo: la carpeta del disco es desechable y se recupera con `git clone`.

---

## Decisiones abiertas — esperan al usuario

Recopiladas el 2026-10-10 de cinco secciones distintas de esta bitácora. **Ninguna necesita código para resolverse, solo una respuesta**, y varias bloquean trabajo que ya está listo para empezar. Ordenadas por lo que desbloquean.

| # | Decisión | Dónde está el detalle | Qué desbloquea |
|---|---|---|---|
| ~~D1~~ | ~~Estado de EE. UU. para la ley aplicable~~ | ✅ **Cerrada el 2026-10-10: Utah**, aplicado en `docs/terms.html`. No quedan marcadores sin rellenar en los documentos legales | |
| ~~D2~~ | ~~Nivel de corte de las gemas~~ | ✅ **Cerrada el 2026-10-11: corte en el nivel 6, bloques vivos.** Implementada en código | |
| D3 | **Límite de cubos Lock por partida** (ninguno hoy; el natural sería 2) | Propuestas del 2026-09-28, nº 1-bis | Ya está implementado sin límite: hay que jugarlo y decidir |
| ~~D4~~ | ~~Modo sin fin~~ | ✅ **Cerrada el 2026-10-11: desbloqueo al superar el nivel 20.** Reglas completas, listo para construir | |
| D5 | **Bajada de plataforma comprable** | Propuestas del 2026-09-28, nº 1 | Trabajo pequeño, pero toca `PlayerData` y exige migrar los guardados |
| D6 | **Los 4 comodines nuevos** (Congelar, Deshacer, Cámara lenta, Pegamento) | Comodines nuevos propuestos | Cada uno necesita precio, icono y fila en la tienda |
| D7 | **Orden de los cubos:** aleatorio por partida o secuencia con semilla por nivel | Ideas de cubos — final de la sección | Condiciona si algún día puede haber competición justa entre jugadores |
| D8 | **Las mezclas de cubos de V2/V3** (agua+fuego, nube, gelatina…) | Ideas de cubos | Varias cambian el equilibrio; revisarlas en conjunto, no una a una |
| D9 | **Cuándo se hace la grabación con fondo difuminado** | Propuestas del 2026-09-28, nº 4 | Recomendado dejarlo para después del lanzamiento |
| ~~D10~~ | ~~Qué muestra el anuncio el día del lanzamiento~~ | ✅ **Cerrada el 2026-12-29: autopromoción.** Se lanza con anuncios del propio juego, manteniendo la recompensa. Ni red de terceros (rompería la política de privacidad) ni esperar a un anunciante | |

---

## MVP — qué falta para publicar (2026-12-27)

Recuento pedido por el usuario. **MVP = la app publicada en Google Play y la landing viva y cierta**, nada más. Todo lo que no haga falta para eso queda fuera, y está dicho abajo cuáles son para que nadie los vuelva a meter sin decidirlo.

**Fuera del MVP, explícitamente:** modo sin fin · los 4 comodines nuevos · las mezclas de cubos V2/V3 · la grabación con fondo difuminado (F6) · cuentas de usuario · tabla global de récords · insignias · menú de usuario (F2) · HMAC del guardado (hallazgo 11) · revisión de los legales por abogado.

### A. Bloqueantes duros — sin esto Play no acepta la app

| # | Qué falta | Tamaño | Estado |
|---|---|---|---|
| A1 | **Keystore propia y su respaldo** | 15 min | ✅ **Creada el 2026-12-29** en el Mac, alias `arcubetower`, fuera de la carpeta del proyecto. **Falta el respaldo** — pasos en la guía |
| A2 | **Ícono de la app** — verificado el 2026-12-27: `m_BuildTargetIcons: []`, no hay ninguno, ni el de Unity por defecto configurado para Android | ½ día de diseño | No empezado |
| A3 | ~~Activar GitHub Pages~~ | — | ✅ **Verificado vivo el 2026-12-29** en https://jic51.github.io/AR-CUBE-TOWER/, con Privacy y Terms en el menú. La URL de privacidad que exige Play ya existe |
| A4 | **Formulario Data Safety** y cuestionario de clasificación de contenido | 1–2 h | Hallazgo bloqueante 4 |
| A5 | **Ficha de Play**: mínimo 2 capturas de teléfono, gráfico destacado de 1024×500, descripción corta y larga | 1 día | No empezado |
| A6 | **Target SDK fijo** en lugar de `Automatic` | 5 min | `AndroidTargetSdkVersion: 0` |
| A7 | **Compilar y probar en dispositivo** | **2–4 sesiones** | Ver abajo |

**A7 es el que manda en el calendario, y conviene no subestimarlo.** Hay **cinco sesiones seguidas de código que nadie ha compilado nunca**: 26, 27, 28 y 30 de septiembre y 11 de octubre, todas cerradas con "sin compilar ni probar". Encima van las ocho pruebas P1–P8. Y hay una tercera capa que no está en ninguna lista: **los 40 niveles se rediseñaron el 2026-09-22 y solo se han visto jugados los primeros seis.** Que el nivel 27 sea posible es, hoy, una suposición.

### B. Se puede publicar sin ellos, pero no se debería

| # | Qué falta | Tamaño | Por qué cuenta |
|---|---|---|---|
| B1 | **Sonido: cero líneas** en todo `Assets/Scripts` | 1–2 sesiones | Un juego mudo se lee como roto, no como minimalista. Mínimo viable: colocar, caer, ganar, perder, botón |
| B2 | **Las 3 pantallas en uGUI** (menú principal, pausa, selección de niveles) | 2–3 sesiones | El menú principal es lo primero que se ve y hoy no muestra monedas, gemas ni vidas, ni da acceso a nada (V5). La app y la landing parecerían dos productos distintos |
| B3 | **Pantalla de Settings (F1)** | va dentro de B2 | Sin ella no hay silenciar el sonido ni borrar los datos desde el juego |
| B4 | ~~Qué muestra el anuncio~~ → ✅ **autopromoción** (D10, 2026-12-29). Queda **producirla**: al menos un anuncio del propio juego, en video | 1 sesión + grabar | Sin esto la recompensa por anuncio y el rescate no tienen qué mostrar |
| B5 | Sacar `DEMO_KEY` y `TestAdConfig` de la escena de producción | 30 min | Va con B4 |
| B6 | Imágenes con licencia dudosa — hallazgo **N7** | 1 h + el retículo | Se desploma a dos archivos si se hace después de B2 |
| B7 | **Arreglar el camino de video del sistema de anuncios** — hallazgo **N9**: existe, pero tiene seis defectos | 2–3 h | La autopromoción decidida en D10 se apoya justo en él |

### C. Barato, y con efecto real — hacer de paso

| # | Qué | Tamaño |
|---|---|---|
| C1 | **ARCore Depth de *Required* a *Optional*** — hoy recorta el catálogo de teléfonos a cambio de una función que el juego no usa en ninguna parte (N3) | 1 min |
| C2 | Activar R8 | 5 min + volver a probar |
| C3 | Quitar los `DEBUG_` del binario (12), el log de la API key (19), el campo `fechaNacimiento` (13), la guarda de `null` en `LayeredAds` (N2) y el límite de nombre de usuario (15) | 1 h los cinco |
| C4 | `PlayerPrefs.DeleteAll()` → borrar solo nuestras claves (18) | 20 min |

### Cuánto falta, en números

**Entre 8 y 12 sesiones de trabajo** haciendo A + B + C, repartidas así: A7 (probar) de 2 a 4, B1 (sonido) de 1 a 2, B2+B3 (pantallas) de 2 a 3, A5 (ficha y capturas) 1, y todo lo demás junto cabe en 1.

**Hay un atajo: 5–7 sesiones** si se publica con las tres pantallas viejas, saltando B2 y B3. Lo que se paga por él: el menú principal sigue sin mostrar los recursos, no hay Settings ni forma de silenciar el juego, la dependencia de PNG con licencia dudosa se queda, y la landing promete un acabado que la app no tiene. **Recomendación: no tomar el atajo**, porque las tres pantallas que faltan son justamente la primera impresión.

**Lo más barato con más efecto, para hacer ya:** A3 (activar Pages, 2 minutos, desbloquea el único hallazgo que bloquea el lanzamiento) y C1 (Depth a *Optional*, 1 minuto, devuelve teléfonos al catálogo).

**Lo que falta de la landing** es poco: está escrita y maquetada. Activar Pages (A3) y, cuando exista el acabado nuevo, las capturas reales y las ilustraciones de vidas, gemas y monedas (F11). La landing no bloquea nada de la app salvo por la URL de privacidad.

---

## Agentes y automatización — qué es viable (2026-12-30)

El usuario preguntó si se pueden crear agentes que prueben la app y que propongan mejoras. La respuesta corta es que **la mitad sí y la mitad no, y la que no es justo la que pidió primero**. Comprobado ejecutando, no suponiendo.

### Lo que este contenedor tiene y lo que no

| Herramienta | ¿Está? | Qué implica |
|---|---|---|
| Unity | **No** | No se puede compilar, ni abrir la escena, ni generar el APK |
| `dotnet`, `mono`, `mcs` | **No** | No hay compilador de C# de ningún tipo |
| Android SDK, `adb`, `apksigner` | **No** | No se puede instalar ni lanzar nada en un teléfono |
| Emulador de Android | **No** | Y aunque lo hubiera, ARCore necesita cámara y sensores reales |
| `ffmpeg` / `ffprobe` | **Sí** | **Se pueden extraer fotogramas de los videos de juego y leerlos** |
| Node 22 · Python 3.13 | **Sí** | Sirve para análisis estático y para scripts de apoyo |
| `java`, `gradle` | Sí, pero | Sin Android SDK ni Unity no sirven para compilar este proyecto |

**Consecuencia:** ningún agente de este entorno puede probar la app. Lo que se llame "agente de testing" aquí sería humo. La verificación real sigue siendo el usuario con su teléfono, y **el video de juego es el único canal por el que entran los fallos reales** — de ahí salieron los arreglos del 27, 28 y 30 de septiembre.

La única forma de que esta sesión toque un teléfono es conectar la computadora del usuario por Remote Control, y entonces los comandos corren en su máquina, con su Unity y su teléfono por USB. Eso permitiría compilar y lanzar, pero mirar la pantalla y tocarla sigue siendo suyo.

### Comprobación de sintaxis de C# — probada, funciona

Sin `dotnet` parecía imposible, pero **`tree-sitter` con la gramática de C# sí corre aquí** (Node). Probado el 2026-12-30 contra el proyecto entero:

- `Assets/Scripts`: **31 archivos, 9.072 líneas, 0 errores de sintaxis**
- `Packages/ARAdSystem`: 4 archivos, 1.246 líneas, 0 errores
- Prueba en negativo, con un archivo roto a propósito: lo detecta y señala la línea

Tarda menos de un segundo. **Pero conviene no venderlo como lo que no es:** detecta sintaxis —llaves, paréntesis, puntos y coma, declaraciones mal formadas—, y **no** detecta errores de tipos, métodos que no existen, APIs de Unity mal usadas ni referencias que faltan, que es la mayor parte de lo que caza un compilador. Y el dato de 0 errores en 9.000 líneas dice algo: **la sintaxis no es el modo de fallo de este proyecto.** Sirve como red después de escribir código, no como herramienta de descubrimiento.

### Los agentes que sí tienen sentido aquí, por orden de valor

| # | Agente / pieza | ¿Viable? | Por qué |
|---|---|---|---|
| 1 | **`CLAUDE.md` del proyecto** (no es un agente) | Sí | **Hoy no existe.** Las reglas operativas viven en esta bitácora, que son 1.000 líneas de documentación, no de instrucciones. Un `CLAUDE.md` corto con la rutina —push a `main`, cerrar Unity antes del pull, nunca `git add -A`, verificar el push comparando `ls-remote` con `rev-parse`, la keystore fuera del repo— se carga solo en cada sesión y evita repetir los tropiezos ya documentados |
| 2 | **Revisor de videos de juego** | Sí | Encaja con el único canal de verificación real que tiene el proyecto. `ffmpeg` extrae fotogramas y se leen como imágenes. Es lo que ya se hizo a mano el 21 y el 27 de septiembre (103 y 115 fotogramas); convertirlo en procedimiento fijo lo hace repetible |
| 3 | **Contraste bitácora ↔ código** | Sí | El que más fallos reales ha encontrado: el 2026-09-21 destapó tres referencias `archivo:línea` obsoletas y un hallazgo resuelto que seguía listado como pendiente; el 2026-10-10, dos entradas obsoletas. Es mecánico y repetible |
| 4 | **Comprobación de sintaxis** | Sí, con la limitación de arriba | Mejor como *hook* automático al guardar un `.cs` que como agente que haya que invocar |
| 5 | **Auditoría de seguridad y revisión de código** | Ya existe | `/security-review` y `/code-review` vienen incluidos. No hay que construirlos; lo que falta es darles el contexto del proyecto, y eso lo da el `CLAUDE.md` del punto 1 |
| 6 | **Agente que prueba la app** | **No** | Nada de lo que hace falta existe en este contenedor |
| 7 | **Agente que propone mejoras** | Viable, **pero desaconsejado** | Ver abajo |

### Por qué un agente que proponga mejoras empeoraría las cosas

El proyecto no tiene escasez de ideas. Tiene, ahora mismo, **6 decisiones abiertas** (D3, D5–D9), **11 funciones por diseñar** (F1–F11), **9 ideas de cubos V2/V3** sin resolver y **4 comodines propuestos** sin aprobar. La bitácora ya lo dijo el 2026-10-10 con todas las letras: *"lo que de verdad frena el proyecto ahora no es código, son nueve decisiones sin tomar"*.

Un agente que genere propuestas alimenta exactamente el montón que ya está bloqueando. **El cuello de botella es decidir y ejecutar, no imaginar.** Si se quiere un agente en esa zona, que sea uno que *cierre* decisiones —tome una abierta, la investigue y traiga una recomendación con sus costos—, no uno que abra más.

### Qué se montó — 2026-12-30

Ni repositorios nuevos ni servicios de pago: todo vive en el propio repositorio y se versiona con él, así que funciona igual desde el Mac, desde Windows y desde una sesión en la nube.

| Archivo | Qué es |
|---|---|
| `CLAUDE.md` | Memoria del proyecto. Se carga sola en cada sesión: rutina, reglas de git, límites del entorno, convenciones de código y decisiones cerradas |
| `.claude/agents/revisor-video.md` | Agente que repasa un video de juego con `ffmpeg` y reporta qué funciona y qué falla, con el segundo exacto |
| `.claude/agents/auditor-bitacora.md` | Agente que contrasta esta bitácora contra el código y reporta lo que ya no es cierto |
| `.claude/hooks/check-cs.py` + `.claude/settings.json` | Hook que, al guardar un `.cs`, comprueba el equilibrio de llaves, paréntesis y comillas. Python sin dependencias a propósito: `tree-sitter` funciona pero obliga a instalar Node en cada máquina, y un hook que no arranca no sirve |

**Dato operativo:** un agente recién creado **no está disponible en la misma sesión**. Hay que abrir una sesión nueva para que `.claude/agents/` se cargue. Comprobado el 2026-12-30: la invocación falló con *"Agent type not found"* justo después de crear el archivo.

Quedan para otro día los dos que no se hicieron: el *hook* de sintaxis al guardar un `.cs` y `.claude/settings.json`.

---

## Plan acordado — dificultad, economía y viralidad (2027-01-02)

**Este es el orden en que se va a trabajar.** Acordado con el usuario tras revisar el código real. No se pasa de un punto al siguiente sin haber cerrado el anterior, salvo que surja algo más urgente.

| # | Tanda | Por qué va ahí |
|---|---|---|
| **1** | **Arreglar la economía**: quitar el cambio de gemas a monedas y revisar las vidas | Sin esto nada de lo demás funciona. Mientras 1 gema valga 100 monedas, nada de lo que se ponga a la venta con gemas se va a comprar |
| **2** | **PLAY entra directo** al nivel que toca, y la lista se abre con un botón `Levels` en el menú y otro en la pantalla de victoria/derrota | Pequeño, y lo pidió el usuario. Un toque de más en la pantalla que más se usa |
| **3** | **Progresión de cubos**: esconderlos y darlos por bloques, con aviso al descubrir cada uno | Los doce tipos **ya están implementados**. Es el mejor resultado por esfuerzo de toda la lista |
| **4** | **Cartas de comodines**: desbloqueo permanente con gemas, recarga con monedas | Necesita el punto 1 hecho |
| **5** | **Compartir imagen** de la torre con el récord | Viralidad, y es una décima parte del coste del vídeo |
| **6** | **Compras reales (IAP)** | Necesita todo lo anterior y la app publicada en Play |

### La regla que separa las dos monedas

Decidida el 2027-01-02, responde a *"cómo usamos las gemas para que el usuario compre mejoras y no las use para comprar monedas"*:

> **Gemas: desbloquear algo para siempre. Monedas: recargar lo que se gasta.**

| | Gemas | Monedas |
|---|---|---|
| Qué compran | Desbloqueo permanente de un comodín o un cubo | Recargas de comodines, vidas, rescates |
| De dónde salen | Logros y, más adelante, dinero real | Jugar, anuncios, bonus diario |
| Se convierten en la otra | **Nunca** | — |

### Progresión de cubos propuesta

Los doce tipos (`Normal` `Piedra` `Plomo` `Plumas` `Hielo` `Fuego` `Gelatina` `Lava` `Hierba` `Agua` `Nube` `Bloqueo`) ya tienen física y comportamiento en el código: el fuego quema las plumas, el agua apaga el fuego, el hielo se derrite, la gelatina rebota. **No hay que crear ninguno.**

| Niveles | Cubos nuevos | Qué enseña |
|---|---|---|
| 1–5 | Normal, Piedra | Apuntar y soltar |
| 6–10 | Plomo, Plumas | El peso importa: uno aplasta, otro vuela |
| 11–15 | Hielo, Gelatina | No todo se queda quieto |
| 16–20 | Fuego, Agua | Los cubos se afectan entre sí |
| 21–25 | Lava, Hierba | La lava derrite todo; la hierba ancla |
| 26+ | Nube | El más difícil de colocar |

`Bloqueo` ya está limitado al nivel 16 (`GruaController.TipoDisponible`): ese es el mecanismo a copiar, no hace falta inventar otro. Y `ConfigTipoCubo.descripcionJugador` ya existe en el código **y no se usa en ninguna parte** — es el texto del aviso al descubrir un cubo.

### Comodines por bloques

- **Niveles 1–6:** solo Snap Perfecto, que es con el que ya empieza el jugador (`comodinesInventario = { 1, 0, 0, 0 }`)
- **Al ganar el 6:** aparece la carta de tiempo extra, que se desbloquea con gemas
- **Al ganar el 12:** carta de Cubo de Plomo
- **Al ganar el 18:** carta de Escudo

Una vez desbloqueado, cada comodín se recarga con monedas a los precios que ya existen (50–80).

### Sobre grabar pantalla para redes

Dos caminos, y uno cuesta diez veces más:

- **Vídeo real:** Android necesita `MediaProjection`, que es código nativo Java. Unity no lo trae. Implica un plugin, permisos que asustan al usuario y archivos de 20–40 MB. Semanas.
- **Imagen compartible:** una tarjeta con la torre, los cubos, las estrellas y el récord, más el botón de compartir nativo. `ScreenCapture` ya viene en Unity. Días.

**Se empieza por la imagen** (punto 5 del orden). El vídeo queda sin fecha.

## Estado global del proyecto

### Completado

- Sistema de anuncios AR propio (ARAdSystem) con auto-dimensionado y guía dinámica
- Economía: monedas, gemas, vidas con regeneración temporal, comodines
- HUD persistente (PlayerHeaderUI) con botón de acción contextual
- Tienda con tabs sincronizada por eventos
- Máquina de estados del juego, efecto pozo, flujo de rescate
- 40 niveles definidos en 8 bloques de dificultad
- Repositorio Git configurado y publicado

### Pendiente — Código

Reverificado contra el código real el 2026-09-21. Los cuatro siguen abiertos.

| # | Tarea | Archivo | Estado |
|---|---|---|---|
| 1 | **Sistema de sonido completo** — cero `AudioSource`, `AudioClip` o `PlayOneShot` en `Assets/Scripts`. Los únicos `AudioSource` del repo están **fuera** de `Assets/Scripts`, en el sistema de anuncios (`Packages/ARAdSystem/Scripts/ARAdBreak.cs:35,45,78,105,499` y `ARAdConfig.cs:81`), y el único `.wav` es de un sample de XR Interaction Toolkit | nuevo | No empezado |
| 2 | **Modo supervivencia** — no existe. Lo único que apunta a él es `LevelManager.cs:10`, donde `tiempoLimite = 0` ya significa "sin límite": es la base sobre la que construirlo | nuevo | No empezado |
| 3 | **Toggle de idioma** — cero ocurrencias de idioma/language/localization en todo `Assets/Scripts` | `PanelConfiguracion.cs` | **Aplazado** — decisión del 2026-09-21: la interfaz queda solo en inglés por ahora |
| 4 | Verificar en dispositivo que el bug de destrucción en cascada quedó resuelto | `CuboInteligente.cs:251-253` | Umbral presente (`caída > 3× la altura del cubo` **y** `velocidad > 2 m/s`), falta probar |
| 5 | **La mira se pone verde apuntando al lateral de un cubo** — el color solo depende de si el cubo llegó a su posición, nunca de *dónde* apunta; el raycast acepta cualquier cara porque no mira `golpe.normal`. **Decidido el 2026-09-22:** verde solo en la cara de arriba; en un lateral la mira queda roja, pero el jugador puede soltar igual (con su riesgo) | `GruaController.cs` | ✅ Resuelto el 2026-09-26, sin probar |
| 6 | **Licencias de imágenes** — hay imágenes de icons8, pngegg y Pngtree en `Assets/Imagenes`. Esos sitios suelen exigir atribución o licencia de pago para uso comercial, o prohíben ese uso. Riesgo de retirada en Play Store | `Assets/Imagenes/` | Detectado el 2026-09-22 — **alcance real medido el 2026-12-27, mucho menor de lo temido: ver hallazgo N7** |

### Modo sin fin (Endless / Survivor) — propuesta sin aprobar (2026-09-27)

El modo existe como idea desde hace tiempo pero **nunca se definió cuándo pierde el jugador ni cuándo acaba la partida**, que es justo lo que falta para poder construirlo. Propuesta escrita para poder discutirla:

| Regla | Propuesta | Por qué |
|---|---|---|
| Cámara / altura | La plataforma baja un cubo cada pocos cubos colocados | La torre nunca se sale de la pantalla; es lo que ya hace el pozo |
| Derrota | Cuando **caen 3 cubos** de la torre, no al primer error | Un fallo aislado no arruina 10 minutos de partida |
| Dificultad | El reloj **cuenta hacia arriba** y cada 10 cubos la grúa entrega más rápido | Da una curva sin necesidad de niveles |
| Recompensa | Monedas por altura; **gemas solo al batir tu propio récord** | Encaja con el plan de dar menos gemas y solo por metas |

**Decidido el 2026-09-27:** se pierde **cuando caen 3 cubos** de la torre.

**Decidido el 2026-10-10:** cuesta **una vida por partida** y los récords son **marca personal en el teléfono**, sin tabla global. Detalle y motivos en *Decisiones en curso*. Falta solo fijar el nivel de desbloqueo (propuesto: 20).

### Cuentas de usuario — implicación legal (2026-09-27)

El usuario pidió poder **entrar con Google o con correo y contraseña**. Antes de construirlo hay que saber que **invalida la política de privacidad actual**, que dice literalmente que no hay cuentas y que ningún dato sale del teléfono. Si se implementa hay que: declarar los datos recogidos en el formulario Data Safety de Play, reescribir las secciones de datos, borrado y GDPR/CCPA, y añadir un backend o un servicio gestionado (Play Games Services, Firebase). No es solo una pantalla de login.

**Decidido el 2026-09-27: nada de cuentas por ahora.** El progreso se queda en el teléfono, la política de privacidad actual sigue siendo cierta y se puede publicar tal cual. Las cuentas quedan para la v2; la maqueta se guarda como referencia, marcada como aplazada.

### Decisiones e ideas del 2026-09-27

**Decidido**

| Tema | Decisión |
|---|---|
| Técnica de interfaz | **Reconstruir con UI Toolkit.** El usuario prefiere más trabajo ahora a cambio de un mejor resultado a largo plazo |
| Identidad visual | **La landing manda.** La app usa su paleta (azul marino `#0e1124`, superficie `#1b2142`, dorado `#ffc94d`, celeste `#7fd4ff`, coral `#ff8a6b`), sus tipografías (Space Grotesk + Inter) y sus cubos isométricos. La pantalla de inicio muestra el logo y la ilustración de la landing |
| Grúa | **No existe en el juego**, así que se quitó de la landing. En su lugar el cubo entra desde fuera del encuadre, se alinea sobre la mira y se posa, en bucle |
| Línea GOAL | Se pone **verde** en cuanto el cubo se posa, en la landing y en el juego |
| Cambio de gemas | **1 gema = 100 monedas · 3 gemas = vidas llenas** |
| Notificaciones | **Una sola franja bajo el header**: entra deslizándose desde la derecha, se queda 4 s y sale igual. La usan monedas, gemas, comodines, tiempo extra, estrellas y avisos como "Platform descending". Se encolan de una en una |

**Plan de economía y progresión — por analizar, nada decidido**

Ideas del usuario (2026-09-27), inspiradas en Clash of Clans:

- **Menos gemas regaladas.** Hoy se dan por completar niveles; pasarían a darse **solo por metas concretas**, no por avanzar
- **Precios en tres monedas**: vidas y comodines podrían costar monedas, gemas o **dinero real**
- **Regalar comodines** como enganche: por racha diaria, por logros, por ver anuncios
- **Más comodines y más usos de las gemas** (ver la propuesta del 2026-09-26)
- **Insignias por logros**: investigar un catálogo de badges que el jugador gana al cumplir metas, visibles en su perfil

Al tocar esto hay que revisar la decisión del 2026-09-22 sobre las gemas (+1 por primera vez, +1 por 3 estrellas, +2 por bloque, +1 por récord, +2 por racha), que quedaría sustituida.

### Comodines nuevos propuestos — sin aprobar (2026-09-26)

Los 4 actuales ya funcionan bien. Estos cuatro cubren huecos que el juego tiene hoy; ninguno está implementado.

| Comodín | Qué hace | Por qué hace falta |
|---|---|---|
| **Congelar** | La torre queda inmóvil 8 segundos: nada se tambalea ni se cae | Hoy, cuando la torre empieza a bambolearse, el jugador solo puede mirar. Es el momento de más tensión y no hay nada que hacer |
| **Deshacer** | Quita el último cubo colocado y lo devuelve a la grúa | Un mal suelto arruina la partida entera; da una segunda oportunidad sin regalar el nivel |
| **Cámara lenta** | 15 segundos con el cubo cayendo a media velocidad | Ayuda en los niveles rápidos (TIME TRIAL), donde la grúa entrega cada 0,7 s |
| **Pegamento** | El próximo cubo se adhiere como la hierba: aguanta colgando mucho más | Convierte un tipo de cubo bueno (Hierba) en algo que el jugador puede elegir |

Cada uno necesita: precio en la tienda, icono, y una fila en el panel de la tienda (trabajo de Editor o del rediseño de interfaz).

### Propuestas del 2026-09-28 — pendientes de aprobación

Cuatro ideas del usuario mientras probaba. Ninguna implementada; **esperan su decisión**.

**1. La bajada de plataforma como comodín comprable.** Hoy es un botón gratis con 8 s de enfriamiento. La propuesta: el gratis pasa a 10–12 s y además se pueden **comprar bajadas** en la tienda, que se muestran como `×3` sobre el botón. Al pulsar se gasta una comprada si la hay, y si no, la gratis. Recomendación: **hacerlo, pero al revés** — que la comprada se guarde y se gaste primero la gratis cuando esté lista, para que nadie queme sus bajadas sin darse cuenta. Coste técnico: el inventario de comodines pasa de 4 a 5 huecos (`PlayerData.comodinesInventario`), con migración de los guardados existentes.

**1-bis. APROBADO e implementado el 2026-09-28: el cubo Lock.** Sin límite por partida de momento — el usuario decidió fijarlo con el juego delante. Si al probarlo la torre deja de dar miedo, el límite natural es 2 por partida.

**2. Cubo "Lock" — una plataforma nueva a media torre.** Cae como el plomo (aplasta todo, no se mueve nunca) y **corta la transmisión de peso**: los cubos de abajo dejan de recibir carga y la torre se puede seguir construyendo encima sin riesgo de que se venga abajo entera. Solo cuenta si cae **sobre** la torre, no si se suelta al vacío. Aparece a partir del nivel 16–20. Recomendación: **muy bueno**, es el primer cubo que cambia la estrategia en vez de la física de una pieza, y da un respiro natural en las torres largas. A definir antes de tocar código: si limita cuántos se pueden usar por partida (si no, la torre deja de ser frágil y el juego pierde tensión).

**3. Curva de gemas en vez de recorte plano.** El usuario llegó a 31 gemas solo probando, que a 100 monedas cada una son vidas y comodines casi infinitos. Su propia corrección: no recortar de golpe, sino **regalar mucho al principio para enganchar y bajar la cantidad y la frecuencia con el tiempo**. Recomendación: de acuerdo. La forma limpia es que las gemas de "primera vez" solo se paguen hasta cierto nivel (por ejemplo el 10) y a partir de ahí queden únicamente los logros raros — 3 estrellas, bloque completo, récord, racha de 7 días. Hay que decidir el nivel de corte.

**4. Grabar la partida con el fondo difuminado.** Ya estaba anotado como F6. El usuario insiste en que el desenfoque del mundo real **no se pueda desactivar en ajustes**: la app la usan menores y no puede ser una herramienta para grabar la casa de nadie. Técnicamente es lo más caro de los cuatro: hace falta capturar la cámara AR, aplicar el desenfoque en GPU sobre el fondo pero no sobre los cubos, y grabar a archivo en Android. Recomendación: dejarlo para después del lanzamiento, y que la primera versión grabe **solo los cubos sobre un fondo liso**, que es más barato y cumple el mismo objetivo.

### Ideas de cubos para analizar — V2 / V3 (2026-09-26)

Ideas del usuario, **sin decidir ni implementar**. Revisar en conjunto antes de tocar nada: varias cambian el equilibrio del juego.

| Idea | Detalle |
|---|---|
| Agua + Fuego | Deja **cenizas**: partículas negras que caen y desaparecen. El cubo de agua se va como vapor |
| Agua + Lava | La lava se convierte en roca **con vetas de lava** todavía visibles dentro. El agua se va como vapor |
| Nube, caída | Al soltarla tarda mucho en bajar (casi sin peso) |
| Nube, aplastada | Cualquier cubo que le caiga encima la hace desaparecer |
| Nube + Agua (en cualquier orden) | La nube **crece**, se vuelve negra y le salen rayos |
| Nube + Hierba | La hierba pasa a verde oscuro y se convierte en **hierba lluviosa**: le caen gotas constantemente, como un bosque lluvioso |
| Hierba + Agua (en cualquier orden) | La hierba **crece** y se hace notablemente más grande |
| Gelatina | Se une con el agua · se derrite con fuego y lava · se aplasta según el peso del cubo de encima |
| Perder altura al mezclar | El usuario lo ve bien: "este juego debe ser como Tetris, no todas las piezas te sirven en todo momento". **Revisar la decisión del 2026-09-26** de que el agua no se destruya al apagar el fuego: el usuario prefiere que el agua desaparezca como vapor |

**Decisión pendiente — orden de los cubos.** Hoy `GruaController.ElegirTipoAleatorio()` usa `Random.Range` sin semilla, con pesos por tipo. Cada jugador y cada partida reciben secuencias distintas, y al ser tiradas independientes puede salir una racha larga de un mismo tipo. Dos opciones a futuro: dejarlo así (más caótico), o usar una secuencia con semilla por nivel — todos los jugadores reciben los mismos cubos en el mismo orden, lo que permite comparar puntuaciones y competir de forma justa, como en Tetris.

### Pendiente — Funciones nuevas (pedidas el 2026-09-22)

| # | Función | Estado |
|---|---|---|
| F1 | **Pantalla de Settings** — `PanelConfiguracion.cs` existe pero **no está en la escena**: hoy no hay Settings ni forma de borrar los datos desde el juego. Debe incluir sonido, vibración, borrar datos (con confirmación), enlaces a Privacy y Terms, versión | Por diseñar |
| F2 | **Menú de usuario** — perfil con avatar, nombre y estadísticas | Por diseñar |
| F3 | **Usos de las gemas** — decidido el 2026-09-22: los tres usos (atajos premium, cosméticos y cambio por monedas) | Por diseñar |
| F4 | **Rediseño del panel de comodines** — hoy se ve poco profesional | Por diseñar |
| F5 | Sistema de sonido (ver tarea de código 1) | No empezado |
| F6 | **Grabación de partidas con el fondo real difuminado o pixelado** — pedido el 2026-09-22. El jugador puede grabar su partida, pero en el video el fondo de la cámara (la habitación) sale difuminado o pixelado y los cubos y la plataforma nítidos. Motivo: que no se vea lo que no queremos mostrar y que los jóvenes no graben su casa o su cuarto. Viable técnicamente: en ARFoundation la imagen de la cámara se dibuja en una pasada separada (`ARCameraBackground`), así que se puede difuminar solo esa capa sin tocar los objetos virtuales y sin segmentación. El video necesita un codificador nativo de Android (plugin propio con `MediaCodec`/`MediaRecorder`, o uno comercial). Afecta a la política de privacidad: habrá que declarar dónde se guardan los videos | Anotado, por diseñar |
| F7 | **Gemas con animación y motivo visible** — hoy se suman sin animación y el mensaje dice siempre "New Record!", aunque la gema sea por completar un nivel por primera vez. **Reglas aprobadas el 2026-09-22:** +2 al completar un nivel por primera vez · +1 extra si es con 3 estrellas · +5 al terminar cada bloque de 5 niveles · +1 por récord de altura · +3 el séptimo día seguido jugando. Cada una con animación y mensaje con el motivo | ✅ Resuelto el 2026-09-26, sin probar |
| F8 | **Los 6 tipos de cubo V2 no tienen comportamiento** — Gelatina, Lava, Hierba, Agua, Nube y Piedra aparecen en partida (1–3 % cada uno) con descripciones que prometen efectos ("Melts Ice and chars Normal blocks"), pero `CuboInteligente` no tenía ni una línea para ellos | ✅ Resuelto el 2026-09-26, sin probar |
| F9 | **Comodines** — comportamiento y señales visuales | ✅ Mejorado el 2026-09-26, sin probar. Quedan por decidir los comodines nuevos (abajo) |
| F10 | **Rediseño visual de todos los menús y pantallas** (11 paneles, 257 elementos de interfaz) y de la presentación de los cubos. **Decidido el 2026-09-22:** primero maquetas visuales para aprobar el estilo; después se elige la técnica (UI Toolkit o mejorar la interfaz actual) | Por diseñar: maquetas |
| F11 | **Landing con más ilustraciones** (vidas, gemas, monedas) y capturas reales del juego | Esperar a F10 para capturar la versión nueva |

**Orden de trabajo aprobado el 2026-09-22 — juego primero, luego lo visual:**
1. Mira (tarea 5), gemas (F7) y comportamiento de los 6 cubos V2 (F8)
2. Comodines (F9)
3. Rediseño de interfaz y de cubos (F10), sustituyendo las imágenes con licencia dudosa (tarea 6)
4. Landing con capturas nuevas (F11)
5. Grabación con fondo difuminado (F6)
6. Settings (F1), menú de usuario (F2) y usos de gemas (F3) según encajen en el rediseño

### Ya resuelto (estaba mal listado como pendiente)

Reverificado el 2026-09-21: las siete siguen en pie, ninguna se ha regresado.

| Tarea | Verificación |
|---|---|
| `GruaController.Instance` | Existe en `GruaController.cs:6` |
| `ReticuloVisible` | Existe en `GruaController.cs:30` |
| `ReticuloAlturaHit` | Existe en `GruaController.cs:32` |
| Sensibilidad de pinch | Sustituida el 2026-09-22 por un pinch proporcional (`SetupFase.EscalarYRotar`): la sensibilidad ya no existe ni hace falta |
| Mensajes de setup AR en inglés | Implementado (`SetupFase.cs:122`) |
| Interacciones entre tipos de cubo | Las 5 implementadas en `CuboInteligente.cs:582` (`AplicarEfectoDeImpacto`) |
| CuboPreview3D con RawImage | Implementado (RenderTexture presente) |
| ARM64 obligatorio de Play | Ya cumplido: `AndroidTargetArchitectures: 2` (solo ARM64) |

### Pendiente — Seguridad

28 hallazgos totales (19 de la auditoría + 9 nuevos, N1–N9). De ellos, 7 están resueltos en código (1, 2, 3, 5, 6, 16, 17), 3 cerrados como riesgo asumido (7, 14, N1), 1 cerrado por decisión de producto (N8) y 1 es informativo (N5): **quedan 16 abiertos**, y el hallazgo 4 es el único que todavía bloquea el lanzamiento. Todas las referencias `archivo:línea` fueron reverificadas el 2026-09-21 contra el código de `main`.

#### Bloqueantes

| # | Tarea | Archivo:Línea | Estado |
|---|---|---|---|
| 1 | Softlock durante el anuncio AR | `Packages/ARAdSystem/Scripts/ARAdBreak.cs:98,318-352` | ✅ Confirmado en código (`SegundosMaxEspera = 8f`). Sin probar en dispositivo |
| 2 | Farming infinito de monedas | `GameManager.cs` | ✅ Confirmado en código. Sin probar |
| 3 | Las vidas no bloquean nada | `GameManager.cs:226,1287,1295` | ✅ Confirmado: `HayVidasParaJugar()` en `:1295`, invocado en `:226` y `:1287`. **Corregido el 2026-12-30:** esta fila decía que `GastarVida()` estaba en `IniciarPartida():321`, que es el comportamiento **anterior** al 2026-09-27; hoy está en `MostrarGameOver()` (`:1024`), bajo `if (!gano)`. Sin probar |
| 4 | **Sin política de privacidad ni Data Safety** — la app pide cámara; Play lo exige | ficha de Play | **Media parte resuelta el 2026-12-29:** la política ya está publicada y accesible en https://jic51.github.io/AR-CUBE-TOWER/privacy.html. Falta el formulario Data Safety en Play Console |

#### Altos y medios

| # | Tarea | Archivo:Línea | Estado |
|---|---|---|---|
| 5 | Recompensa completa del anuncio sin verlo | `Packages/ARAdSystem/Scripts/ARAdBreak.cs:277` | ✅ Confirmado: el reloj arranca en el spawn del objeto |
| 6 | El pack de 3 vidas cobra 120 monedas y puede entregar 1 | `TiendaManager.cs` | ✅ Resuelto el 2026-09-21: se valida el hueco antes de cobrar y el botón solo se habilita si caben las 3. Precios movidos a constantes de `EconomiaManager`. Sin probar |
| 7 | Regeneración de vidas manipulable adelantando el reloj del teléfono | `EconomiaManager.cs:60` | ⚖️ **Riesgo asumido** el 2026-09-21 — ver *Decisión: el reloj del dispositivo* |
| 8 | ARCore Depth marcado *Required* pero desactivado en runtime — recorta dispositivos | `AR Core Settings.asset` (`m_Depth: 0`) | Pendiente — confirmado y agravado, ver hallazgo **N3** |
| 9 | Build sin endurecer | `ProjectSettings.asset` | Parcial — ID y `companyName` ya resueltos (ver **N4**); faltan R8, target SDK y keystore |
| 10 | API key `DEMO_KEY` serializada en la escena e inicializa el SDK en producción | `ARTowerGame.unity:6790` | Pendiente — confirmado |
| 11 | Guardado JSON sin HMAC — economía editable | `SaveSystem.cs:14` | Pendiente — confirmado (`JsonUtility.ToJson` + `File.WriteAllText`, texto plano) |
| 12 | Métodos `DEBUG_` sin `#if UNITY_EDITOR` (uno da 999 monedas) | `GameManager.cs:1369-1431` (métodos en `:1373, :1392, :1412, :1427`) | Pendiente — confirmado. Son 4 y ninguno está entre directivas. Riesgo real atenuado: son `[ContextMenu]` privados, no alcanzables desde la UI del build, pero viajan en el binario |
| 13 | Eliminar campo `fechaNacimiento` sin uso | `PlayerData.cs:9` | Pendiente — confirmado: es su **única** aparición en todo el repo |
| 14 | Bonus diario manipulable por fecha del dispositivo | `GameManager.cs:203`, `EntregarBonusDiario():676` | ⚖️ **Riesgo asumido** el 2026-09-21 — ver *Decisión: el reloj del dispositivo* |
| 15 | Nombre de usuario sin límite ni sanitización | `PanelConfiguracion.cs:125-127` | Pendiente — confirmado: la única validación es `Length > 0` |

#### Bajos

| # | Tarea | Archivo:Línea | Estado |
|---|---|---|---|
| 16 | `Application.OpenURL` sin validar el esquema de la URL | `Packages/ARAdSystem/Scripts/ARAdBreak.cs` (`TryNormalizarUrl`) | ✅ Resuelto el 2026-09-21: solo http/https; además completa `https://` cuando el anunciante escribe `www.marca.com`. Sin probar |
| 17 | `MostrarBreak()` no llama al callback si está ocupado → deja `timeScale` en 0 | `Packages/ARAdSystem/Scripts/LayeredAds.cs:103-111` | ✅ Resuelto en la Fase 1 — estaba mal listado aquí |
| 18 | `PlayerPrefs.DeleteAll()` borra claves de terceros | `PanelConfiguracion.cs:160` | Pendiente — confirmado |
| 19 | Log de API key visible en Logcat de producción | `Packages/ARAdSystem/Scripts/LayeredAds.cs:52` | Pendiente — confirmado. Imprime los primeros 8 caracteres en cualquier build |

#### Hallazgos nuevos (N1–N8)

N1–N6 del 2026-09-21; N7 y N8 del 2026-12-27.

| # | Hallazgo | Archivo:Línea | Severidad |
|---|---|---|---|
| **N1** | **El decrecimiento de recompensa por anuncio es evadible.** `CalcularRecompensaAd()` compara contra `DateTime.Now` (hora local del teléfono) para decidir si resetear `adsVistosHoy`. Adelantar la fecha del dispositivo devuelve la recompensa al 100 % tantas veces como se quiera, así que el fix de la Fase 1 no cierra el farming: lo encarece un toque de ajustes. Es el mismo agujero que el hallazgo 14, y también el 7: **los tres dependen del reloj del dispositivo** | `EconomiaManager.cs:123` | ⚖️ **Riesgo asumido** el 2026-09-21 — ver *Decisión: el reloj del dispositivo* |
| **N2** | `LayeredAds.Inicializar(null)` lanza `NullReferenceException`: el log evalúa `apiKey.Length` antes de cualquier guarda. Con cadena vacía funciona; solo `null` rompe. Un `if (string.IsNullOrEmpty(apiKey))` al entrar lo resuelve y de paso cubre el hallazgo 19 | `Packages/ARAdSystem/Scripts/LayeredAds.cs:47-52` | Bajo |
| **N3** | El hallazgo 8 es peor de lo listado: además de que `GameManager.cs:175-179` desactiva la oclusión en runtime, **no hay ni un solo `AROcclusionManager` en la escena** (0 ocurrencias en `ARTowerGame.unity`). Es decir, `m_Depth: 0` (*Required*) está recortando el catálogo de dispositivos a cambio de una función que el juego no usa en ninguna parte. Cambiarlo a *Optional* no rompe nada | `AR Core Settings.asset` | Medio |
| **N4** | El hallazgo 9 estaba parcialmente mal: **`stripEngineCode: 1` ya está activo**. Lo que de verdad falta, leído del asset: `AndroidTargetSdkVersion: 0` (Automatic), `AndroidMinifyRelease: 0` (sin R8) y `androidUseCustomKeystore: 0` (firma con la keystore de debug). El ID de aplicación y el `companyName` **ya quedaron resueltos** el 2026-09-21 — ver *Decisión: identificador de la aplicación* | `ProjectSettings.asset:184-189,292,298` | Alto — parcialmente resuelto |
| **N5** | No existe ningún `AndroidManifest.xml` propio en el repo: Unity genera el suyo en cada build. No es un fallo, pero conviene saberlo antes de la ficha de Play, porque declarar permisos a mano exigirá crear uno en `Assets/Plugins/Android/` | — | Informativo |
| **N6** | **El proyecto vive dentro de OneDrive** (`C:\Users\remod\OneDrive\Documents\JoseCastro\APPS\AR-CUBE-TOWER`), según la ruta del APK en el log del 2026-09-21. Unity y la sincronización en la nube se llevan mal: OneDrive intenta subir `Library/` y `Temp/` —decenas de miles de archivos que Unity reescribe constantemente—, lo que provoca bloqueos de archivo a media compilación, importaciones corruptas y builds más lentos. Que un build haya tardado 20 minutos encaja | Entorno de desarrollo | **En curso** — mudanza a `C:\Dev\AR-CUBE-TOWER` documentada en [`COMO-MOVER-EL-PROYECTO.md`](COMO-MOVER-EL-PROYECTO.md) |
| **N7** | **El problema de licencias de imágenes (tarea 6) es mucho más pequeño de lo que parecía.** Medido por GUID contra escenas, prefabs y materiales, no por nombre de archivo. De los 7 archivos sueltos de `Assets/Imagenes/`: **5 no los usa nadie** —`icons8-circled-record`, `icons8-square-border`, `icons8-target`, `pngegg.png`, `pngegg 1.png`— y se borran sin tocar código; `icons8-focus-100.png` es **el retículo** (`ReticuloMat.mat` → `Reticulo.prefab`), se ve en cada partida y hay que sustituirlo; la estrella de Pngtree solo la usa `TestAdConfig.asset`, que sale de la escena de producción por el hallazgo 10 y se la lleva con ella. Aparte, las **20 de `Assets/Imagenes/ICONS/` sí están todas en uso**, pero sirven a las tres pantallas que siguen en uGUI y a dos prefabs: migrarlas a UI Toolkit, donde los iconos se dibujan con `Painter2D` (`Iconos.cs`), deja la dependencia de PNG en **dos archivos** —`moneda.png` (`PrefabMoneda`) y el retículo—. Conclusión: la tarea 6 deja de depender del rediseño visual completo | `Assets/Imagenes/` | Alto → **reducido a dos archivos** |
| **N8** | **No hay ningún anunciante real, y la economía depende de los anuncios.** El SDK se inicializa con `layeredApiKey: DEMO_KEY` (hallazgo 10, confirmado en `ARTowerGame.unity:6790`) y el único anuncio que existe es `TestAdConfig.asset`, que apunta a `WWW.DENTACCEPT.COM`. **Corrección del 2026-12-29:** el 27 anoté eso como "una marca inventada" y no lo es — DentAccept es otro proyecto del propio usuario (`jic51/dentaccept-mvp`). Es decir, el anuncio de prueba ya era, sin que nadie lo dijera, un caso de promoción cruzada entre sus proyectos. Pero las recompensas por ver anuncios (50/35/20/10 monedas) y **el rescate tras perder** son piezas centrales del juego: no son un extra que se pueda apagar. El día del lanzamiento el anuncio tiene que mostrar *algo*. Son tres salidas posibles y ninguna está decidida: (a) conseguir un anunciante antes de publicar, (b) lanzar con una red de anuncios de terceros en vez del sistema propio, (c) lanzar con autopromoción —anuncios del propio juego— y mantener la recompensa. No es un fallo de código: es la decisión de producto que falta para que el MVP sea coherente | `ARTowerGame.unity:6790`, `TestAdConfig.asset` | ✅ **Cerrado el 2026-12-29: autopromoción** (D10) |
| **N9** | **El sistema de anuncios ya soporta video, y nadie lo estaba usando.** `ARAdConfig` tiene `TipoContenidoAd.Video` y un campo `videoClip` desde siempre, y `ARAdBreak.SpawnVideo()` (`:528-549`) monta un `VideoPlayer` sobre `RenderTexture`. Lo que se ve hoy son estrellas porque `TestAdConfig.asset` está en `tipoContenido: 0` (Imagen) con la estrella de Pngtree. **Pero ese camino tiene seis defectos, y ninguno se nota hasta que se usa:** (1) **sin audio** — `audioOutputMode = None` fijo, un anuncio en video mudo vale la mitad; (2) **la resolución sale del tamaño en metros** —`_tamanoAdCalculado.x * 512`—, así que un anuncio de 0,5 m se reproduce a 256 px de ancho, borroso; (3) **la relación de aspecto es la del quad, no la del video**: un video vertical sale estirado; (4) **llama a `Play()` sin `Prepare()`**, así que el primer medio segundo muestra la `RenderTexture` sin inicializar justo cuando el usuario gira a mirar; (5) **la `RenderTexture` no se libera nunca** — `OnDestroy` solo suelta `_texFrame`, y `_videoPlayer` se guarda en un campo que no se vuelve a tocar; (6) **solo acepta `VideoClip`**, un asset dentro del APK: sirve para la autopromoción, pero significa que el video de cada anunciante tendría que viajar dentro de la app. Para anunciantes de verdad hace falta `VideoPlayer.url` | `ARAdBreak.cs:528-549`, `ARAdConfig.cs:44-45` | Medio — **bloquea la autopromoción de D10** |

### Pendiente — Pruebas en dispositivo

Recopilado el 2026-10-11. Mucho de lo construido desde el 2026-09-22 ya se ha visto en vídeo jugando, y de ahí salieron los arreglos del 27, 28 y 30 de septiembre. **Lo que sigue sin validar es otra cosa: flujos que no aparecen jugando normal y hay que provocar a propósito.** Casi todos tocan dinero o anuncios, que es donde un fallo cuesta caro.

| # | Qué provocar | Qué debe pasar | Desde |
|---|---|---|---|
| P1 | Ver un anuncio **acostado o de cara a una pared**, sin apuntar nunca | A los 8 s el anuncio aparece igual frente a la cámara. El juego **no** se congela | 2026-09-20 |
| P2 | Perder a propósito **dos veces seguidas** | No aparecen monedas gratis. La vida se cobra y el progreso se guarda | 2026-09-20 |
| P3 | Quedarse **sin vidas** e intentar jugar | Bloquea, avisa "No lives left!" y abre la tienda | 2026-09-20 |
| P4 | Ver **cuatro anuncios el mismo día** | La recompensa baja: 50 → 35 → 20 → 10 monedas | 2026-09-20 |
| P5 | Comprar el **pack de 3 vidas teniendo 4** | El botón está deshabilitado y explica el motivo. No cobra 120 por una vida | 2026-09-21 |
| P6 | Pulsar el **enlace del anunciante** en un anuncio | Abre el navegador; nada raro con esquemas que no sean http/https | 2026-09-21 |
| P7 | Completar el **nivel 6 y luego el 7** por primera vez | El 6 da gema por "First clear"; el **7 ya no**. El 10 sí da "Block complete" | 2026-10-11 |
| P8 | Dejar caer un cubo desde muy alto sobre la torre | No se destruye media torre en cascada (umbral de `CuboInteligente`) | pendiente desde el inicio |
| P9 | Jugar con **una vida sola** hasta perderla, y esperar | Se regenera 1 cada 30 min. **Ojo: esto es V36** — son 48 vidas gratis al día y por eso nunca falta nada | 2027-01-02 |
| P10 | Cambiar **gemas por monedas** en la tienda | Funciona, y ese es justo el problema (V33). Comprobar que existe el botón antes de quitarlo | 2027-01-02 |

P1–P6 son los flujos de la auditoría de seguridad, confirmados leyendo el código pero nunca ejecutados. P7 es el corte de gemas de ayer.

### Pendiente — Trabajo en el Editor de Unity

| Tarea | Dónde |
|---|---|
| Ejecutar "CubePile → Crear Materiales de Cubos Faltantes" | Menú del Editor |
| Conectar campos de botones y textos | Inspector de `TiendaManager` |
| Cambiar onClick del botón pausa a `PlayerHeaderUI.OnBotonAccionClick()` | Inspector |
| Crear GameObjects hijos `IconoPausa` e `IconoCerrar` | Jerarquía del Canvas |
| Asignar textura a `TestAdConfig.texturaImagen` | Inspector |
| ~~Asignar las **3 imágenes de estrella por separado**~~ | ✅ Ya no aplica: desde `2f12ac2` las estrellas se dibujan con `Painter2D` en `ResultadoUI.cs` y no dependen del Inspector |
| Asignar `textoPrecioVida1` y `textoPrecioVidaPack` (el pack muestra "50" pero cuesta 120) | Inspector de `TiendaManager` |
| ~~Commitear `Assets/Scripts/UI/ResultadoUI.cs.meta`~~ | ✅ Hecho el 2027-01-01 desde el Mac, commit `7981c90` |

### Pendiente — Publicación (2 de 7)

- ~~Decidir el `applicationIdentifier` definitivo~~ ✅ `io.github.jic51.arcubetower` — ver *Decisión: identificador de la aplicación*
- ~~`companyName` real en lugar de `DefaultCompany`~~ ✅ `jic51`
- ~~Keystore de Android~~ ✅ **Creada el 2026-12-29.** Alias `arcubetower`, archivo en `/Users/jicv_91/Desktop/Jose Projects/Unity Projects/AR_TOWER_GAME_FIRMA/keystore.keystore`, fuera de la carpeta del proyecto como corresponde. **Queda el respaldo**, que es la mitad que de verdad importa: pasos en [`COMO-CREAR-LA-KEYSTORE.md`](COMO-CREAR-LA-KEYSTORE.md). Y ojo con la máquina de Windows: esa ruta no existe allí y Unity fallará al compilar hasta que se copie la keystore y se vuelva a seleccionar
- Ícono de la app — **confirmado el 2026-12-27: no hay ninguno.** `ProjectSettings.asset` tiene `m_BuildTargetIcons: []`
- Capturas de pantalla para la ficha — **faltan también el gráfico destacado de 1024×500 y las descripciones**, que Play exige y no estaban listados
- Política de privacidad y Terms: ✅ **borrador** en `docs/` (2026-09-22), con la ley aplicable ya fijada en **Utah** (2026-10-10). Pendiente de revisión por un abogado. Falta el formulario Data Safety en Play Console
- ~~Activar GitHub Pages~~ ✅ **Vivo y verificado el 2026-12-29**: la landing, Privacy y Terms responden en https://jic51.github.io/AR-CUBE-TOWER/
- Landing: ✅ `docs/index.html`, publicada. Falta F11 (capturas reales e ilustraciones) y cambiar el botón "Coming soon to Google Play" por el enlace real el día del lanzamiento
- Optimización de build: R8 activo y target SDK fijo en lugar de Automatic

---

## Decisiones cerradas — 2026-10-11

Planteadas el 10 de octubre, confirmadas el 11.

### Las gemas: cuánto se regala y hasta cuándo

**Lo que el juego da hoy**, leído de `EconomiaManager.cs:33-39` y `GameManager.CalcularGemas()` — no de la bitácora, que tenía cifras viejas:

| Motivo | Gemas | Veces en 40 niveles | Total |
|---|---|---|---|
| Completar un nivel por primera vez | +1 | 40 | **40** |
| Hacerlo con 3 estrellas (solo la primera vez) | +1 | hasta 40 | **40** |
| Último nivel de cada bloque de 5 | +2 | 8 | **16** |
| Récord de altura | +1 | ilimitado | — |
| Siete días seguidos jugando | +2 | recurrente | — |

**Terminar el juego al 100 % da unas 96 gemas**, más récords y rachas. A 100 monedas por gema son 9.600 monedas, y una vida cuesta 50: el equivalente a 192 vidas. Confirma el diagnóstico del usuario, con números.

**Su propuesta (2026-10-10): cortar en el nivel 6**, planteada como idea a validar.

**Análisis.** La dirección es correcta y el 6 es defendible: cae justo después del primer bloque y antes de que el juego se ponga serio. Pero tiene dos problemas:

1. **Es un acantilado, no una curva.** El jugador cobra seis niveles seguidos y luego nada durante treinta y cuatro. Contradice su propia formulación del 2026-09-28 — *"regalar mucho al principio y bajar la cantidad y la frecuencia con el tiempo"* —, que describe un descenso, no un corte.
2. **No está dicho a qué reglas se aplica.** Si corta solo "primera vez", las 3 estrellas siguen dando 40 gemas y el recorte apenas se nota. Si corta las tres, el total baja de 96 a **14**, un 85 % menos, y las gemas dejan de significar nada.

**DECIDIDO E IMPLEMENTADO el 2026-10-11: el corte del usuario en el 6, dejando vivos los bloques.**

| Niveles | Primera vez | 3 estrellas | Fin de bloque |
|---|---|---|---|
| 1–6 | +1 | +1 | +2 |
| 7–40 | 0 | 0 | +2 |

Total: **28 gemas** en los 40 niveles (6 + 6 + 16), más récords y rachas. Baja de 96 a 28, un 71 % menos. El arranque sigue siendo generoso y a partir del 7 queda una recompensa cada cinco niveles: menos cantidad y menos frecuencia, lo pedido, sin que el grifo se cierre del todo.

**En código:** `EconomiaManager.NIVEL_FIN_GEMAS_PROGRESO = 6` y la guarda `pagaProgreso` en `GameManager.CalcularGemas()`. El fin de bloque queda fuera de esa guarda a propósito: sin él, a partir del 7 no habría ninguna gema por jugar y el descenso sería un muro.

**Queda apuntado para la próxima revisión de economía:** `GEMAS_POR_RECORD` es ahora la única fuente ilimitada de gemas que sobrevive, porque el récord de altura se puede batir sin tope. Mientras el récord sea difícil de mover no es un problema, pero si el jugador encuentra la forma de subir un cubo cada partida, se convierte en un grifo abierto.

### El modo sin fin

**Decidido el 2026-10-10**

| Regla | Decisión |
|---|---|
| Coste | **Una vida por partida**, igual que el resto del juego |
| Derrota | Cuando caen **3 cubos** (decidido el 2026-09-27) |
| Récords | **Marca personal, guardada en el teléfono.** Nada de tabla global por ahora |

**Por qué no hay tabla global todavía** — responde a la pregunta del usuario, *"¿cómo la hacemos si no compartimos datos?"*: no se puede, y la respuesta ya estaba tomada. La decisión del 2026-09-27 de no tener cuentas es justo lo que lo impide: una tabla de récords necesita identificar a cada jugador en un servidor, y eso son datos saliendo del teléfono.

Hay una vía que **no exige backend propio**: Google Play Games Services da tablas de clasificación gestionadas y gratuitas. Pero el jugador tendría que iniciar sesión con su cuenta de Play Games, su identificador saldría del dispositivo, habría que declararlo en Data Safety y reescribir la política de privacidad, que hoy dice que ningún dato sale del teléfono.

Es exactamente el mismo paquete que ya se aplazó. **La tabla global va con las cuentas, en la v2**, y entonces sale casi gratis porque Play Games resuelve identidad y clasificación a la vez. Hasta entonces, marca personal.

**Desbloqueo — decidido el 2026-10-11: al superar el nivel 20.** El cubo Lock aparece en el 16 (`GruaController.NivelMinimoBloqueo`), así que a esas alturas el jugador ya ha visto todas las mecánicas; además el 20 cierra bloque.

#### Contador de cubos caídos — pedido el 2026-10-11

El jugador tiene que **ver cuántos cubos lleva perdidos**, y el contador es exclusivo de este modo: en los niveles normales no aparece.

**Recomendación: tres iconos de cubo que se van apagando, mostrando lo que queda, no lo perdido.** Tres razones:

- **Lo que queda crea tensión; lo perdido crea culpa.** "Te quedan 2" empuja a seguir; "has perdido 1" recuerda el error.
- **Cubos, nunca corazones.** El HUD ya usa corazones para las vidas de la economía. Dos contadores de "te quedan N" con el mismo icono se confunden, y aquí son cosas distintas: las vidas se pagan al perder la partida, los cubos son la partida.
- **Sin texto.** El HUD en AR ya va cargado y el jugador está mirando la torre. Tres iconos se leen de reojo; un "2/3" obliga a enfocar.

Va en la cabecera del HUD, junto a los recursos, por la misma razón por la que el 2026-09-30 se sacaron de ahí los avisos: lo que tapa la torre estorba.

**Además, cada caída necesita su aviso.** Si el contador baja en silencio, el jugador no sabe qué pasó. La línea de avisos de la cabecera ya existe desde el 2026-09-30 y sirve: *"Block lost — 2 left"*.

**A definir antes de escribir código — qué cuenta como cubo caído.** Hoy un cubo puede desaparecer de tres formas distintas y no son lo mismo:

| Caso | ¿Cuenta? | Comentario |
|---|---|---|
| Se cae de la torre ya colocado | **Sí**, es el caso que define la derrota | |
| Se suelta al vacío y nunca llega a posarse | Por decidir | Castigarlo dos veces (pierde el cubo *y* una vida de las tres) puede ser duro |
| Se destruye por el umbral de caída (`CuboInteligente`, caída > 3× su altura) | Por decidir | Técnicamente es el mismo evento que el primero, pero el cubo revienta en vez de rodar |

Sin resolver esto, el contador bajará en situaciones que el jugador no entiende.

**El modo queda especificado y listo para construir**, salvo los tres casos de la tabla. No existe ningún código del modo sin fin todavía.

---

## Decisiones permanentes

Decisiones que ya están tomadas y no hay que volver a discutir. Si alguna se revisa, se anota aquí la fecha y el motivo.

### Decisión: las vidas se pagan al perder, no al jugar — 2026-09-27

**Propuesta del usuario, aceptada.** Antes se descontaba una vida al empezar cada partida (`GameManager.IniciarPartida`). Ahora se descuenta en `MostrarGameOver(gano: false)` y solo ahí.

**Por qué:** cobrar por partida castigaba jugar bien. Quien encadenaba diez niveles sin fallar acababa sin vidas igual que quien perdía diez veces, y la vida dejaba de significar nada. Una vida es lo que cuesta una derrota; el jugador que no falla no debería toparse nunca con el muro.

**Efectos:**
- El comodín Escudo (80 monedas, "keeps your life if you lose") **por fin hace algo**. Antes la vida ya estaba cobrada cuando se activaba, así que `escudoActivo` no se leía en ninguna parte: se compraba, se activaba y no protegía nada. Ahora `ComodinesManager.ConsumeEscudo()` se llama al perder, antes de devolver los comodines no usados.
- Se juega más por sesión, así que se ven más anuncios y el embudo de la tienda se alimenta de derrotas, que es cuando el jugador tiene motivo para comprar.
- El riesgo, a vigilar cuando haya datos: un jugador muy bueno podría no gastar vidas nunca. Aceptable — ese jugador ya no era cliente del muro de vidas.

### Decisión: identificador de la aplicación — 2026-09-21

**`io.github.jic51.arcubetower`**, aplicado en `ProjectSettings.asset:173`. `companyName` pasa de `DefaultCompany` a `jic51`.

El proyecto no tiene dominio propio. La convención de Android es usar un dominio en orden inverso, y `io.github.<usuario>` es la forma estándar y reconocida de derivar un espacio de nombres de una cuenta de GitHub cuando no hay dominio: está respaldado por https://jic51.github.io/AR-CUBE-TOWER/, que sí controlamos. El ID anterior, `com.unity.jc.ARTowerGame`, colgaba de un dominio de Unity Technologies.

**Por qué importaba decidirlo ya:** el ID es libre de cambiar mientras el proyecto no se haya subido nunca a Play Console. Desde la primera subida —incluso a un canal de prueba interna— queda congelado de por vida: Play lo usa como clave primaria de la ficha. Cambiarlo después no es editar un campo, es publicar una aplicación distinta, con ficha nueva, URL nueva, cero instalaciones y cero reseñas, y los usuarios que ya tuvieran la anterior no recibirían la actualización. El ID viejo tampoco se libera.

**Efecto secundario a tener en cuenta:** en Android la ruta de datos de la app deriva del ID, así que **los guardados de cualquier dispositivo de prueba se pierden** en la próxima instalación. Sin consecuencia real: `DEBUG_DarRecursos` rehace el estado.

### Decisión: el reloj del dispositivo — 2026-09-21

**Riesgo asumido y documentado. Cierra los hallazgos 7, 14 y N1.**

La regeneración de vidas, el bonus diario y el decrecimiento de recompensa por anuncio leen la fecha y hora del teléfono. Un jugador que adelante el reloj en ajustes puede regenerar vidas al instante, cobrar el bonus diario varias veces al día y resetear el contador de anuncios para mantener la recompensa al 100 %.

**No se va a corregir**, y el motivo es que el remedio cuesta más de lo que evita: anclar el tiempo a NTP o a un servidor propio mete una dependencia de red en el arranque de un juego que hoy funciona entero sin conexión, y obliga a decidir qué pasa cuando esa consulta falla.

**Lo que hace aceptable el riesgo:** aquí no hay dinero real. El jugador que manipule el reloj se hace trampas a sí mismo en un juego de un solo jugador, sin clasificaciones ni compras integradas. El daño máximo es que se salte una espera diseñada para él.

**Lo que invalidaría esta decisión —revisarla si ocurre cualquiera de estas—:**

- Se añaden compras integradas con dinero real
- Se añade una clasificación, un multijugador o cualquier comparación entre jugadores
- El contrato con un anunciante empieza a pagar por impresión, porque entonces el reloj manipulado nos cuesta dinero a nosotros o al anunciante

Mientras nada de eso pase, estos tres hallazgos **no son fallos pendientes** y no deben volver a listarse como tales.

---

## Sesiones

### 2027-01-01 (noche) — El código compiló. Primera vez.

**Lo importante de esta sesión no es un arreglo, es que por fin se cerró el agujero de verificación.** El usuario hizo el `git pull` en el Mac y abrió Unity con todo lo acumulado: cinco sesiones de código escrito a ciegas desde la nube, más los dos arreglos de hoy. **Nada en rojo en la Console.** Ni un error de compilación.

Eso no cambia la regla de que aquí no hay Unity ni se puede dar nada por verificado. Cambia lo que se puede esperar de ella: escribiendo con cuidado, leyendo las APIs una a una antes de usarlas y cruzando las clases contra el USS, el código sale compilable.

**Y destapó por qué los videos engañaban.** El pull imprimió `Updating 2f12ac2..5518f00`: el Mac estaba en el commit del **30 de septiembre**, tres meses atrás. Ver el análisis de V12.

#### Lo que costó media sesión y no debería repetirse

| Problema | Qué pasaba | Cómo se resolvió |
|---|---|---|
| No aparecía la carpeta | `find` desde `~` no sigue los enlaces de iCloud, y además **la carpeta no se llama `AR-CUBE-TOWER` sino `AR_Tower_Game`** | `mdfind -name BITACORA.md` |
| `cd: too many arguments` | Se pegó un comentario mío (`← cambia la ruta`) como si fuera parte del comando | Culpa mía: nunca poner anotaciones en la línea de comando |
| `Can not sign the application` | Unity **no guarda las contraseñas de la keystore en el proyecto**, las pide una vez por sesión | Reescribirlas en Publishing Settings |
| `Username for 'https://github.com'` | GitHub no acepta contraseñas desde 2021 | Token clásico con permiso `repo` + `credential.helper osxkeychain` |
| `Need to specify how to reconcile divergent branches` | Las dos máquinas habían empujado a `main` y git no elige solo | `git config --global pull.rebase false` |

Todo eso queda escrito en `CLAUDE.md`, en *El repositorio en el Mac del usuario*, para no volver a gastar una sesión en ello.

**Regla nueva que salió de aquí:** mientras el usuario esté subiendo desde el Mac, **desde la nube no se sube nada**. Un commit de aquí en mitad de su `push` se lo rechaza, y ya pasó dos veces seguidas esta noche.

### 2027-01-02 (noche) — Verificado en el teléfono, y plan nuevo

**Las tres tandas pendientes pasaron la prueba en dispositivo.** El usuario compiló desde el Mac y confirmó una a una:

| Tanda | Qué se probó | Resultado |
|---|---|---|
| Arreglo 3 — pausa | Pausar durante el escaneo, volver sin perder la plataforma | ✅ |
| Arreglo 4 — victoria | Estrellas, monedas volando, fondo sin cámara | ✅ |
| Arreglo 5 — menú y ajustes | Menú, perfil, cambio de nombre, sonido que persiste, privacidad y términos, PLAY | ✅ |

Segunda vez seguida que el código escrito desde la nube compila y funciona a la primera.

**De la prueba salieron dos cambios de diseño,** los dos del usuario y los dos correctos:

1. **PLAY debe entrar directo a jugar**, no a la lista de niveles. Yo había recomendado lo contrario comparándolo con Candy Crush, y el argumento no se sostiene: allí el mapa *es* el juego, aquí la lista es un trámite entre el jugador y la partida. Un toque de más en la pantalla que más se usa.
2. **30 segundos de comodín es demasiado.** Al ir a comprobarlo resultó peor de lo que parecía: el nivel 1 dura 20 segundos, así que el comodín multiplica por 2,5 el tiempo del nivel. Baja a 5–10 segundos (V35).

**Y una conversación de producto entera**, que quedó recogida en *Plan acordado — dificultad, economía y viralidad*. Lo que se encontró al revisar el código para responderla:

- **Los doce tipos de cubo ya están implementados** y salen todos desde el nivel 1 (V34). La noticia buena disfrazada de problema: no hay que crear cubos, hay que esconderlos.
- **El cambio de gemas por monedas anula la moneda premium** (V33).
- **Ganar es más rentable que jugar** y las vidas se regeneran 48 veces al día (V36).
- **No hay compras reales** en el proyecto (V37).

**Nada de esto se ha tocado todavía.** El usuario pidió expresamente anotar y subir el plan sin implementar nada.

### 2027-01-02 — Arreglo 5: el menú principal y los ajustes

**Con esto se cierra la migración de interfaz.** El menú era la última pantalla que seguía siendo la original, y la peor donde dejarla: es la primera que ve el jugador al abrir el juego, así que decidía cómo se percibe el producto entero.

**Dos decisiones del usuario antes de empezar** (preguntadas porque cambiaban el diseño):

1. **El nombre se edita en Ajustes, no en el menú.** Los campos de texto de UI Toolkit abren el teclado de Android por una vía distinta a la de uGUI. Si falla, mejor que falle en una pantalla secundaria y no en la primera: el menú sigue funcionando y se puede jugar igual. Es además donde la gente busca esa opción.
2. **PLAY abre la lista de niveles**, no la última partida. El jugador ve su progreso y sus estrellas antes de entrar, que es justo el momento en que decide si sigue jugando.

| Archivo | Qué |
|---|---|
| `Assets/Scripts/UI/MenuUI.cs` | Nuevo. Fondo opaco, título con el cubo de la landing, perfil que abre Ajustes, PLAY grande, Store y Settings, y barra propia de monedas, gemas y vidas |
| `Assets/Scripts/UI/AjustesUI.cs` | Nuevo. Nombre, avatar, sonido, vibración, privacidad, términos, versión y borrado con confirmación |
| `Assets/Scripts/UI/Iconos.cs` | Tres iconos más dibujados con `Painter2D`: engranaje, lista y bolsa |
| `Assets/Scripts/GameManager.cs` | `case Menu` abre `MenuUI` y apaga el panel viejo; el bonus diario ya no enciende el header; `AjustesUI.AplicarPreferencias()` al arrancar |
| `Assets/Scripts/UI/HudUI.cs` | Las monedas animadas ahora consultan también el menú, donde cae el bonus diario |

**Por qué el selector de avatar se rehízo en vez de reutilizar el `AvatarPickerUI` viejo:** ese es uGUI, y el Canvas queda **por debajo** del panel de UI Toolkit (`sortingOrder = 100`). Se habría abierto invisible. El mismo motivo, al revés, que la trampa del `EventSystem` anotada el 2027-01-02.

**Por qué los interruptores no usan el `Toggle` de UI Toolkit:** su casilla es demasiado pequeña para un dedo y no se puede estilar bien. Son botones enteros que dicen ON u OFF.

**En el diálogo de borrado, el botón seguro va primero y destacado.** Es la única acción del juego sin vuelta atrás, y el botón que se pulsa sin mirar tiene que ser el que no rompe nada.

**Privacidad y términos ya existían** en la landing (`docs/privacy.html`, `docs/terms.html`, publicadas en `jic51.github.io/AR-CUBE-TOWER`), así que se enlazan con `Application.OpenURL`. Las tiendas exigen que sean accesibles desde dentro de la app.

**Dos bugs propios, cazados antes de subir.** El primero era de compilación: `MenuUI.Abrir()` llamaba a `m.Refrescar()`, y `Refrescar()` es estático — C# no deja llamar un método estático a través de una instancia. El segundo, que el contador del menú saltaba al total en vez de subir con las monedas del bonus, porque leía el saldo real; ahora lee `PlayerHeaderUI.MonedasMostradas`, que descuenta lo que sigue en el aire.

**Comprobación que merece la pena repetir:** `PlayerHeaderUI.Mostrar(true)` ya no aparece en ningún archivo. La barra vieja queda retirada del todo, que era la mitad pendiente de V25. El componente sigue existiendo porque `AnimadorMonedas` usa sus contadores estáticos, que funcionan con el objeto desactivado.

**Verificación.** `tree-sitter`: 36 archivos, 10.833 líneas, 0 errores. Clases cruzadas contra el USS (ninguna sin estilo), 200 llaves equilibradas, GUIDs sin duplicados, y un barrido nuevo que busca llamadas a métodos estáticos desde una instancia — que es lo que cazó el primer bug. **Sin compilar.**

**Qué queda en uGUI:** nada de la interfaz principal. Siguen ahí `PanelConfiguracion`, `AvatarPickerUI`, `BotonNivelUI` y `PlayerHeaderUI` como componentes muertos o de apoyo, pendientes de una limpieza que conviene hacer con Unity delante para no romper referencias de la escena.

### 2027-01-02 — Arreglo 4: la victoria, por fin celebrada

**Lo que pidió el usuario, literal:** *"cada vez que el usuario gana una partida hay que hacerle que lo vea, debemos mostrar la pagida de you won sin el fondo que muestra el juego de la camara, y en ese momento desactivar la camara y la busqueda de planos para darle un descanso al telefono, con las monedas que se gano moviendose hacia el monton de arriba y tambien las estrellas viajando y metiendose en su lugar y parpadeando como en candy cruch. y que el usuario decida si quiere seguir o parar o ir al menu"*.

**El problema de fondo no era la animación, era que ganar y perder se sentían igual.** La tarjeta aparecía entera de golpe, con las estrellas ya puestas y el premio ya escrito. No había nada que mirar.

| Qué | Cómo |
|---|---|
| Fondo sin cámara | `.resultado__fondo` pasa de `rgba(…, 0.94)` a opaco. Ese 6% solo dejaba ver el último fotograma congelado de la cámara, que parecía un fallo de pintado |
| Descanso del teléfono | `GameManager.ApagarAR()`: apaga `ARSession` y `ARPlaneManager`, y esconde los planos detectados |
| Estrellas estilo Candy Crush | Caen una a una desde 2.6× con rebote, y al aterrizar se enciende un destello de doce rayos dibujado con `Painter2D` |
| Monedas al montón de arriba | Barra de saldos propia arriba a la derecha. Los iconos salen del chip del premio, hacen un arco y aterrizan en el contador, que **sube con cada uno** en vez de saltar al total |
| Que el jugador decida | Los botones no aparecen hasta que termina la celebración. **Tocar la pantalla la salta entera** — en móvil nadie aguanta la misma animación veinte veces |

**Tres trampas, dos de ellas bugs propios detectados antes de subir.**

1. **`MostrarGameOver` no pasa por `CambiarEstado`.** Puse el apagado de AR en el `case EstadoJuego.GameOver` del switch y no se habría ejecutado nunca. El método asigna `estadoActual` a mano; ya lo avisaba un comentario de antes.
2. **El anuncio que viene después es un AR Break y necesita la cámara.** Apagar AR al entrar en `MostrarGameOver` lo habría roto. Ahora se apaga justo cuando la tarjeta va a taparla: sin anuncio, al mostrarla; con anuncio, al cerrarlo.
3. **Saltar la animación contaba dos veces** lo que ya había aterrizado. Resuelto con una meta fija (`_metaMonedas`) a la que el contador se limita, en vez de ir sumando a ciegas.

**Por qué las estrellas son tres piezas superpuestas** (hueco, relleno y destello) y no una: si el relleno y el contorno fueran el mismo elemento, la animación de escala agrandaría también el hueco y no se leería el gesto de *llenarse*.

**Lo que NO se tocó:** `AnimadorMonedas` sigue intacto y en uso para el bonus diario y el anuncio de rescate, que no pasan por esta pantalla.

**Verificación.** `tree-sitter`: 34 archivos, 10.133 líneas, 0 errores. Clases cruzadas contra el USS (ninguna sin estilo), llaves equilibradas, y cada API comprobada contra su archivo — ahí salió que `EconomiaManager.Monedas` es **de instancia, no estática**, que es justo el tipo de error que el parser no ve. **Sin compilar.**

### 2027-01-02 — Arreglo 3: la pausa, y la trampa del setup

**Lo que parecía un arreglo de apariencia traía dentro uno de verdad.** Al contar lo de la pausa, el usuario añadió que **solo se podía pausar o salir después de encontrar plano y anclar**. Es decir: si el teléfono no encontraba superficie —mala luz, suelo liso, una alfombra— el jugador quedaba atrapado en el setup y la única salida era matar la app. Eso no es apariencia, es la clase de fallo que hace que alguien desinstale.

**Qué se hizo.**

| Archivo | Qué |
|---|---|
| `Assets/Scripts/UI/PausaUI.cs` | Nuevo. Velo translúcido en vez de pared azul: en AR la mesa del jugador sigue viéndose. Una sola acción principal (RESUME), la tienda debajo, y reiniciar y salir abajo, separados y sin color de alarma — perdían la partida y el rojo invitaba a pulsarlos. Los recursos van en la propia tarjeta |
| `Assets/Scripts/UI/SetupUI.cs` | Botón de pausa durante el setup, en el mismo sitio y con el mismo icono que el de partida |
| `Assets/Scripts/GameManager.cs` | `_estadoAntesDePausa` y `_reanudandoSetup`: volver de la pausa al setup **no** reinicia el escaneo ni la sesión AR |
| `Assets/Scripts/SetupFase.cs` | `RestaurarUI()`, y `Update()` se calla si no estamos en Setup |
| `Assets/Scripts/UI/TiendaUI.cs`, `NivelesUI.cs` | `touchScrollBehavior = Elastic` |

**Tres trampas de esta tanda, las tres del mismo tipo: cosas que UI Toolkit no hace como uno espera.**

1. **`Update()` corre con `timeScale = 0`.** Sin un corte explícito, el teléfono seguía moviendo la plataforma mientras el jugador miraba la pantalla de pausa.
2. **Las capas se apilan por orden de creación.** La tienda se abre *desde* la pausa y *desde* el resultado; si se había creado antes que ellas, quedaba por debajo y se veía a medias. Resuelto con `BringToFront()` al abrir cada pantalla modal.
3. **El `ScrollView` viene en `Unrestricted`**, que es justo el V27 que reportó el usuario: la lista se queda donde la suelta el dedo. No era un fallo de la tienda, era el valor por defecto.

**Sobre V25, la barra de arriba.** Estaba a medias a propósito: esa barra (`PlayerHeaderUI`, de uGUI) **solo salía en la pausa**, así que al rehacer la pausa desaparece sola. Lo que queda de V25 es el menú principal, que sigue siendo el original y es el arreglo 4.

**Verificación.** `tree-sitter`: 34 archivos, 9.686 líneas, 0 errores. Clases cruzadas contra el USS, llaves equilibradas. **Sin compilar.**

**Hallazgo menor anotado de paso:** `hud__proximo-textos` se usa en `HudUI` y no existe en el tema. No rompe nada —una clase sin estilo simplemente no pinta— pero conviene mirarlo cuando se toque el panel NEXT.

### 2027-01-02 — Arreglo 2: el botón Anchor y la guía del setup

Segundo de la cola. Se eligió antes que la pantalla de pausa porque **de la pausa se sale, pero el botón Anchor es la puerta para empezar a jugar**: si no se encuentra, no se juega.

**Por qué fallaba V19.** No fallaba el código: el botón es un `GameObject` de uGUI asignado en el Inspector (`SetupFase.botonAnclar`) y el código solo lo encendía y lo apagaba. Pequeño, rojo y en una esquina, en el único momento de la partida en que el jugador todavía no sabe qué hacer. Estaba anotado como V8 desde septiembre y nunca se tocó.

**Por qué fallaba V20, que resultó ser un fallo de verdad.** `GuiaTresPasos()` solo se lanzaba `if (LevelManager.NivelSeleccionado == 0)`, es decir **solo en el nivel 1**. En todos los demás, el último mensaje que se escribía era "Surface found! Hold steady..." y ahí se quedaba hasta anclar — pidiéndole al jugador que esperase quieto justo cuando lo que tocaba era mover el teléfono y pulsar. El video es del nivel 9, así que salía.

**Qué se hizo.**

| Archivo | Qué |
|---|---|
| `Assets/Scripts/UI/SetupUI.cs` | Nuevo. Botón de anclar ancho, dorado (el color de acción principal), abajo y en el centro, con un latido suave; y el mensaje guía en una píldora de vidrio, que se lee sobre pared blanca y sobre alfombra oscura |
| `Assets/Scripts/SetupFase.cs` | `GuiaTresPasos()` → `GuiaColocacion()`, **que corre en todos los niveles**. Los dos pasos que enseñan los gestos siguen saliendo solo la primera vez |
| `Assets/Resources/UI/Tema.uss` | Bloque `FASE DE COLOCACIÓN` |

**La trampa que casi se cuela, y que hay que recordar para las demás pantallas.** `SetupFase` mueve la plataforma con el toque, y se protegía de los botones preguntándole al `EventSystem` de uGUI. **El `EventSystem` no ve la capa de UI Toolkit.** Al mover el botón allí, el mismo dedo que pulsa ANCHOR habría arrastrado la plataforma a los pies del jugador. Por eso `SetupUI.TocaAnclar()` existe: traduce el rectángulo del botón a coordenadas de pantalla con la misma cuenta que `CapaUI.PuntoPantalla`, y le suma 40 px de margen porque el dedo tapa el botón. **Cualquier botón que se migre a UI Toolkit en una pantalla donde el toque también juega necesita lo mismo.**

Segundo detalle, del mismo estilo: `Ocultar()` apaga la píldora y el botón **por separado**, no solo la capa. Apagando solo la capa, el siguiente mensaje guía la volvería a encender y con ella reaparecería el botón antes de que existiera plataforma.

**Verificación.** Sintaxis con `tree-sitter` (33 archivos, 9.445 líneas, 0 errores), las clases del C# cruzadas contra el USS, llaves del USS equilibradas, y la cuenta de `TocaAnclar` contrastada línea a línea contra `CapaUI.PuntoPantalla`, que ya estaba probada. **Sin compilar: aquí no hay Unity.**

**Hallazgo suelto:** falta `Assets/Scripts/UI/ResultadoUI.cs.meta` en el repositorio. Tiene que salir del Mac, no de aquí: Unity ya le generó un GUID allí y crear otro distinto desde la nube rompería las referencias. Anotado en *Pendiente — Trabajo en el Editor*.

### 2027-01-01 — Arreglo 1 de la lista de fallos: la selección de nivel

**Orden de trabajo acordado hoy:** se arregla de lo más grave a lo más leve, y no se pasa al siguiente hasta terminar el anterior. Primero lo que deja al jugador sin jugar o le hace irse; la apariencia, al final. El encargado de que ese orden se respete es Claude, no el usuario.

Con eso, el primero de la lista es **V13**, la lista de niveles: era ilegible y se elegía nivel a ciegas.

**Por qué fallaba, ya con el código delante.** El prefab del botón medía 90 de alto y `LevelManager` le forzaba 150 con un `LayoutElement` al crearlo. La caja crecía, pero los textos de dentro tenían anclas fijas al tamaño original y se quedaban donde estaban: de ahí que los nombres se dibujaran fuera. La etiqueta iba pegada al nombre en el mismo `TextMeshProUGUI`, así que al no caber se partía a media palabra (`[EFFICIEN CY]`). Y las estrellas eran cuadrados grises porque en el prefab faltaban los sprites por asignar en el Inspector.

**Qué se hizo.** Reescrita en UI Toolkit, como la tienda y la pantalla de resultado:

| Archivo | Qué |
|---|---|
| `Assets/Scripts/UI/NivelesUI.cs` | Nuevo. La pantalla entera. Cada fila se mide por su contenido: no hay alto fijo que se pueda desincronizar del texto |
| `Assets/Scripts/UI/Iconos.cs` | Añadido `Icono.Estrella`, con la misma geometría que la pantalla de resultado |
| `Assets/Resources/UI/Tema.uss` | Bloque `SELECCIÓN DE NIVEL`, 20 clases, todas con los colores del tema |
| `Assets/Scripts/LevelManager.cs` | `MostrarSeleccionNivel()` ahora solo oculta el panel viejo y llama a `NivelesUI.Abrir()`. Borrados `AsegurarScroll()` y el montaje del `ScrollRect`, que ya no se usan |

Además de arreglar lo roto, la pantalla nueva enseña cosas que la vieja no: **las estrellas ganadas de cada nivel** (ya se guardaban en `PlayerData.estrellasNivel` y no se veían en ningún sitio), el **saldo de monedas, gemas y vidas** en la cabecera (el menú principal sigue sin enseñarlo, V5), y una línea con **cubos, tiempo, máximo y si hay snap** para no depender de la frase larga.

**Dos decisiones de implementación, por si hay que volver sobre ellas.** La etiqueta especial va en su propia píldora con `flex-shrink: 0`, que es lo que impide que se vuelva a partir. Y la estrella vacía se apaga bajando la **opacidad del elemento**, no su color, porque `Iconos.Dibujar()` fuerza alfa 1 a propósito.

**Lo que NO se tocó, y es intencionado.** Los campos `panelSeleccionNivel`, `contenedorBotones` y `prefabBotonNivel` siguen declarados en `LevelManager`: la escena los tiene asignados y quitarlos dejaría referencias rotas en el Inspector. `BotonNivelUI.cs` también se queda, porque el prefab lo lleva como componente.

**Verificación.** Sintaxis comprobada con el hook y con `tree-sitter` (32 archivos, 9.262 líneas, 0 errores), las 21 clases del C# cruzadas contra el USS (ninguna sin estilo), las llaves del USS equilibradas, y las APIs usadas comprobadas una a una contra su archivo (`CapaUI.NuevaCapa`, `Iconos.Crear`, `HudUI.Color*`, `EconomiaManager.Monedas/Gemas/Vidas`, `SaveSystem.Cargar`, `LevelManager.CUBO`). **Sigue sin compilar: aquí no hay Unity.** Queda por ver en el Editor.

**De paso se cerraron dos fallos sin escribir una línea de código.** El usuario dijo que el APK lo compiló en la última sesión en el Mac, de finales de diciembre, lo que convertía V12 en un bug real. En vez de fiarse, se volvió al video: el fotograma del segundo 117, a resolución nativa, dice **13 CUBES / goal 4.5 m** (solo el nivel 9 tiene 13 cubos en los 40 niveles) y el aviso entero **"First clear · New record +2"**. Como `CalcularGemas()` no puede pagar eso en el nivel 9, **el APK es anterior al corte del 11 de octubre**, se compilara cuando se compilara. V12 se cierra recompilando.

Y el mismo recorte tumbó **V18**: el aviso **cabe entero**, con unos 30 px de margen hasta el borde. Lo que engañó fue la animación de salida, que lo deja medio transparente. Fallo mío al leer el fotograma, no de la app.

Hallazgo nuevo del mismo recorte, **V23**: el icono de las notificaciones es un cuadrado de color liso, no la moneda ni la gema dibujadas. Es apariencia, así que va al final de la cola.

### 2026-12-29 (revisado el 2027-01-01) — Dos videos en el teléfono: primera vez

Dos grabaciones reales del teléfono, 3:30 y 4:35, 1080×2340. **Son las primeras del dispositivo**: todas las anteriores eran del Editor con XR Simulation. Revisadas a 1 fotograma cada 4 s, con segunda pasada a 1 fps en el tramo del final de partida.

**Lo primero y más importante: la app no se cayó, no se colgó y se completó un nivel entero.** No hay ningún fallo fatal en estos ocho minutos. Eso cierra una duda que llevaba abierta desde septiembre con cinco sesiones de código sin compilar encima.

**Confirmado funcionando** (hasta ahora solo estaba "confirmado en código"):

- Detección de planos y anclaje en alfombra y en mesa
- HUD translúcido, con `--` en los niveles sin tiempo y barra de progreso que **se pone verde** al llegar a la meta
- Panel NEXT con nombre y efecto del cubo
- Botón de bajar plataforma con su anillo de enfriamiento, y aparece solo cuando toca
- Los 4 segundos de gracia del último cubo, con el reloj en rojo
- **Pantalla de resultado, la pieza mejor acabada**: una estrella rellena y dos de contorno con "Bronze" (el bug V1 está arreglado), altura **y** meta, recompensa en su propia fila, y NEXT LEVEL como botón principal
- La meta se multiplica por la escala de la plataforma: `goal 4.5 m` con `CUBO = 0.15` y 10 cubos sale de una plataforma escalada ×3

**Fallos encontrados, de más grave a más leve:**

| # | Qué se ve | Dónde mirar |
|---|---|---|
| V12 | ❌ **No es un fallo.** Las gemas del nivel 9 pagaron "First clear", que el corte del nivel 6 debía impedir. **Demostrado el 2027-01-01 que el APK es anterior al corte** y que el código de hoy no puede pagar eso — ver abajo. Se cierra recompilando, no tocando código | — |
| V13 | ✅✅ **Confirmado en el teléfono el 2027-01-01.** La lista de niveles era ilegible. Los nombres se dibujan **fuera** de sus cajas, el texto se parte a media palabra (`[EFFICIEN CY]`), las estrellas son cuadrados grises y los colores no son los del juego. Se elige nivel a ciegas. **Reescrita en UI Toolkit el 2027-01-01** (`NivelesUI.cs`) — sin compilar | `NivelesUI.cs` |
| V14 | **Las tres pantallas viejas tapan la cámara por completo** con azul liso: menú principal, selección de nivel y **pausa**. En un juego AR, pausar muestra una pared azul | las 3 pantallas uGUI |
| V15 | **La app no tiene ícono**: en el escritorio del teléfono sale el logo por defecto de Unity, igual que la otra app de Unity instalada | `m_BuildTargetIcons: []` |
| V16 | **Marca de agua "Development Build"** en todos los fotogramas | ajustes de build |
| V17 | **El juego es mudo, confirmado por la pista de audio de la grabación: −91 dB de media y de máximo**, silencio digital. Ya no es "cero `AudioSource` en el código", es que no suena nada en el teléfono | tarea de código 1 |
| V18 | ❌ **Mal visto, no es un fallo.** Se anotó que la notificación "First clear · New record" se salía por el borde derecho. Recortado el fotograma a resolución nativa el 2027-01-01, **el aviso cabe entero** y le sobran unos 30 px hasta el borde. Lo que engañó fue la animación de salida, que lo deja medio transparente | — |
| V33 | 🔴 **El cambio de gemas por monedas rompe la economía entera.** `GEMAS_POR_CAMBIO_MONEDAS = 1` y `MONEDAS_POR_GEMA = 100`: el recurso escaso se convierte en el abundante, así que las gemas no son premium, son monedas con más pasos. Mientras exista, nada de lo que se venda con gemas se comprará. **Es el punto 1 del plan** | `EconomiaManager` |
| V34 | 🔴 **Los doce tipos de cubo salen desde el nivel 1**, mezclados y sin explicación. `TipoDisponible()` solo limita `Bloqueo`. El jugador ve fuego, lava y hielo en su primera partida, así que no queda nada por descubrir en 40 niveles. **Es el punto 3 del plan** | `GruaController.TipoDisponible()` |
| V35 | 🔴 **El comodín de tiempo da 30 segundos y el nivel 1 dura 20.** Multiplica por 2,5 el tiempo del nivel; en el 8 (45 s) lo sube dos tercios. El rescate también pone `tiempoRestante = 30f`. **Decidido el 2027-01-02: bajarlo a 5–10 segundos**, y revisar el rescate con el mismo criterio | `ComodinesManager:194`, `GameManager:979` |
| V36 | 🔴 **Ganar es más rentable que jugar.** Un nivel da 50 monedas, perder cuesta 1 vida (50 monedas) y las vidas se regeneran solas cada 30 min: **48 gratis al día**. Nunca te quedas sin recursos, así que no hay ninguna decisión que tomar ni motivo para comprar nada. **Es el punto 1 del plan** | `EconomiaManager` |
| V37 | **No hay compras reales.** No existe Unity IAP en el proyecto. Hace falta el paquete, los productos en Play Console, cuenta de pagos verificada y la app publicada al menos en pruebas internas — no se puede probar sin subirla. **Es el punto 6, el último** | — |
| V31 | ✅ **El bonus diario se sumaba sin que se viera.** Encendía el header viejo solo para esa animación, y quedaba flotando sobre el menú con la tipografía antigua; si además era el primer arranque y el jugador no había jugado nunca, `HudUI` no existía todavía y nadie había dicho adónde volaban las monedas. **Corregido el 2027-01-02** | `MenuUI`, `GameManager` |
| V32 | ✅ **El sonido volvía encendido en cada sesión.** Las preferencias solo se aplicaban en el `Start()` del panel de configuración viejo, que ya no se usa. **Corregido el 2027-01-02**: `AjustesUI.AplicarPreferencias()` desde `GameManager.Start()`, con las mismas claves de `PlayerPrefs` para no perder lo que el jugador ya había elegido | `AjustesUI`, `GameManager` |
| V29 | ✅ **Las monedas de la victoria volaban a una esquina vacía.** `AnimadorMonedas` (uGUI) apunta al contador del header, que en la pantalla de resultado está oculto. Se desvió al chip del premio, pero ese es el punto de SALIDA, así que salían y entraban en el mismo sitio. **Corregido el 2027-01-02**: la anima `ResultadoUI` dentro de su propio panel | `ResultadoUI`, `GameManager` |
| V30 | ✅ **El premio del anuncio se animaba por separado y tarde.** Llegaba después de abrir la tarjeta, así que el contador se quedaba quieto y volvía a moverse solo. **Corregido el 2027-01-02**: se suma al premio del nivel y vuela con él, en una sola celebración | `GameManager.CerrarAdYMostrarGameOver()` |
| V27 | ✅ **Las filas de la tienda se arrastraban fuera de su sitio y se quedaban ahí.** El `ScrollView` de UI Toolkit viene en `Unrestricted`: la lista se queda donde la suelta el dedo, aunque sea fuera de sus límites. **Corregido el 2027-01-02** con `touchScrollBehavior = Elastic`, en la tienda y en la lista de niveles | `TiendaUI`, `NivelesUI` |
| V28 | ✅ **No se podía pausar ni salir hasta anclar la plataforma.** Si el teléfono no encontraba superficie, el jugador quedaba atrapado en el setup y la única salida era matar la app. **Corregido el 2027-01-02**: botón de pausa también durante el setup, y volver de la pausa no reinicia el escaneo | `SetupUI`, `GameManager` |
| V24 | ✅ El **botón ANCHOR quedó con forma de óvalo**: 140 px de alto y casi todo el ancho con el radio de píldora. Además dorado, que en este tema significa "esto cuesta dinero", cuando la acción es confirmar y empezar. **Corregido el 2027-01-02**: rectángulo de esquinas suaves y verde | `.setup__anclar` |
| V25 | ✅ **La barra superior y el menú principal desentonaban** con el resto de la interfaz: eran los originales de uGUI, con otros colores, otra tipografía y otros botones. **Corregido del todo el 2027-01-02**: `MenuUI` y `AjustesUI` en UI Toolkit, y `PlayerHeaderUI.Mostrar(true)` ya no se llama desde ningún sitio | `MenuUI`, `AjustesUI` |
| V26 | ✅ **La victoria no se celebraba.** La tarjeta de resultado salía sobre la cámara en vivo, sin apagar ni cámara ni detección de planos, y las monedas y estrellas aparecían ya puestas en vez de viajar a su sitio. **Corregido el 2027-01-02**: fondo opaco, AR apagado, estrellas que caen una a una con destello, y monedas que vuelan a una barra de saldos propia con el contador subiendo | `ResultadoUI`, `GameManager` |
| V23 | El **icono de las notificaciones es un cuadrado de color liso**, no la moneda ni la gema dibujadas. No es un fallo de dibujo: el USS le pone `background-color` y nunca se le mete una figura de `Iconos`. Es el único sitio de la interfaz nueva donde el recurso no se dibuja | `.notificacion__icono` |
| V19 | ✅✅ **Confirmado en el teléfono el 2027-01-01**, aunque con queja de forma — ver V24. El botón Anchor era pequeño, rojo y en una esquina — venía de V8, nunca arreglado, y es la acción principal de toda la fase de setup. **Rehecho el 2027-01-02** en UI Toolkit: ancho, dorado, abajo y en el centro, con latido | `SetupUI.cs` |
| V20 | ✅✅ **Confirmado en el teléfono el 2027-01-01.** "Surface found! Hold steady…" se quedaba en pantalla. Causa encontrada el 2027-01-02: la guía de colocación solo corría en el nivel 1, así que en todos los demás ese era el último mensaje y se quedaba hasta anclar | `SetupFase.GuiaColocacion()` |
| V21 | El panel NEXT anuncia un cubo (**"Lead Block"**) cuando ya se usaron los 13 de 13 y no queda ninguno | `ProximoCuboIndicador` |
| V22 | La plataforma es un **plano gris opaco** que tapa el suelo real; con la escala ×3 del primer video cubre media habitación | material de la plataforma |

**Sobre V12, que es el que parecía peor.** El nivel es sin duda el 9: `cubosMaximos = 13` (el HUD decía "13 of 13 cubes"), `tiempoLimite = 0` (el reloj marcaba `--`) y `metaAltura = 10 × CUBO`. En el índice 8, `pagaProgreso` es falso y "First clear" no debería aparecer.

**Resuelto el 2027-01-01, y no es un fallo del código.** El usuario dijo que había compilado el APK en la última sesión en el Mac, de finales de diciembre, lo que habría convertido esto en un bug real. Así que se volvió al video en vez de fiarse de ninguna de las dos memorias.

Lo que hay en el segundo 117 del primer video, recortado a resolución nativa, no deja lugar a dudas:

- La tarjeta de resultado dice **13 CUBES** y **goal 4.5 m**. `cubosMaximos = 13` aparece **una sola vez** en los 40 niveles, en el 9. Es el nivel 9, sin discusión.
- El aviso se lee entero: **"First clear · New record +2"**.

Y el código de `CalcularGemas()` **no puede producir eso**: con `nivel = 8`, `pagaProgreso` es falso y bloquea a la vez First clear y las 3 estrellas; `(8 + 1) % 5` no es 0, así que tampoco hay fin de bloque. Lo máximo que puede pagar el nivel 9 hoy es **una** gema, la de New record.

Conclusión: **el APK del teléfono es anterior al 11 de octubre**, se compilara cuando se compilara; lo más probable es que el Mac tuviera el repositorio atrasado al construirlo. **No hay nada que arreglar en el código.** Lo que toca es recompilar desde `main` al día y volver a jugar un nivel 7 o superior para confirmarlo.

**Confirmado por git el 2027-01-01, sin margen de duda.** Al hacer por fin el `git pull` en el Mac, la salida fue `Updating 2f12ac2..5518f00`: **el repositorio local estaba en `2f12ac2`, el commit del 30 de septiembre.** El pull se trajo entre otras cosas `EconomiaManager.cs` y `GameManager.cs`, es decir, el corte de gemas **no estaba en esa máquina**. El APK se compiló desde ahí, y por eso pagó "First clear" en el nivel 9.

Dicho de otro modo: el Mac llevaba **tres meses de retraso** sobre `main`. Todo lo que se vio en los dos videos corresponde al estado del proyecto del 30 de septiembre, no al de hoy. Varios de los fallos V12–V23 podrían estar ya arreglados en `main` sin que lo sepamos; el siguiente video tendrá que grabarse con un APK compilado después de este pull.

**Lección de método:** la fecha que recuerda una persona no gana a lo que se ve en el fotograma. Cuando las dos cosas no cuadran, se vuelve al video — y se mira en qué commit está la máquina que compiló.

### 2026-12-30 (tarde) — Creados `CLAUDE.md`, los dos agentes y el hook de sintaxis

Hechas las tres piezas acordadas, y el hook después: `CLAUDE.md`, `.claude/agents/revisor-video.md`, `.claude/agents/auditor-bitacora.md` y `.claude/hooks/check-cs.py` con su `.claude/settings.json`. Detalle en *Agentes y automatización*.

**El hook no usa `tree-sitter` al final.** Se probó y funciona, pero obliga a instalar dependencias de Node en cada máquina y en cada contenedor nuevo, y un hook que no arranca no sirve de nada. En su lugar, un script de Python sin dependencias que comprueba el equilibrio de llaves, paréntesis y comillas saltándose comentarios y cadenas. Probado: los 35 archivos `.cs` del proyecto pasan, y detecta llave sin cerrar, comilla sin cerrar y archivo truncado. No da falso positivo con una llave dentro de un comentario. Sigue sin ver tipos ni APIs de Unity.

**El auditor encontró cinco desfases reales en su primera ejecución**, y el más instructivo es que **lo causó un commit propio**: `f1a31f9` (el corte de gemas del 2026-10-11) tocó `GameManager.cs` sin actualizar las referencias de la bitácora, y desplazó cuatro de ellas entre 37 y 376 líneas. Corregidas todas:

| Hallazgo | Decía | Dice ahora |
|---|---|---|
| 3 — las vidas no bloquean nada | `:919,927-936` y `GastarVida()` en `IniciarPartida():321` | `:226,1287,1295`, y `GastarVida()` en `MostrarGameOver():1024` |
| 12 — métodos `DEBUG_` | `:997-1054` | `:1369-1431` |
| 14 — bonus diario | `:166` | `:203` y `EntregarBonusDiario():676` |
| N3 — oclusión desactivada en runtime | `:144-148` | `:175-179` |

**El del hallazgo 3 no era solo un número: era contenido falso.** Decía que la vida se cobra en `IniciarPartida()`, que es el comportamiento anterior al 2026-09-27. La decisión de cobrarla al perder está en *Decisiones permanentes* desde entonces, pero esta fila seguía describiendo lo viejo. Dos partes de la bitácora se contradecían.

**Y un desfase de ruta, repetido en seis filas.** `ARAdBreak.cs` y `LayeredAds.cs` no están en `Assets/Scripts` sino en `Packages/ARAdSystem/Scripts/`. Importa porque la tarea de código 1 se apoya justo en esa distinción —"cero `AudioSource` en `Assets/Scripts`"— y sin la ruta se lee como si el sistema de anuncios fuera código del juego. De paso: no es un `AudioSource`, son cinco, más un `AudioClip` en `ARAdConfig.cs:81`. La conclusión no cambia; la cifra sí.

Verifiqué a mano las correcciones antes de escribirlas, no me fié del informe.

### 2026-12-30 — Qué pueden hacer los agentes aquí, y qué no

Sin cambios de código. El usuario preguntó si puede crear agentes que prueben la app y que propongan mejoras, y si hacen falta skills o repositorios. Resultado completo arriba, en *Agentes y automatización — qué es viable*. Tres cosas que vale la pena no volver a averiguar:

- **Ningún agente de este entorno puede probar la app.** No hay Unity, ni compilador de C#, ni Android SDK, ni `adb`, ni emulador útil para AR. Lo comprobé ejecutando, no suponiendo.
- **Sí se puede comprobar la sintaxis de C# sin `dotnet`**, con `tree-sitter`. Probado contra el proyecto entero: 31 archivos y 9.072 líneas de `Assets/Scripts`, cero errores, en menos de un segundo; y verificado en negativo con un archivo roto a propósito, que sí detecta. No sustituye a compilar: no ve tipos, ni APIs de Unity, ni referencias que falten.
- **`ffmpeg` está disponible**, así que el repaso de videos de juego —el único canal por el que entran los fallos reales de este proyecto— se puede convertir en un procedimiento fijo en vez de hacerlo a mano cada vez.

**Lo que falta y no es un agente:** el repositorio **no tiene `CLAUDE.md`**. Las reglas operativas del proyecto viven dentro de esta bitácora, mezcladas con mil líneas de historia. Sacarlas a un `CLAUDE.md` corto es, de todo lo que se habló hoy, lo que más devuelve por el trabajo que cuesta.

**Y una recomendación en contra de lo que se pidió:** un agente que proponga mejoras alimentaría el montón que ya frena el proyecto —6 decisiones abiertas, 11 funciones por diseñar, 9 ideas de cubos, 4 comodines sin aprobar—. El cuello de botella es decidir y ejecutar, no imaginar.

### 2026-12-29 — Keystore creada, Pages vivo, autopromoción decidida

**Dos bloqueantes caídos, confirmados con captura del usuario.**

- **La keystore existe.** Alias `arcubetower`, fuera de la carpeta del proyecto, en una carpeta propia del Mac. Falta el respaldo, que es la mitad que de verdad importa; la guía ahora lleva los pasos concretos para hacerlo en Mac sin instalar nada (imagen de disco cifrada con Utilidades de Disco) y la advertencia de que Bitwarden gratis no admite adjuntos.
- **GitHub Pages está vivo.** La landing responde en https://jic51.github.io/AR-CUBE-TOWER/ con Privacy y Terms en el menú. Esto resuelve media parte del hallazgo 4, el único que bloqueaba el lanzamiento: la URL de política de privacidad que Play exige ya existe. Queda el formulario Data Safety.

**D10 cerrada: autopromoción.** Se lanza con anuncios del propio juego y la recompensa intacta.

**Corrección a lo que anoté el 27.** Llamé "marca inventada" a `WWW.DENTACCEPT.COM` y no lo es: DentAccept es otro proyecto del usuario (`jic51/dentaccept-mvp`). El anuncio de prueba ya era promoción cruzada entre sus proyectos sin que estuviera dicho en ninguna parte. Es la prueba de que la autopromoción encaja: no hay que inventar nada, hay que producirlo bien.

**N9 — el sistema de anuncios ya soportaba video.** El usuario pidió "empezar a buscar cómo poner un video, porque ahora solo son estrellas". No hay que buscar nada: `ARAdConfig` tiene `TipoContenidoAd.Video` y `ARAdBreak.SpawnVideo()` monta un `VideoPlayer` sobre `RenderTexture` desde que se escribió el paquete. Lo que se ve son estrellas porque `TestAdConfig.asset` está en `tipoContenido: 0` (Imagen).

Pero ese camino **no se ha ejecutado nunca**, y al leerlo aparecen seis defectos (detalle en N9). Dos son de calidad —sin audio, resolución atada al tamaño en metros—, dos son visibles al instante —aspecto estirado si el video es vertical, medio segundo de textura sucia por llamar a `Play()` sin `Prepare()`—, uno es una fuga de memoria de GPU, y el sexto es de arquitectura: solo acepta `VideoClip`, un asset dentro del APK.

**Ese sexto importa más de lo que parece.** Para la autopromoción da igual: el video es nuestro y puede viajar dentro de la app. Pero significa que **el video de cada anunciante tendría que ir dentro del APK**, es decir, una actualización en Play por campaña. Un sistema de anuncios no funciona así. Cuando haya anunciantes de verdad hará falta `VideoPlayer.url` apuntando a un CDN, con el `VideoClip` como respaldo local. Conviene dejar el campo preparado ahora, aunque no se use.

**Plan propuesto para el camino de video** (sin escribir aún, esperando la decisión):

| # | Cambio | Dónde |
|---|---|---|
| 1 | `Prepare()` + esperar `prepareCompleted` antes de mostrar el quad | `SpawnVideo` |
| 2 | Resolución de la `RenderTexture` desde `videoClip.width/height`, con tope de 1280×720 | `SpawnVideo` |
| 3 | Aspecto del quad desde el video, no desde `tamanoQuad` | `SpawnVideo` |
| 4 | Audio por `VideoAudioOutputMode.AudioSource` con `spatialBlend = 1`, respetando `volumenAudio` | `SpawnVideo` |
| 5 | Liberar la `RenderTexture` y parar el `VideoPlayer` al cerrar el break | `OnDestroy` |
| 6 | Campo `urlVideo` en `ARAdConfig`, con `VideoClip` como respaldo | `ARAdConfig` + `SpawnVideo` |
| 7 | Guarda por si `videoClip` y `urlVideo` vienen vacíos, como ya hace `prefab3D` | `SpawnVideo` |

**Sobre "el otro repo y sesión llamado review AR Cube Tower Game".** No existe. Comprobado contra la cuenta: el usuario tiene 21 repositorios y **solo uno es de este juego**, `jic51/AR-CUBE-TOWER`, cuyo último push es el de esta bitácora. No hay versión paralela ni trabajo que reconciliar. Lo más parecido en las sesiones son dos de abril de 2026, *Project review and improvement analysis* y *Fix critical bugs and stabilize AR anchoring system*, **las dos archivadas y las dos anteriores al repositorio**, que nace el 2026-09-19. Lo que se hizo en ellas ya está dentro del código actual; no hay nada que traer. Esta sesión es la que va adelante, y por bastante.

De paso, un dato útil que salió de mirar la cuenta: existe un repositorio **`jic51/LAYERED`** (privado, con push el 2026-12-26) que comparte nombre con el sistema de anuncios de este juego (`com.layered.aradsystem`, `LayeredAds.cs`). Aquí el paquete vive dentro de `Packages/ARAdSystem/`, copiado, no referenciado. **Si ese repositorio es el origen del SDK, conviene saber cuál de las dos copias manda antes de tocar `ARAdBreak.cs`**, o los arreglos de N9 se harán en la copia equivocada. Pendiente de confirmar con el usuario.

**Pendiente de esta sesión:** el usuario va a pasar un video jugando para revisar todo lo que no funciona bien y proponer arreglos. Es la vía que mejor ha funcionado en este proyecto —los arreglos del 27, 28 y 30 de septiembre salieron de ahí— y además es la única forma de empezar a cerrar las pruebas P1–P8 y de saber si los 40 niveles son jugables más allá del sexto.

### 2026-12-27 — Recuento del MVP y dos hallazgos

Sin cambios de código. El usuario pidió saber **cuánto falta para el MVP completo, contando la landing y la app**. El resultado está arriba, en *MVP — qué falta para publicar*: entre 8 y 12 sesiones, mandadas por las pruebas en dispositivo.

**Dos hallazgos nuevos, los dos de medir en vez de suponer.**

**N7 — el problema de las licencias de imágenes era mucho más pequeño.** La tarea 6 llevaba desde el 2026-09-22 anotada como "sustituir dentro del rediseño visual", es decir, atada a lo más caro que queda por hacer. Medido por GUID —no por nombre de archivo, que en Unity no prueba nada porque las escenas referencian por GUID—, resulta que **5 de los 7 archivos sospechosos no los usa nadie**: se borran y ya. De los dos restantes, uno es el retículo y el otro se va solo cuando salga el anuncio de prueba de la escena. Las 20 de `ICONS/` sí están en uso, pero sirven a las tres pantallas que siguen en uGUI, y esas pantallas ya iban a migrarse a UI Toolkit, donde los iconos se dibujan con `Painter2D`. La tarea deja de depender del rediseño completo.

**N8 — no hay anunciante, y eso no estaba escrito en ninguna parte.** El sistema de anuncios AR está construido, probado en vídeo y es de lo mejor del proyecto. Pero sirve un único anuncio de prueba, de una marca inventada, con `DEMO_KEY`. Lo que lo convierte en bloqueante y no en pendiente: las recompensas por anuncio y **el rescate tras perder** son piezas centrales del juego, no un extra que se pueda apagar mientras se consigue un anunciante. Hay tres salidas (anunciante real, red de terceros, o autopromoción) y ninguna está decidida.

**Verificado de paso:** `m_BuildTargetIcons: []` — la app no tiene ícono de ningún tipo. Y a la lista de la ficha de Play le faltaban el gráfico destacado de 1024×500 y las descripciones, que son obligatorios.

**No se pudo verificar desde aquí si GitHub Pages está activo:** la red de esta sesión no permite llegar a `jic51.github.io` ni a esa ruta de la API de GitHub. Se comprueba en un segundo abriendo https://jic51.github.io/AR-CUBE-TOWER/ en el navegador.

### 2026-11-25 — Guía de la keystore, y un agujero en el `.gitignore`

Sin cambios de código de juego. El proyecto estaba parado desde el 2026-10-11: cero commits nuevos.

**Hallazgo, encontrado antes de escribir la guía: el `.gitignore` no excluía las keystores.** Si la keystore se hubiera creado dentro de la carpeta del proyecto —que es lo que Unity propone por defecto— el primer `git add -A` la habría subido a GitHub. La llave de firma del juego, pública. Corregido: ahora se ignoran `*.keystore`, `*.jks`, `*.p12`, `*.pepk` y `keystore.properties`.

Esa red de seguridad no sustituye a guardarla fuera del proyecto, que es lo que la guía recomienda: si la carpeta se borra —y en septiembre estuvo a punto—, la keystore se va con ella.

**Comprobado de paso:** `ProjectSettings.asset` tiene hoy `AndroidKeystoreName` y `AndroidKeyaliasName` vacíos, y **no** tiene `AndroidKeystorePass` ni `AndroidKeyaliasPass`. Unity 6 no serializa ahí las contraseñas, así que configurar la firma no las filtra al repositorio. La guía incluye la comprobación para hacerla una vez, porque ese archivo sí se sube.

**Dos cosas que la guía resuelve y no son obvias**

- **No hace falta la consola.** Unity trae un creador de keystore en `Player Settings → Publishing Settings`. Nada de `keytool`.
- **Trabajar en dos computadoras rompe la ruta.** Unity guarda en `ProjectSettings.asset` la ruta absoluta de la keystore, y ese archivo va a Git. En la segunda máquina esa ruta no existe y la compilación falla. No se arregla en Git: se copia la keystore y se vuelve a seleccionar allí.

Pendiente: ejecutar los pasos en Unity y hacer el respaldo.

**Segundo caso del `Everything up-to-date` engañoso.** El push de esta sesión imprimió ese mensaje con éxito aparente, y `git ls-remote` reveló que el remoto seguía en el commit anterior. La causa no fue la de 2026-09-19 (un archivo demasiado grande): **el contenedor se había reiniciado y arrancó en la rama `claude/admiring-bohr-b3kxbc`**, así que el commit fue a parar allí y `git push origin main` empujaba una rama `main` que efectivamente no tenía nada nuevo. Git no mentía; respondía sobre otra rama.

Resuelto con `git checkout main` y `git merge --ff-only`. Refuerza la regla de 2026-09-19 con un matiz: la verificación válida no es solo `git ls-remote`, es **comparar `git ls-remote` contra `git rev-parse HEAD` y mirar en qué rama se está**. Dos commits iguales no bastan si la rama es otra.

### 2026-10-11 — Corte de gemas implementado

**El corte de gemas ya está en el código.** `NIVEL_FIN_GEMAS_PROGRESO = 6` en `EconomiaManager`, y una guarda `pagaProgreso` en `GameManager.CalcularGemas()` que apaga "primera vez" y "3 estrellas" a partir del nivel 7. El fin de bloque se deja fuera de la guarda a propósito. De 96 gemas a 28.

Un detalle que podía salir mal: `LevelManager.NivelSeleccionado` **cuenta desde 0**, así que el nivel 6 del jugador es el índice 5. Se usa `nivel + 1 <= 6`, el mismo patrón que ya empleaba `GruaController` para el nivel mínimo del Lock. Confundirlo habría desplazado el corte un nivel sin que nadie lo notara.

**El modo sin fin queda especificado al completo** (una vida por partida · derrota a los 3 cubos caídos · marca personal, sin tabla global · desbloqueo al superar el nivel 20) **pero sin una línea de código escrita.**

Sin compilar en Unity ni probar.

### 2026-10-10 — Puesta al día tras diez días de pausa

Revisión de estado, sin cambios de código. Último trabajo: 30 de septiembre.

**Sincronización.** 34 commits nuevos desde la última revisión del 2026-09-21, todos hechos desde el Mac. Nada divergente.

**Desfases encontrados entre la bitácora y el código.** El commit `2f12ac2` fue el único de los cuatro del 30 de septiembre que no actualizó la bitácora, y dejó dos entradas obsoletas, ya corregidas:

- La pantalla de resultado **ya está migrada a UI Toolkit**. La bitácora seguía contándola entre las que faltaban: son tres, no cuatro.
- La tarea de Editor de asignar tres sprites de estrella **ya no aplica**: se dibujan con `Painter2D`.

**Lo que de verdad frena el proyecto ahora no es código, son nueve decisiones sin tomar** — repartidas por cinco secciones de esta bitácora, todas esperando al usuario. Ver *Decisiones abiertas* más abajo.

### 2026-09-30 (Mac) — Dos vídeos: el Lock flotante, los combos y los avisos

**El Lock se quedaba flotando.** En el primer vídeo, un trozo de torre suspendido en el aire con un hueco enorme hasta la plataforma; el cubo de abajo del trozo era el Lock. Error de concepto mío: lo dejé quieto en coordenadas del mundo, y cuando la plataforma baja, la torre la sigue y él no. Ahora guarda su desplazamiento respecto a la **plataforma** y la sigue cada fotograma, la mueva el pozo, el botón o la corrección del ancla AR. Y si se queda sin nada debajo (cinco rayos hacia abajo, uno por esquina y otro al centro) se desancla y cae. Confirmado arreglado en el segundo vídeo.

**Los combos mentían.** El jugador veía "x3" con la torre en escalera. Dos causas:
- Se medía en el **instante del choque**: un cubo podía tocar centrado, sumar la racha y deslizarse después hasta quedar medio colgando. Ahora se mide 0,45 s más tarde, ya asentado, contra el soporte real.
- El umbral era 0,12, que en un cubo de 15 cm son casi 2 cm **por piso**, y el error se acumula: diez cubos "buenos" seguidos dan una escalera perfectamente visible. Baja a 0,07, y la racha se rompe a partir de 0,22 en vez de 0,40.

**Los avisos salen del área de juego.** "Well placed!", "Aligned x3", "GOAL REACHED" y "LOCKED!" eran texto suelto en medio de la pantalla, encima de la torre: tapaban justo lo que hay que mirar para apuntar, se cruzaban con los contadores y, al ser blanco sobre la cámara, desaparecían sobre una mesa clara. Pasan a una línea dentro de la cabecera del HUD. Fuera de partida caen en las notificaciones de la derecha en vez de perderse.

**Y se quita el cartel del tipo de cubo.** "Fire Block" en medio de la pantalla sobraba: el panel NEXT ya lleva el nombre y lo que hace, permanente y sin estorbar.

**El icono de gema se leía como un corazón** a 22 px en los chips y los botones de la tienda — y el corazón es el otro icono rosa. Tapa más ancha y plana, punta más marcada y tres tonos de faceta: a esa escala lo que distingue es el contorno, no el detalle.

**Pendiente de este día:** el usuario pide rehacer el menú principal, el de pausa y el de niveles. Con la pantalla de resultado son las cuatro que siguen en uGUI.

**Cerrado el mismo día, sin anotar entonces** (commit `2f12ac2`, detectado al revisar el 2026-10-10): **la pantalla de resultado ya está en UI Toolkit** (`Assets/Scripts/UI/ResultadoUI.cs`). Era la última pantalla grande de la interfaz vieja y la que más se ve.

Tres cosas de fondo, además del aspecto:

- **Las estrellas mentían.** Se pintaban las tres siempre y solo cambiaban de color, así que un "Bronze" enseñaba tres estrellas. Ahora se dibujan con `Painter2D` —las ganadas rellenas, las que faltan solo con el contorno— y de paso dejan de depender de que alguien asigne tres sprites en el Inspector, lo que cierra una tarea de Editor pendiente.
- **Las monedas ganadas volaban al contador del header**, que en esta pantalla está oculto, y cruzaban por encima del botón RETRY tapándole el texto. Ahora la recompensa tiene su propia fila y es ahí donde aterrizan.
- **El botón principal pasa a ser el que el jugador quiere pulsar:** seguir si ganó, reintentar si perdió. RETRY era el naranja grande incluso después de completar el nivel.

**Quedan tres pantallas en uGUI:** menú principal, pausa y selección de niveles.

### 2026-09-28 (Mac) — Comodines usables, botón de bajar y el anuncio

**Bug grave: los comodines no se podían usar.** El usuario los tocaba y en vez de activarse **se soltaba el cubo**: perdía la jugada y el comodín ni se armaba. Pasaba igual en el teléfono, no era cosa del Editor. Causa: el panel viejo de comodines es uGUI y quedaba por debajo del HUD nuevo; el riel que añadí ayer al HUD era decorativo (`PickingMode.Ignore`), así que el toque lo atravesaba y llegaba al juego. Arreglo: el riel del HUD **es ahora el panel** — cada casilla es un `Button` de UI Toolkit que activa su comodín, con borde encendido cuando está armado, y el panel viejo queda retirado. Las casillas nunca se deshabilitan, ni con cero unidades: un botón deshabilitado deja pasar el toque y volveríamos al mismo problema; con el inventario vacío se avisa y no se gasta nada.

**El botón de bajar seguía saliendo en el nivel 1.** Mi condición anterior miraba solo la altura de la torre, y el nivel 1 tiene tres cubos: al colocar el tercero aparecía igual, y además **ya lleno**, salido de la nada. Ahora exige dos cosas —meta del nivel de 6 cubos o más **y** torre de 3 o más— y **arranca su enfriamiento al aparecer**, para que se vea cargarse y se entienda qué es.

**El anuncio hacía perder la recompensa.** El botón Skip se habilitaba a los 5 segundos sin decir en ninguna parte que pulsarlo costaba las monedas y la segunda oportunidad. Ahora, cuando saltar no paga nada, la espera es el **anuncio entero** y la cuenta dice *"Reward in Ns"* en vez de *"Skip in Ns"*: el anuncio se termina solo y paga, y el botón queda solo como escape, etiquetado *"Skip — no reward"*.

**Y al terminar, el jugador no sabía volver.** El break lo hace girar en el mundo real; al cerrarse, el juego seguía al instante con la cuenta atrás corriendo mientras él buscaba su torre. Ahora se guarda hacia dónde miraba antes del anuncio y al cerrar aparece *"Back to the game"* con la flecha señalando el camino; el juego no continúa hasta que vuelve a mirar allí, con tope de 8 segundos para que nunca se cuelgue.

**Cubo Lock — aprobado e implementado.** `TipoCubo.Bloqueo`. Cae con masa 45, como el plomo. Si se asienta **sobre otro cubo** y bien apoyado (menos de 0,40 colgando), se ancla: pasa a cinemático, que para la física es peso infinito, así que los cubos que se apilen encima **dejan de cargar la torre de abajo**. Es una base nueva a media altura. Soltado al vacío o sobre la plataforma es solo un cubo pesado — como pidió el usuario.

Dos detalles que no eran obvios:

- Al anclarse deja de sentir la gravedad, así que cuando la plataforma baja el resto de la torre la sigue y él se quedaría **flotando** con media torre encima. Baja a mano el mismo delta, en `AjustarAlturaReferencia`.
- Lo de abajo **no** se congela, a propósito: sigue siendo físico y puede caerse por sí solo. El Lock protege del peso futuro, no perdona lo que ya estaba mal puesto.

Sale desde el nivel 16 (`GruaController.NivelMinimoBloqueo`) con probabilidad 0,06. Sin límite por partida todavía.

**De paso, una trampa evitada:** `InicializarTipos()` descartaba los valores de código en cuanto el Inspector traía un solo tipo, así que el Lock no habría aparecido nunca en la escena ya guardada — es exactamente lo que dejó el juego con seis niveles cuando en el código había cuarenta. Ahora **completa** lo que hay en el Inspector en vez de rendirse.

**Lo que queda:** las otras tres propuestas del usuario (bajada comprable, curva de gemas, grabación) esperan su decisión.

### 2026-09-27 (Mac, noche) — Tienda, iconos y el cambio de las vidas

**Lo que se logró**

1. **Tienda nueva en UI Toolkit** (`Assets/Scripts/UI/TiendaUI.cs`). El saldo de monedas, gemas y vidas siempre visible arriba; cada fila dice cuántos tienes; el botón bloqueado explica el motivo ("need 60", "no room", "full"); filas de cambio de gemas. Los precios salen de las constantes de `EconomiaManager`: el pack de vidas mostraba 50 en la escena y cobraba 120.
2. **Iconos vectoriales** (`Assets/Scripts/UI/Iconos.cs`). Corazones, monedas, gemas, mira, reloj, pesa y escudo dibujados con `Painter2D`. Dibujados y no PNG por las licencias de imágenes, que siguen siendo un hallazgo abierto de la auditoría; además escalan sin perder nitidez y no pesan en el APK.
3. **El próximo cubo vuelve a girar en 3D** (`Assets/Scripts/UI/CuboGiratorio.cs`). Se proyectan los 8 vértices a mano y se pintan las caras visibles con sombreado por normal. No usa el `CuboPreview3D` viejo a propósito: aquel necesitaba cámara extra, RenderTexture, layer reservado y dos luces, caro en AR para un adorno de 86 px.
4. **Riel de comodines en el HUD.** Cuatro casillas con icono y contador bajo los recursos; apagadas al llegar a cero, pero visibles, para que se sepa que el comodín existe.
5. **El botón de bajar la plataforma solo aparece con 3 cubos o más.** El usuario lo vio en el nivel 1 (tres cubos) y preguntó por qué, si la bajada automática empieza en el 6. Eran dos cosas distintas —el botón siempre estuvo disponible— pero con la torre entera en pantalla no sirve de nada.
6. **Vidas al perder, no al jugar** — ver *Decisiones permanentes*. Esto revive el Escudo, que hasta hoy no hacía nada.
7. **`MissingReferenceException` del `ARAnchorManager` al cerrar** (`AnclaTorre.Liberar()`). Unity destruía el manager antes que el ancla y `ARAnchor.OnDisable` se daba de baja contra un objeto muerto. Se suelta ahora al salir, al recargar la escena y antes de crear un ancla nueva. No rompía nada, pero llenaba la consola y tapaba errores de verdad.

**Lo que queda**

- Migrar a UI Toolkit la pantalla de resultado, el menú principal, la selección de niveles y el panel de comodines (el riel del HUD es solo lectura por ahora).
- La pantalla de ajustes sigue sin existir, y la política de privacidad depende de ella.

### 2026-09-27 (Mac, tarde) — Primera capa del rediseño y arreglos de juego

**Bug que costaba dinero al jugador — arreglado**

El usuario perdió una partida usando el Snap Perfecto: lo activó, apuntó al cubo (que apenas se veía porque la plataforma no había bajado), soltó, y el cubo se resbaló. La causa: el código colocaba el cubo **en el punto de la mira**, no en el centro del soporte, mientras la tienda promete "lands dead center". Ahora:

- Se centra en la cara superior del soporte.
- Si no se apunta a una cara de arriba **no se suelta ni se gasta**: avisa y lo deja armado.
- El cubo del snap se agarra aunque sea de hielo y no vuelca.

Regla de diseño que sale de aquí: **un comodín usado tiene que funcionar**. Si el jugador sospecha que gastar es perder, deja de gastar.

**Plataforma**

- Baja sola cada 6 s a partir del nivel 6 (antes había que mirarla y esperar, y ese tiempo salía del reloj).
- **Botón gratis "bajar ahora"** con enfriamiento de 8 s y anillo de carga dibujado con Painter2D. Se descartó la idea del recurso acumulable tipo elixir: en AR las manos están ocupadas apuntando y administrar un recurso más compite con lo único que importa. Y si costara algo, el jugador sentiría que le cobran por ver su propia torre.

**Interfaz nueva (UI Toolkit) — primera capa**

| Pieza | Qué hace |
|---|---|
| `Assets/Resources/UI/Tema.uss` | Fuente única del aspecto: los colores y tipografías de la landing. Cambiar un color ahí lo cambia en toda la interfaz nueva |
| `CapaUI` | Un solo panel compartido por todas las piezas; varios paneles se pelean por los toques |
| `NotificacionesUI` | La franja bajo el header: entra desde la derecha, 4 s, sale. Un color por tipo, encoladas de una en una |
| `BotonBajarUI` | El botón de bajar con su anillo |
| `HudUI` | HUD de partida en vidrio translúcido: reloj, cubos, **barra de progreso hacia la meta** (verde al alcanzarla) y próximo cubo con nombre y efecto |

En partida se apagan el panel azul del HUD viejo y el header viejo. Para no perder la animación de monedas, el animador acepta ahora un destino en coordenadas de pantalla y el HUD publica dónde están sus contadores.

Nada de esto está compilado ni probado.

---

### 2026-09-27 (Mac) — Revisión de 2 videos y maquetas de interfaz

115 fotogramas de dos grabaciones (4:56 y 4:31). **Funciona lo de la fase 1**: la lista de niveles con scroll, el reloj `--` en niveles sin tiempo, el contador `1/13` de cubos limitados, y las monedas con su animación.

**Errores y problemas de comunicación detectados**

| # | Qué se ve | Causa / arreglo |
|---|---|---|
| V1 | El resultado muestra **3 estrellas doradas con la etiqueta "Bronze"**, y en una derrota salieron 2 estrellas con "No rating" | `imagenesEstrellas` tiene **una sola imagen** asignada (el gráfico de las 3 estrellas entero): el código la tiñe de dorado y se encienden las tres. Hay que asignar 3 imágenes separadas o dibujarlas desde código |
| V2 | Nivel 1 perdido con 3 cubos: 0,44 m contra una meta de 0,45 m | La meta es exacta al milímetro y los cubos se asientan con holguras mínimas. Falta una tolerancia (~2 %) o contar cubos en vez de metros |
| V3 | El resultado dice tu altura pero **no cuánto pedía el nivel** | No hay forma de saber si te quedaste cerca o lejos. Añadir meta y barra de progreso |
| V4 | El panel de rescate deja el botón de monedas apagado sin explicar por qué | Decir cuántas monedas faltan; poner primero la opción gratis del anuncio |
| V5 | El menú principal no muestra monedas, gemas ni vidas, ni tiene acceso a ajustes | Por eso el bono diario "aparece de la nada". El título dice "Main Menu" en vez del nombre del juego |
| V6 | Las filas de la lista de niveles están apretadas y el texto es ilegible | Rediseño: fila más alta, estrellas por nivel (ya se guardan) y modos especiales explicados |
| V7 | El pack de vidas sigue mostrando 50 y cuesta 120 | Falta asignar `textoPrecioVidaPack` en el Inspector (tarea de Editor ya listada) |
| V8 | El botón de anclar es pequeño, rojo y está en una esquina | Debe ser la acción principal, grande y abajo; los 3 pasos con el actual marcado |
| V9 | Los comodines son círculos sin nombre ni cantidad | No se entiende qué hace cada uno ni cuántos quedan |
| V10 | **El HUD tapa la cámara con paneles azules opacos** | En un juego AR la interfaz debe dejar ver la cámara: superficies oscuras translúcidas |
| V11 | Tras "Retry" el entorno se ve negro | Ya anotado: propio de XR Simulation al recargar, falta confirmarlo en el teléfono |

**Maquetas de interfaz** — 8 pantallas en un lienzo de diseño: menú principal, selección de nivel, tienda, ajustes con perfil, colocar plataforma, HUD en partida, rescate y resultado. Dirección: fondo sólido oscuro en los menús, superficies translúcidas sobre la cámara durante la partida, tipografías Space Grotesk (títulos) y Outfit (texto), y los colores del juego (ámbar monedas, violeta gemas, rojo vidas, cian acción). Pendiente de aprobación antes de construir nada en Unity.

---

### 2026-09-26 (Mac) — Fase 1: mira, gemas y los 6 cubos V2

Continuación del plan del 2026-09-22. El usuario probó la versión anterior: confirmó que los cubos caen en el filo, que las monedas se suman bien y que **el resize funciona**. Reportó un bug nuevo del pozo.

**Corregido**

| Problema | Causa | Arreglo |
|---|---|---|
| La plataforma bajaba al mirar al suelo fuera de ella | El criterio nuevo del 2026-09-22 solo miraba si la cima quedaba por encima del encuadre; mirando al suelo, eso se cumple siempre | Exige además que algún tramo de la torre esté dentro del encuadre. No se pide ver la base: con torres altas queda fuera justo cuando más falta hace bajar |
| La mira se ponía verde en los laterales | El color dependía solo de si el cubo había llegado a su sitio; el rayo aceptaba cualquier cara | Verde solo si la normal apunta hacia arriba. En un lateral queda roja y deja soltar igual, como se decidió |
| Las gemas aparecían sin avisar | Se sumaban sin animación y el mensaje decía siempre "New Record!" | Animación hacia su contador reutilizando el animador de monedas, y mensaje con el motivo. Salen 1,2 s después de las monedas para que cada una se lea |
| Toda victoria daba 3 estrellas | Bastaba `altura/meta ≥ 1`; las de 1 y 2 solo salían al perder, así que la regla de gemas por 3 estrellas no significaba nada | Meta = ★, 125 % = ★★, 150 % = ★★★. Se guardan las mejores estrellas por nivel |
| El récord se batía agrandando la plataforma | Se medía en metros y los cubos crecen con ella | Se mide en cubos (`mejorAlturaCubos`) |
| Bug latente encontrado de paso | `FlashTexto` guardaba el color "original" en cada llamada: con dos monedas seguidas el contador se quedaba dorado para siempre | Valores originales capturados una sola vez por objeto |

**Gemas — reglas ya en código:** +1 primera vez que se completa un nivel · +1 extra la primera vez con 3 estrellas · +2 al cerrar un bloque de 5 · +1 por récord · +2 cada 7 días seguidos (con racha guardada en `PlayerData.rachaDias`).

**Los 6 cubos V2 ya hacen lo que prometen**

| Cubo | Comportamiento |
|---|---|
| Gelatina | Rebota, frena en seco al cubo que le cae encima, se aplasta y recupera, no se rompe al caer |
| Lava | Masa 22, funde hielo, quema plumas y gelatina, chamusca los normales, onda expansiva |
| Hierba | Material adherente, umbral de vuelco 0,62 en vez de 0,45 |
| Agua | Resbala; sobre fuego o lava lo apaga con vapor y lo convierte en piedra sin destruir el cubo |
| Nube | Masa 0,3, sale despedida con las ondas expansivas, no se rompe al caer |
| Piedra | Masa 60 y amortiguación alta |

El umbral de vuelco pasa a depender del tipo de cubo.

**Sin compilar ni probar.** Queda la fase 2 (comodines) y luego el rediseño visual.

---

### 2026-09-22 (Mac) — Bugs de jugabilidad, niveles, landing y legales

El usuario confirmó que la versión anterior compila y reportó 15 problemas. Se autorizó mejorar todo lo que se pudiera sin consultar, preguntando solo las decisiones de producto.

**Decisiones tomadas**

| Tema | Decisión |
|---|---|
| Nombre oficial | **AR Cube Tower** |
| Contacto público | joseisrael5101@gmail.com |
| País del editor | Estados Unidos (COPPA, CCPA/CPRA; GDPR para usuarios del EEE/Reino Unido) |
| Gemas | Los tres usos: atajos premium, cosméticos y cambio por monedas |

**Causas encontradas y arreglos**

| Síntoma | Causa real | Arreglo |
|---|---|---|
| Solo 5–6 niveles, nunca más | `niveles` era un array público serializado: **la escena guardaba una copia vieja de 6 niveles** ("Nivel 1…6") que pisaba los 40 del código. Los 40 nunca se usaron | `[NonSerialized]`: la tabla del código es la única fuente de verdad |
| Además, la lista solo mostraba unos pocos | El contenedor no estaba dentro de un área con scroll | `ScrollRect` + máscara montados en código, botones de 150 de alto, la lista se desplaza sola al último nivel desbloqueado |
| Nivel 1 con ~60 s para 3 cubos | La tabla vieja de la escena (0,5 m, 60 s) | Curva nueva: nivel 1 = 3 cubos en 20 s |
| Los 40 niveles del código eran imposibles | Metas en metros sin relación con el ritmo de la grúa (el 40 pedía ~133 cubos en 35 s; el 33, 8 m con 5 cubos) | Curva rediseñada **en cubos**, de 3 a 41, con el tiempo derivado del intervalo de entrega. Tabla completa en el comentario de `LevelManager.cs` |
| "Retry" repetía siempre el nivel 1 con 60 s | No conservaba el nivel al recargar la escena, y los datos del nivel solo se aplicaban al elegirlo en el menú | `preservarNivel` en Retry y `AplicarDatosNivel()` al empezar cada partida |
| Agrandar la plataforma facilitaba el nivel | Los cubos crecen con la plataforma, la meta no | La meta se multiplica por la escala elegida |
| El último cubo de un nivel de cubos limitados no contaba | Al *lanzarlo* el reloj se ponía a 0 y la partida terminaba antes de que aterrizara | 4 s de gracia para que caiga y se asiente; en niveles sin reloj el HUD muestra `--` en vez de `999s` |
| El resize nunca funcionó | Umbral de 6 px por fotograma y sensibilidad de 0.000025: un pinch normal se ignoraba entero y uno rápido cambiaba la escala ~0.06 | Pinch **proporcional** a la distancia entre dedos desde el inicio del gesto |
| La plataforma y los cubos "saltan" hacia un lado | El juego no usaba anclas AR: cuando ARCore corrige su tracking, todo lo colocado en coordenadas fijas se desplaza respecto al suelo real | `AnclaTorre.cs`: ARAnchor en el punto de anclaje; cuando ARCore mueve el ancla, se mueve la plataforma con todos los cubos como un sólido. El pozo y la detección de caídas corrigen sus alturas de referencia |
| Cubos en el filo de la plataforma que no caen | Sobre la plataforma el voladizo se fijaba a 0 | `FraccionColgando()` mide el voladizo en los ejes de cualquier soporte |
| Cubos medio fuera de otro cubo que no caen | Por debajo del 50 % la rotación se congelaba para siempre, y el voladizo se medía en diagonal | Umbral 0,45 (`UmbralVuelco`) y giro inicial que ignora la masa (el plomo no se movía con el impulso anterior) |
| La pantalla se apaga esperando y tocarla suelta un cubo | Nunca se desactivaba el apagado automático | Pantalla siempre encendida en setup, juego y pausa; en menús, el ajuste del sistema |
| Las monedas se suman antes de terminar la animación | El total se actualizaba de golpe | El header muestra *total − monedas en vuelo* y sube con cada moneda. Además el reparto era inexacto: 75 monedas en 8 iconos entregaban 80 |
| El bono diario se sumaba sin que se viera | Se daba al arrancar, en un menú sin contador | Se entrega con el menú visible, mostrando el header durante la animación |
| Anuncio pequeño y botones minúsculos en el centro | El canvas del anuncio estaba en tamaño de píxel constante con referencia 800×600: los botones medían 120×25 px | El SDK ajusta la interfaz al iniciar cada anuncio: escala con la pantalla, Skip arriba a la derecha, CTA grande abajo, respetando el área segura. Tamaño del anuncio por defecto: 38 % → 60 % del ancho de la vista |

**Landing y legales (con un agente en paralelo)**

`docs/index.html`, `privacy.html`, `terms.html`, `styles.css` y `.nojekyll`, listos para GitHub Pages. Revisados contra el código antes de subir. Se corrigió una afirmación de la política: decía que en Settings había una opción para borrar los datos, y **el juego no tiene pantalla de Settings**. Ahora dice lo que es cierto hoy (desinstalar o borrar el almacenamiento desde Android). Cuando exista la pantalla de Settings con la opción de borrar, hay que volver a añadirlo.

Pendiente de los legales: revisión por un abogado, el estado de EE. UU. (`[STATE]` en `terms.html`) y activar Pages (Settings → Pages → Deploy from a branch → `main` → `/docs`). Suposiciones del agente a revisar: el tope de responsabilidad de 50 USD en los términos y las descripciones de los cubos cuyas mecánicas no estaban documentadas.

**No verificado**

Nada de esto se ha compilado ni probado. Las anclas AR y el pinch solo se pueden probar en el teléfono: en el Editor no hay multitáctil y XR Simulation apenas corrige el tracking.

---

### 2026-09-21 (Mac) — Revisión de 2 videos de juego en el Editor

Dos grabaciones del juego en el Editor de Unity con XR Simulation (4:03 y 2:48). Se analizaron 103 fotogramas, uno cada 4 s, y uno por segundo en los tramos dudosos.

**Primera validación real de la Fase 1** — compila y corre:

- Las vidas bajan 5 → 4 → 3 al *iniciar* cada partida
- El primer anuncio del día dio las 50 monedas completas (130 → 180)
- Botón contextual del header (pausa ↔ X en la tienda) y pausa real con la tienda abierta
- Botones del rescate deshabilitados sin monedas suficientes; gemas al completar nivel por primera vez

**Bugs corregidos en código**

| Bug visto en el video | Causa | Arreglo |
|---|---|---|
| "Platform descending..." encima del panel "Don't give up!" | El rescate no cambia el estado, así que `Update()` seguía corriendo el pozo | Flag `_enRescate` que detiene la partida mientras el panel está abierto |
| Dos contadores de Skip distintos a la vez ("Skip in 3s" arriba, "Skip in 5s" fijo abajo) | El botón tenía su propio texto estático y la cuenta iba en otro | La cuenta se muestra en el propio botón; el texto suelto se oculta |
| El Skip se podía pulsar desde el segundo 0 | Se activaba antes de la cuenta sin bloquear la interacción | `interactable = false` hasta que termina la cuenta |
| Error de macOS "-50" al pulsar "Saber más" | `urlCTA` es `WWW.DENTACCEPT.COM`, sin `https://` | Normalización de URL (cierra el hallazgo 16) |
| El pack de 3 vidas muestra 50 y cobra 120 | Precio escrito a mano en escena y código | Constantes en `EconomiaManager`; el texto sale del código (falta asignarlo en el Inspector) |
| Con 4 vidas el pack cobra 120 y da 1 | No validaba el hueco antes de cobrar | Cierra el hallazgo 6 |

**Aclarado: por qué "Watch ad!" no rescató en el primer video.** El clic llegó en el último segundo de la cuenta; el panel se cerró por tiempo y lo que se vio fue el anuncio *automático* de derrota (con `adCadaNDerrotas = 1` sale tras cada derrota), que termina en GameOver por diseño. Desde el punto de vista del jugador parece que "vio el anuncio y no le rescató". Queda como decisión de producto.

**Por investigar en dispositivo**

- Tras "Retry" o "Next level" el entorno AR se ve negro y el escaneo tarda mucho. Solo la primera partida muestra la habitación simulada. Puede ser propio de XR Simulation al recargar la escena
- La consola se llena de avisos `JobTempAlloc ... more than 4 frames old — likely a leak`. Suele venir del Editor; confirmar que no ocurre en el teléfono

**Decisiones tomadas**

| Tema | Decisión |
|---|---|
| Idioma | **Solo inglés** por ahora. El selector de idioma queda aplazado |
| Anuncio automático de derrota | **Cada 2 derrotas, y nunca si en esa partida se ofreció el anuncio de rescate** |
| Pozo | **Bajar la plataforma solo cuando la cima se sale por arriba de la pantalla** |

**Aplicado a partir de esas decisiones**

- **Idioma.** 28 textos de código y 13 de la escena pasados a inglés, más el anuncio de prueba ("Saber más" → "Learn more") y los textos de ejemplo del prefab de nivel. Las etiquetas de nivel pasan a `TIME TRIAL` / `EFFICIENCY` / `PRECISION` / `MASTER`, cambiadas a la vez en `LevelManager` y en `BotonNivelUI` para que sigan coincidiendo sus colores. Corregidas erratas de la escena: "Anchore", "Goa;", "te pa proteccion por si allgo…", y el "¡" español delante de frases en inglés. El nombre por defecto de las partidas nuevas pasa de "Constructor" a "Builder".
- **Anuncio automático.** Bug latente descubierto: el contador de derrotas era un campo normal y **cada "Retry" recarga la escena**, así que volvía a 0 en cada partida. Con cualquier valor mayor que 1, el anuncio no habría salido nunca; por eso la escena lo tenía en 1. Ahora es estático, `adCadaNDerrotas` pasa a 2 en la escena y se añadió la regla de "nunca tras un rescate".
- **Pozo.** Usa la cámara: baja solo si la cima queda por encima del 85 % de la altura de la pantalla durante 2 s seguidos. El umbral se ajusta en el Inspector (`pozoUmbralViewport`).
- **Texto de instrucción de los anunciantes.** Al renombrar `textoInstruccion` → `textoInstruccionInicial` en una sesión anterior, Unity descartó en silencio el texto de todos los `ARAdConfig` ya creados. Se añadió `[FormerlySerializedAs]` para recuperarlo.

**Consecuencia a vigilar de la regla de anuncios.** El panel de rescate aparece en la primera derrota de cada partida y casi siempre ofrece el anuncio. Con la regla "nunca tras un rescate", el anuncio automático solo saldrá cuando el jugador ya usó su rescate en esa partida, o cuando el SDK no estaba listo. En la práctica será poco frecuente: casi todas las impresiones vendrán del anuncio de rescate, que es voluntario. Revisar esta regla si los ingresos por anuncio quedan cortos.

**Sincronización:** al subir, GitHub tenía 8 commits de la sesión de Windows que esta máquina no tenía. Se fusionaron sin forzar, con Unity cerrado. La bitácora combina ambas. Unity había escrito cambios propios en `ProjectSettings.asset` (vació `preloadedAssets` al cerrarse), en la configuración global de URP y en dos archivos temporales de pruebas de rendimiento. Nada de eso se subió; el cambio de `ProjectSettings` quedó apartado en un `git stash`, recuperable.

**Aprendizaje:** no usar `git add -A` en este proyecto. Unity escribe archivos por su cuenta mientras está abierto, y `-A` los mete en el commit sin que nadie lo decida. Añadir siempre los archivos uno por uno.

---

### 2026-09-21 — Auditoría de contraste: bitácora vs. código real

Sesión de verificación, sin cambios de código. El objetivo era comprobar si lo que dice esta bitácora sigue siendo cierto y arreglar lo que no lo fuera.

**Estado de sincronización**

Local y `origin/main` en el mismo commit (`0440934`), sin cambios sin guardar. El repo pesa 15 MB. Nada que reconciliar: el push de la Fase 1 sí llegó.

**Lo que se comprobó**

Los 19 hallazgos de seguridad y las 4 tareas de código, uno por uno, leyendo el archivo y la línea. Resultado:

- **Los cuatro fixes de la Fase 1 están en el código.** Tope de 8 s en `ARAdBreak`, `HayVidasParaJugar()` invocado, el reloj del anuncio arrancando en el spawn, el watchdog de 45 s en ambos flujos. Siguen **sin compilar en Unity ni probarse en dispositivo** — eso no ha cambiado.
- **Las 11 tareas que seguían pendientes, siguen pendientes.** Ninguna se resolvió por accidente.
- **El hallazgo 17 ya estaba resuelto** desde la Fase 1 y seguía listado como pendiente en la tabla de bajos. Corregido.
- **Tres referencias `archivo:línea` habían quedado obsoletas** tras los cambios de la Fase 1: `OpenURL` pasó de `ARAdBreak.cs:555` a `:583`, los métodos `DEBUG_` de `GameManager.cs:870` a `:997-1054`, el bonus diario de `:155` a `:166`. Todas actualizadas.

**Hallazgos nuevos — 5**

Están detallados arriba en su propia tabla (N1–N5). Los dos que cambian prioridades:

- **N1 — el fix de farming de la Fase 1 tiene una puerta trasera.** La recompensa decreciente por anuncio se resetea cambiando la fecha del teléfono, igual que el bonus diario y la regeneración de vidas. Son tres síntomas de una sola causa: **toda la economía temporal confía en el reloj del dispositivo.** No tiene sentido parchearlos por separado; o se ancla el tiempo a una fuente externa, o se asume el riesgo por escrito y se deja de listarlos como fallos.
- **N4 — el ID de la aplicación es una decisión irreversible y está sin tomar.** `com.unity.jc.ARTowerGame` usa un dominio que no es nuestro y **no se puede cambiar después de publicar**. Esto deja de ser una tarea de build para convertirse en lo primero de la Fase 4.

De paso, el hallazgo 9 estaba parcialmente mal: el stripping de engine code ya estaba activo. Lo que falta es R8, el target SDK fijo y la keystore.

**Decisiones tomadas en esta sesión**

Las dos que quedaban abiertas se cerraron el mismo día y están arriba, en *Decisiones permanentes*:

- **Identificador de la aplicación:** `io.github.jic51.arcubetower`, ya aplicado en `ProjectSettings.asset`. `companyName` pasa a `jic51`. Era lo único de la Fase 4 con fecha de caducidad —deja de poder cambiarse en la primera subida a Play— y ya no lo es.
- **Reloj del dispositivo:** riesgo asumido por escrito, con las tres condiciones que obligarían a revisarlo. Los hallazgos 7, 14 y N1 dejan de contar como pendientes.

**Sobre la licencia del Android SDK**

Se revisó el acuerdo que Unity pide aceptar al instalar el SDK de Android. Es el contrato estándar y hay que aceptarlo para compilar; no hay nada en él que condicione el diseño del juego. Los tres puntos que sí nos tocan:

- **§4.3** obliga a dar aviso de privacidad adecuado a los usuarios. No añade trabajo: ya lo exigía Play por pedir cámara, y sigue siendo el hallazgo bloqueante 4.
- **§3.7** prohíbe usar nombres, logos o marcas de Google. A tener presente al diseñar el ícono y las capturas de la ficha.
- **§6.1** dice que el SDK recoge telemetría de uso del propio SDK, previo consentimiento. Afecta a la máquina de desarrollo, no a la app ni a los jugadores.

**Pendiente inmediato**

1. Abrir el proyecto en Unity, compilar y probar el flujo completo en dispositivo. Todo lo de la Fase 1 depende de esto y nada nuevo debería construirse encima hasta validarlo. **Ojo:** al cambiar el ID de la aplicación, la primera instalación tras este cambio empieza con el guardado vacío.
2. Resto de la Fase 4: keystore propia, R8, target SDK fijo, ícono, capturas y política de privacidad.

---

### Incidente diagnosticado — Build and Run falla al instalar en el teléfono

**Causa confirmada por el `Editor.log`.** Error exacto:

```
adb.exe: failed to install AR CUBE PILE.apk: Failure
[INSTALL_FAILED_UPDATE_INCOMPATIBLE: Existing package com.unity.jc.ARTowerGame
 signatures do not match newer version; ignoring!]
```

**Lo primero: el build funcionó.** `Build completed with a result of 'Succeeded' in 1217 seconds`. Veinte minutos, no una hora — la hora percibida incluía la reimportación de assets previa. Lo que falló fue únicamente el despliegue. **El APK está construido y es válido**, en `AR-CUBE-TOWER\AR CUBE PILE.apk`. No hace falta recompilar para probar la Fase 1.

**Las dos cosas que confirma el log**

1. **El cambio de ID no llegó a la máquina de desarrollo.** El log nombra `com.unity.jc.ARTowerGame`, no `io.github.jic51.arcubetower`. Unity compiló con el identificador viejo. Un detalle apuntaba en la misma dirección: el APK se llama `AR CUBE PILE.apk` mientras el repo tiene `productName: AR_Tower_Game`.

   **Causa confirmada ese mismo día.** Al intentar el `git pull`, git lo rechazó:

   ```
   Updating 681e1cc..a23667f
   error: Your local changes to the following files would be overwritten by merge:
           ProjectSettings/ProjectSettings.asset
   ```

   Dos cosas quedan probadas. La máquina estaba en `681e1cc` —trajo el primer commit del día pero nunca `f5102bc`, el del cambio de ID— y **Unity había reescrito `ProjectSettings.asset` localmente**, dejando cambios sin registrar que bloqueaban la actualización. Es la segunda de las dos causas que se habían planteado, y confirma que la regla de cerrar Unity antes del pull no era una precaución teórica.

   Salida aplicada: `git stash` para apartar lo que escribió Unity —recuperable, no borrado— y después `git pull`.
2. **`signatures do not match`** — la app instalada se firmó con una debug keystore que ya no es la de esta máquina. Android nunca permite actualizar una app con una firma distinta, por diseño: es la garantía de que nadie pueda suplantar una app ajena. No hay forma de reconciliarlo; la app vieja **hay que desinstalarla**.

**Por qué esto importa más de lo que parece**

Es el hallazgo 9 (`androidUseCustomKeystore: 0`) cobrándose su primera factura. Y es un ensayo a escala pequeña de un desastre grande: **el día que la app esté en Play, perder la keystore de producción significa perder la app para siempre** — sin posibilidad de publicar una actualización nunca más, con el mismo error que salió hoy. Hoy se arregla desinstalando; entonces no se arregla.

**Crear la keystore propia y respaldarla deja de ser tarea de publicación y pasa a ser urgente.**

**Aprendizaje operativo:** cualquier cambio que llegue por git y toque `ProjectSettings/` o `Packages/` exige **cerrar Unity antes del pull**. Ya incorporado a la rutina de trabajo.

**Salida del incidente**

La primera propuesta fue desinstalar la app vieja con `adb` e instalar a mano el APK ya construido. Se descartó: obligaba a usar la consola y a pelear contra el conflicto en lugar de evitarlo.

**El camino elegido rodea el problema.** Al traer el cambio de identificador, el juego pasa a llamarse `io.github.jic51.arcubetower` y el teléfono lo trata como **una aplicación distinta**: se instala sin chocar con la vieja, que se queda ahí sin molestar. No hay que desinstalar nada ni tocar `adb`.

Pasos en [`COMO-PROBAR-EN-EL-TELEFONO.md`](COMO-PROBAR-EN-EL-TELEFONO.md).

---

### Incidente — Intento de mudanza fuera de OneDrive

A raíz del hallazgo N6 se intentó mover el proyecto copiando la carpeta a mano. La copia no terminó, se borraron archivos a medio camino y quedó la duda de si se había perdido algo de la carpeta original.

**No se perdió nada.** Verificado contra el repositorio: **1.020 archivos rastreados**, incluidos los 22 scripts de `Assets/Scripts`, la escena `ARTowerGame.unity`, 53 imágenes, 44 materiales, 35 prefabs, los `ProjectSettings` y el paquete `ARAdSystem` completo. Aunque se borrase la carpeta entera, se recupera íntegra desde GitHub.

Lo único sin respaldo sigue siendo el video de desarrollo (`Assets/Videos/*.mp4`), excluido desde el 2026-09-19 por pesar 399 MB. El resto de lo no rastreado —`Library/`, `Temp/`, `Logs/`, el APK— se regenera solo.

El `git stash` previo había guardado cuatro archivos de configuración reescritos por Unity (`ProjectSettings.asset`, `manifest.json`, `packages-lock.json`, `UniversalRenderPipelineGlobalSettings.asset`). Nada de trabajo creativo: ni escena, ni scripts, ni prefabs.

**Causa raíz del fallo de copia:** copiar un proyecto de Unity a mano falla casi siempre por `Library/`, que tiene decenas de miles de archivos pequeños en uso. Y no hace falta copiarla: Unity la reconstruye sola.

**Lección — no copiar, clonar.** La forma correcta de mudar el proyecto es `git clone` en la ruta nueva. Sale limpio, actualizado y sin `Library/`. Documentado en [`COMO-MOVER-EL-PROYECTO.md`](COMO-MOVER-EL-PROYECTO.md).

**Regla de aquí en adelante:** los proyectos van en `C:\Dev\`, nunca en carpetas sincronizadas (OneDrive, Dropbox, Google Drive, Documentos). El respaldo es GitHub, que además guarda historial. La carpeta del disco es desechable.

---

### 2026-09-20 — Fase 1: fixes bloqueantes

**Decisiones de producto tomadas**

| Tema | Decisión |
|---|---|
| Vidas | Se cobran **al iniciar partida**; con 0 vidas no se puede jugar y se abre la tienda |
| Recompensa por anuncios | **Decreciente dentro del día**: 50 / 35 / 20 / 10 monedas |
| Público objetivo | **Mayores de 13 años** (Teen) — evita restricciones de la política Families |

**Logrado**

- **Softlock del anuncio resuelto.** `EsperarDireccion()` ahora tiene un tope de 8 segundos: si el usuario no consigue apuntar (acostado, contra una pared, tracking degradado), el anuncio aparece igualmente frente a la cámara. Añadida guarda por si la cámara desaparece a mitad del break.
- **Farming de monedas resuelto.** Se eliminó el `return` que saltaba el bloque de economía. Ahora la vida se cobra, el progreso se guarda y las estadísticas se actualizan siempre; solo la aparición del panel de GameOver se difiere hasta que el anuncio termina.
- **Fraude al anunciante resuelto.** El reloj del anuncio arranca en el spawn del objeto, no al abrir el break. La duración contratada es ahora tiempo real con el anuncio visible.
- **Sistema de vidas conectado.** `HayVidasParaJugar()` bloquea la entrada a partida desde los tres caminos posibles (selección de nivel, reintentar, siguiente nivel). La vida se descuenta en `IniciarPartida()`, no antes: abandonar durante el setup AR no cuesta nada. El escudo pasa de evitar el cobro a devolver la vida.
- **Recompensa decreciente implementada.** `EconomiaManager.CalcularRecompensaAd()` con contador diario persistido en `PlayerData`.
- **Watchdog de anuncios.** Si el SDK no devuelve callback en 45 segundos, el juego se recupera solo. En el flujo de rescate el watchdog **concede** el rescate: si falla el anuncio, el fallo es nuestro y no se castiga al jugador.
- **Callback garantizado.** `LayeredAds.MostrarBreak()` ahora invoca el callback también cuando está ocupado, cumpliendo el contrato documentado. Sin esto, una llamada concurrente dejaba `timeScale` en 0 para siempre.
- Evitado el encadenamiento de dos anuncios seguidos (saltar el de rescate ya no dispara el automático).

**No verificado**

Los cambios pasan comprobación de sintaxis (llaves y paréntesis balanceados) pero **no se han compilado en Unity ni probado en dispositivo**. Queda pendiente abrir el proyecto y validar.

**Pendiente inmediato**

- Compilar en Unity y probar el flujo completo en dispositivo
- Fase 3 (endurecer build) y Fase 4 (publicación)

---

### 2026-09-19

**Logrado**

- Auditoría de seguridad manual completa — 5 hallazgos, ninguno crítico
- Auditoría profunda lanzada con agente (configuración de build, privacidad, lógica explotable, dependencias)
- Repositorio Git publicado en GitHub correctamente
- Establecida la rutina de sincronización diaria y esta bitácora

**Problemas encontrados y resueltos**

- **El push de la sesión anterior había fallado en silencio.** El repositorio en GitHub estaba vacío pese a que el output del terminal parecía indicar éxito (el mensaje `Everything up-to-date` apareció después de un `fatal: the remote end hung up unexpectedly`, lo que llevó a una confirmación errónea).
  - **Causa raíz:** un video de desarrollo de 399 MB (`Assets/Videos/Screen_Recording_20260430_145727_AR_Tower_Game.mp4`) estaba incluido en el commit. GitHub rechaza archivos mayores a 100 MB.
  - **Solución:** se excluyó la carpeta de videos vía `.gitignore`, se rehízo el commit inicial y se purgó el blob huérfano con `git gc`. El repositorio pasó de 414 MB a 15 MB. El video sigue en disco, solo se excluyó del control de versiones.

**Aprendizaje**

Un push de Git puede imprimir `Everything up-to-date` tras un fallo real. La verificación válida es `git ls-remote origin main` o `git status -sb`, no el texto del output.

**Pendiente de esta sesión** — ✅ cerrado el 2026-09-21

- ~~Revisar resultados de la auditoría profunda del agente e incorporarlos a la lista de seguridad~~ Incorporados y reverificados uno por uno contra el código.

---

### Sesiones anteriores (previo a la bitácora)

**Logrado**

- Sistema de anuncios AR con parámetros auto-ajustables para anunciantes: el tamaño del anuncio se calcula desde el FOV real de la cámara, y el borde del marco es una proporción del anuncio en vez de una medida absoluta
- Guía dinámica: el texto y la flecha de instrucción desaparecen cuando el usuario mira el anuncio y reaparecen si mira hacia otro lado, con texto contextual ("Turn right", "Look up")
- Sistema de economía conectado por eventos — la UI se actualiza sola
- Botón de acción contextual: el mismo botón es pausa durante el juego y cerrar dentro de la tienda

**Bugs corregidos**

| Bug | Causa | Solución |
|---|---|---|
| Header ocupaba toda la pantalla | `SafeAreaFitter` sobrescribía los anchors cada frame | Quitar el componente del header |
| Desuscripción de eventos nunca funcionaba | Los lambdas en `OnDestroy` eran instancias distintas a las de `Start` | Guardar los delegates como campos |
| Botón de monedas quedaba agrandado | La corrutina leía la escala ya inflada por un pulso concurrente | Capturar la escala original una vez en `Start()` |
| El juego seguía corriendo durante el anuncio | `Time.timeScale` nunca se ponía en 0 | Pausar antes del anuncio, restaurar en el callback |
| Texto del anuncio encima del panel de derrota | Los paneles seguían activos | Ocultar paneles antes del anuncio, restaurar después |
| Grid de niveles mostraba solo 5 | Faltaba layout group y `nivelMaximoDesbloqueado` estaba en 0 | Agregar layout en el Editor + subir el valor para pruebas |
