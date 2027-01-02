# Cómo traer los cambios y probar el juego en el teléfono

La rutina de siempre, desde el Mac. Son tres pasos y no hace falta saber programar.

**Carpeta del proyecto:**
`/Users/jicv_91/Desktop/Jose Projects/Unity Projects/AR_Tower_Game`

La carpeta se llama `AR_Tower_Game`, **no** `AR-CUBE-TOWER`. En la misma carpeta padre está `SampleLayered1`, que es otro proyecto distinto (el del SDK de anuncios). No los confundas.

---

## Paso 1 — Traer los cambios

Abre la Terminal (Cmd + Espacio, escribe `Terminal`, Enter) y pega esto tal cual, de una vez:

```
cd "/Users/jicv_91/Desktop/Jose Projects/Unity Projects/AR_Tower_Game" && git pull
```

Las comillas son obligatorias: la ruta tiene espacios y sin ellas la Terminal entiende tres carpetas distintas.

**Lo que debe salir:** una lista de archivos con flechitas `|` y números, y al final algo como `15 files changed`.

Si sale otra cosa, busca tu caso en «Si algo falla» al final.

### ¿Hay que cerrar Unity antes?

Solo si el cambio toca la **configuración del proyecto**. Para saberlo, antes del `git pull`:

```
cd "/Users/jicv_91/Desktop/Jose Projects/Unity Projects/AR_Tower_Game" && git fetch && git diff --name-only HEAD origin/main
```

Si en esa lista aparece algo que empieza por `ProjectSettings/` o `Packages/`, **cierra Unity y Unity Hub** antes de hacer el `git pull`. Si solo aparecen cosas que empiezan por `Assets/`, puedes dejar Unity abierto.

El motivo: Unity tiene esos archivos en memoria y los reescribe al guardar, así que el pull se rechaza o el cambio se pierde sin avisar.

---

## Paso 2 — Dejar que Unity compile

Vuelve a la ventana de Unity y haz clic en ella. Unity detecta los archivos nuevos solo y empieza a compilar: abajo a la derecha sale una ruedita girando.

Espera a que la ruedita desaparezca.

**Ahora mira la Console** (pestaña abajo, junto a Project). Si no la ves: menú **Window → General → Console**.

- **Nada en rojo** → perfecto, sigue al paso 3
- **Algo en rojo** → copia el texto completo y mándamelo. No sigas: con un error de compilación el juego se instala con la versión anterior y parece que los cambios no llegaron

Los avisos en amarillo no importan.

---

## Paso 3 — Compilar e instalar

1. Conecta el teléfono por cable USB
2. Desbloquea la pantalla y déjala encendida
3. En Unity: **File → Build Profiles**
4. Comprueba que esté seleccionada **Android**
5. Pulsa **Build And Run**

Cuando termine, **el juego arranca solo en el teléfono**. No hay que buscarlo.

La primera compilación del día tarda bastante; las siguientes son más rápidas.

---

## Si algo falla

### «Can not sign the application» / «please provide passwords»

Unity **no guarda las contraseñas de la keystore en el proyecto**, las pide una vez por sesión. No es un fallo, es a propósito: si las guardara, estarían en el disco en texto plano.

1. **Edit → Project Settings → Player**
2. Pestaña del robot de **Android**
3. Despliega **Publishing Settings**
4. Marca **Custom Keystore** si no lo está
5. Escribe la contraseña de la keystore y la del alias

Hay que repetirlo cada vez que cierras y vuelves a abrir Unity.

### «Username for 'https://github.com'»

GitHub no acepta contraseñas desde 2021. Esto ya está configurado en el Mac (token en el llavero), así que si vuelve a salir es que el token caducó. Avísame y lo resolvemos.

### «Your local changes would be overwritten by merge»

Unity reescribió algún archivo en el Mac y git no quiere borrar ese trabajo sin permiso. No es un fallo, es una protección.

Primero cierra Unity de verdad. Luego:

```
cd "/Users/jicv_91/Desktop/Jose Projects/Unity Projects/AR_Tower_Game" && git stash && git pull
```

`git stash` guarda esos cambios en un cajón aparte; no se borra nada. Para ver qué guardó: `git stash show -p`. Para recuperarlo: `git stash pop`.

### El juego se instala pero sigue igual que antes

Casi siempre es una de dos:

1. **Había un error rojo en la Console** y Unity compiló con la versión anterior del código. Vuelve al paso 2
2. **El `git pull` no llegó a ejecutarse.** Comprueba en qué punto estás:

```
cd "/Users/jicv_91/Desktop/Jose Projects/Unity Projects/AR_Tower_Game" && git log --oneline -1
```

Mándame lo que salga y te digo si está al día.

### El teléfono no aparece en Unity

1. En el teléfono: **Ajustes → Acerca del teléfono**
2. Toca **7 veces** sobre **Número de compilación**
3. Vuelve a **Ajustes → Sistema → Opciones de desarrollador**
4. Activa **Depuración por USB**
5. Desconecta y reconecta el cable. En el teléfono sale una ventana pidiendo autorización: acepta y marca recordar

---

## Cuándo hace falta compilar

**Cada vez que se cierra una tanda de arreglos.** Desde la nube no hay Unity, ni compilador, ni Android SDK: el código sale revisado pero **sin compilar**, y la única verificación real es el teléfono.

No hace falta una compilación por arreglo. Se pueden acumular varias tandas y probarlas juntas, que además aprovecha mejor los 20 minutos de espera. Lo que no conviene es acumular demasiadas: si algo se rompe, con cinco tandas encima cuesta mucho más saber cuál fue.

La regla práctica: **compilar cuando te lo pida, o cuando lleves dos o tres tandas sin probar.**

---

## Qué probar ahora

La lista viva está en la bitácora, en **Pendiente — Pruebas en dispositivo**.

Hay flujos que **no salen jugando normal** y hay que provocarlos a propósito. Casi todos tocan dinero o anuncios, que es donde un fallo cuesta caro.

---

## Historia

La computadora anterior era un Windows en `C:\Users\remod\...`. El 2026-09-21 falló una instalación porque el teléfono tenía una versión firmada con otra llave; se resolvió cambiando el nombre interno de la app a `io.github.jic51.arcubetower`, que es el definitivo e irreversible desde la primera subida a Play. Ese problema no se puede repetir.

El Mac llegó al 2027-01-01 con tres meses de retraso sobre `main`: estaba en el commit del 30 de septiembre. De ahí el paso 1.
