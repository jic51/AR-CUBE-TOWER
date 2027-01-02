using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// La pantalla de fin de nivel, en UI Toolkit.
///
/// Es la que más se ve —sale en cada nivel— y era la última grande que seguía
/// en la interfaz vieja: fondo azul plano, botones de colores sueltos y una
/// tipografía que no se parecía a nada del resto del juego ni de la landing.
///
/// Lo que arregla, además del aspecto:
///   · Las estrellas mentían. Se pintaban las tres siempre y solo cambiaban de
///     color, así que un "Bronze" enseñaba tres estrellas, dos doradas y una
///     de bronce. Aquí se dibujan con Painter2D: las ganadas rellenas, las
///     que faltan solo con su contorno. Se cuentan de un vistazo.
///   · No se veía qué habías ganado. Las monedas volaban por encima del botón
///     RETRY y tapaban el texto. Ahora la recompensa tiene su propia fila.
///   · El botón principal era RETRY, en naranja, encima de todo. Tras ganar,
///     lo que quiere el jugador es el siguiente nivel: ese es el botón grande
///     y los demás quedan secundarios.
/// </summary>
public class ResultadoUI : MonoBehaviour
{
    private static ResultadoUI _instancia;

    private VisualElement _capa, _tarjeta, _estrellas, _filaPremio, _saldos;
    private Label _titulo, _rating, _record;
    private Label _altura, _alturaMeta, _cubos;
    private Label _premioMonedas, _premioGemas;
    private Label _saldoMonedas, _saldoGemas;
    private Button _siguiente, _reintentar, _tienda, _menu;

    // Cada estrella son tres piezas superpuestas: el hueco (el contorno, que
    // está siempre), el relleno (lo que cae y se queda) y el destello. Separarlas
    // es lo que permite ver el hueco LLENARSE: si el relleno y el contorno
    // fueran el mismo elemento, la animación de escala agrandaría también el
    // hueco y no se leería el gesto.
    private readonly VisualElement[] _estrella = new VisualElement[3];
    private readonly VisualElement[] _relleno  = new VisualElement[3];
    private readonly VisualElement[] _fogonazo = new VisualElement[3];

    private int _numEstrellas;

    // ── Estado de la celebración ──────────────────────────────────────────
    private Coroutine _celebracion;
    private bool      _saltar;
    // Lo que marca la barra de arriba, y adónde tiene que llegar. La meta se
    // fija una vez: sin ella, saltar la animación con monedas todavía en el
    // aire sumaba dos veces lo que ya había aterrizado.
    private int _contMonedas, _contGemas;
    private int _metaMonedas, _metaGemas;

    /// <summary>Datos que la pantalla necesita para pintarse.</summary>
    public struct Datos
    {
        public bool  gano;
        public int   estrellas;      // 0..3
        public float alturaMetros;
        public float metaMetros;
        public int   cubos;
        public bool  nuevoRecord;
        public int   mejorCubos;
        public int   monedas;
        public int   gemas;
        public bool  haySiguienteNivel;
    }

    public static void Mostrar(Datos d) => Instancia()._Mostrar(d);

    /// <summary>
    /// Adónde deben volar las monedas y gemas ganadas mientras esta pantalla
    /// esté abierta: a la barra de saldos de arriba, el mismo destino que usa
    /// la celebración. Antes volaban al contador del header, que en el
    /// resultado está oculto, así que cruzaban por encima del botón RETRY y le
    /// tapaban el texto; luego al chip del premio, que es el punto de SALIDA.
    /// Con dos sistemas apuntando a sitios distintos, una compra hecha desde
    /// esta pantalla mandaba las monedas al revés.
    /// </summary>
    public static Vector2? PuntoMonedas() => Punto(_instancia?._saldoMonedas);
    public static Vector2? PuntoGemas()   => Punto(_instancia?._saldoGemas);

    static Vector2? Punto(VisualElement el)
    {
        if (_instancia == null || _instancia._capa.style.display == DisplayStyle.None) return null;
        return CapaUI.PuntoPantalla(el);
    }

    public static void Ocultar()
    {
        if (_instancia == null) return;

        // Cortar la celebración antes de cerrar. Esta pantalla vive en un
        // objeto DontDestroyOnLoad y todos sus botones recargan la escena, así
        // que una corrutina viva aquí seguiría corriendo en la partida nueva y
        // dejaría monedas volando sobre el juego.
        _instancia.StopAllCoroutines();
        _instancia._celebracion = null;
        _instancia.LimpiarVoladores();

        _instancia._capa.style.display = DisplayStyle.None;
    }

    /// <summary>Retira los iconos que quedaran a medio vuelo.</summary>
    void LimpiarVoladores()
    {
        for (int i = _capa.childCount - 1; i >= 0; i--)
        {
            var hijo = _capa.ElementAt(i);
            if (hijo.ClassListContains("resultado__volador")) hijo.RemoveFromHierarchy();
        }
    }

    static ResultadoUI Instancia()
    {
        if (_instancia != null) return _instancia;
        var go = new GameObject("ResultadoUI");
        DontDestroyOnLoad(go);
        _instancia = go.AddComponent<ResultadoUI>();
        _instancia.Construir();
        return _instancia;
    }

    // ── Construcción ──────────────────────────────────────────────────────

    void Construir()
    {
        _capa = CapaUI.NuevaCapa("capa-resultado");
        _capa.AddToClassList("capa-resultado");

        // Captura: es modal, no debe poder tocarse el juego de detrás.
        // Además, tocar en cualquier sitio salta la celebración: en móvil nadie
        // aguanta esperar una animación que ya ha visto veinte veces
        var fondo = new VisualElement { pickingMode = PickingMode.Position };
        fondo.AddToClassList("resultado__fondo");
        fondo.RegisterCallback<PointerDownEvent>(_ => _saltar = true);
        _capa.Add(fondo);

        // Barra de saldos: el destino de las monedas que vuelan. Arranca en el
        // saldo de ANTES de ganar y sube con cada moneda que llega
        _saldos = new VisualElement { pickingMode = PickingMode.Ignore };
        _saldos.AddToClassList("resultado__saldos");
        _saldoMonedas = Chip(_saldos, Iconos.Icono.Moneda, HudUI.ColorOro);
        _saldoGemas   = Chip(_saldos, Iconos.Icono.Gema,   HudUI.ColorGema);
        fondo.Add(_saldos);

        _tarjeta = new VisualElement { pickingMode = PickingMode.Ignore };
        _tarjeta.AddToClassList("resultado");
        fondo.Add(_tarjeta);

        // Estrellas dibujadas: las ganadas rellenas, las que faltan huecas
        _estrellas = new VisualElement { pickingMode = PickingMode.Ignore };
        _estrellas.AddToClassList("resultado__estrellas");
        for (int i = 0; i < 3; i++)
        {
            int indice = i;
            // El hueco: el contorno, siempre visible
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList("resultado__estrella");
            e.generateVisualContent += ctx => DibujarEstrella(ctx, false, indice);

            // El destello va DENTRO de la estrella y desbordando: así viaja con
            // ella y no hay que recolocarlo cuando el layout cambia de tamaño
            var f = new VisualElement { pickingMode = PickingMode.Ignore };
            f.AddToClassList("resultado__fogonazo");
            f.generateVisualContent += ctx => DibujarFogonazo(ctx);
            e.Add(f);

            // El relleno: lo que cae y se queda
            var r = new VisualElement { pickingMode = PickingMode.Ignore };
            r.AddToClassList("resultado__relleno");
            r.generateVisualContent += ctx => DibujarEstrella(ctx, true, indice);
            e.Add(r);

            _estrella[indice] = e;
            _fogonazo[indice] = f;
            _relleno[indice]  = r;
            _estrellas.Add(e);
        }
        _tarjeta.Add(_estrellas);

        _rating = Texto(_tarjeta, "resultado__rating", "");
        _titulo = Texto(_tarjeta, "resultado__titulo", "");
        _record = Texto(_tarjeta, "resultado__record", "");

        // Cifras
        var cifras = new VisualElement { pickingMode = PickingMode.Ignore };
        cifras.AddToClassList("resultado__cifras");
        (_altura, _alturaMeta) = Cifra(cifras, "HEIGHT");
        (_cubos,  _)           = Cifra(cifras, "CUBES");
        _tarjeta.Add(cifras);

        // Recompensa: antes las monedas volaban sobre los botones y no se leía
        // cuánto habías ganado
        _filaPremio = new VisualElement { pickingMode = PickingMode.Ignore };
        _filaPremio.AddToClassList("resultado__premio");
        _premioMonedas = PremioChip(_filaPremio, Iconos.Icono.Moneda, HudUI.ColorOro);
        _premioGemas   = PremioChip(_filaPremio, Iconos.Icono.Gema,   HudUI.ColorGema);
        _tarjeta.Add(_filaPremio);

        // Botones: el principal es el que el jugador quiere pulsar ahora
        _siguiente  = Boton(_tarjeta, "NEXT LEVEL", "resultado__boton--principal",
                            () => { Ocultar(); GameManager.Instance?.BotonSiguienteNivel(); });
        _reintentar = Boton(_tarjeta, "RETRY", "resultado__boton--secundario",
                            () => { Ocultar(); GameManager.Instance?.BotonReintentar(); });

        var fila = new VisualElement { pickingMode = PickingMode.Ignore };
        fila.AddToClassList("resultado__fila-botones");
        _tienda = Boton(fila, "Store", "resultado__boton--plano", () => TiendaUI.Abrir());
        _menu   = Boton(fila, "Menu",  "resultado__boton--plano",
                        () => { Ocultar(); GameManager.Instance?.BotonMenu(); });
        _tarjeta.Add(fila);

        _capa.style.display = DisplayStyle.None;
    }

    static Label Texto(VisualElement padre, string clase, string texto)
    {
        var l = new Label(texto) { pickingMode = PickingMode.Ignore };
        l.AddToClassList(clase);
        padre.Add(l);
        return l;
    }

    static (Label, Label) Cifra(VisualElement padre, string etiqueta)
    {
        var caja = new VisualElement { pickingMode = PickingMode.Ignore };
        caja.AddToClassList("cifra");

        var valor = new Label("0") { pickingMode = PickingMode.Ignore };
        valor.AddToClassList("cifra__valor");
        caja.Add(valor);

        var nombre = new Label(etiqueta) { pickingMode = PickingMode.Ignore };
        nombre.AddToClassList("cifra__etiqueta");
        caja.Add(nombre);

        var pie = new Label("") { pickingMode = PickingMode.Ignore };
        pie.AddToClassList("cifra__pie");
        caja.Add(pie);

        padre.Add(caja);
        return (valor, pie);
    }

    /// <summary>Chip de saldo de la barra de arriba (mismo estilo que el HUD).</summary>
    static Label Chip(VisualElement padre, Iconos.Icono icono, Color color)
    {
        var chip = new VisualElement { pickingMode = PickingMode.Ignore };
        chip.AddToClassList("chip");

        var ico = Iconos.Crear(icono, color, 26f);
        ico.AddToClassList("chip__icono");
        chip.Add(ico);

        var valor = new Label("0") { pickingMode = PickingMode.Ignore };
        valor.AddToClassList("chip__valor");
        chip.Add(valor);

        padre.Add(chip);
        return valor;
    }

    static Label PremioChip(VisualElement padre, Iconos.Icono icono, Color color)
    {
        var chip = new VisualElement { pickingMode = PickingMode.Ignore };
        chip.AddToClassList("premio");
        chip.Add(Iconos.Crear(icono, color, 30f));

        var valor = new Label("+0") { pickingMode = PickingMode.Ignore };
        valor.AddToClassList("premio__valor");
        chip.Add(valor);

        padre.Add(chip);
        return valor;
    }

    static Button Boton(VisualElement padre, string texto, string clase, System.Action accion)
    {
        var b = new Button(accion) { text = texto };
        b.AddToClassList("resultado__boton");
        b.AddToClassList(clase);
        padre.Add(b);
        return b;
    }

    // ── Pintado ───────────────────────────────────────────────────────────

    void _Mostrar(Datos d)
    {
        // StopAllCoroutines, no solo la celebración: los iconos en vuelo y los
        // latidos se lanzan como corrutinas sueltas, y parar únicamente la
        // principal dejaría monedas de la partida anterior cruzando la pantalla
        StopAllCoroutines();
        _celebracion = null;
        LimpiarVoladores();
        _saltar = false;

        _numEstrellas = Mathf.Clamp(d.estrellas, 0, 3);

        for (int i = 0; i < 3; i++)
        {
            _estrella[i].MarkDirtyRepaint();
            _relleno[i].MarkDirtyRepaint();
            // Tras ganar, el relleno entra volando; tras perder no hay nada que
            // celebrar y se pinta ya
            _relleno[i].style.opacity = d.gano ? 0f : 1f;
            _relleno[i].style.scale   = new StyleScale(new Scale(Vector2.one));
            _fogonazo[i].style.opacity = 0f;
        }

        _titulo.text = d.gano ? "Level complete" : "Time's up";
        _titulo.EnableInClassList("resultado__titulo--perdio", !d.gano);

        string[] nombres = { "No rating", "Bronze", "Silver", "Gold" };
        _rating.text = d.gano ? nombres[_numEstrellas] : "";
        _rating.style.color = ColorRating(_numEstrellas);
        _rating.style.display = d.gano ? DisplayStyle.Flex : DisplayStyle.None;

        if (d.nuevoRecord)
        {
            _record.text = "NEW RECORD";
            _record.AddToClassList("resultado__record--nuevo");
        }
        else
        {
            _record.text = "Best: " + d.mejorCubos + " cubes";
            _record.RemoveFromClassList("resultado__record--nuevo");
        }

        _altura.text     = d.alturaMetros.ToString("F2") + " m";
        _alturaMeta.text = "goal " + d.metaMetros.ToString("F1") + " m";
        _cubos.text      = d.cubos.ToString();

        // Solo se enseña lo que de verdad se ganó
        _premioMonedas.text = "+" + d.monedas;
        _premioGemas.text   = "+" + d.gemas;
        _premioMonedas.parent.style.display = d.monedas > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        _premioGemas.parent.style.display   = d.gemas   > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        _filaPremio.style.display = (d.monedas > 0 || d.gemas > 0)
            ? DisplayStyle.Flex : DisplayStyle.None;

        // Tras ganar, el botón grande es seguir; tras perder, reintentar
        bool siguiente = d.gano && d.haySiguienteNivel;
        _siguiente.style.display = siguiente ? DisplayStyle.Flex : DisplayStyle.None;
        _reintentar.EnableInClassList("resultado__boton--principal", !siguiente);
        _reintentar.EnableInClassList("resultado__boton--secundario", siguiente);
        _haySiguiente = siguiente;

        // La barra de arriba arranca en el saldo de ANTES de ganar: lo ganado
        // ya está sumado en EconomiaManager cuando llegamos aquí, así que se
        // resta para poder verlo subir
        var eco = EconomiaManager.Instance;
        _metaMonedas = eco != null ? eco.Monedas : Mathf.Max(0, d.monedas);
        _metaGemas   = eco != null ? eco.Gemas   : Mathf.Max(0, d.gemas);
        _contMonedas = Mathf.Max(0, _metaMonedas - Mathf.Max(0, d.monedas));
        _contGemas   = Mathf.Max(0, _metaGemas   - Mathf.Max(0, d.gemas));
        _saldoMonedas.text = _contMonedas.ToString();
        _saldoGemas.text   = _contGemas.ToString();

        _capa.style.display = DisplayStyle.Flex;

        if (d.gano) _celebracion = StartCoroutine(Celebrar(d));
        else        Rematar();
    }

    // ── Celebración ───────────────────────────────────────────────────────
    //
    // Lo que pedía el jugador: ver que ha ganado. Antes la tarjeta aparecía
    // entera de golpe, con las tres estrellas ya puestas y el premio ya escrito,
    // así que ganar y perder se sentían igual. Ahora:
    //   1. las estrellas caen una a una, con un destello al aterrizar
    //   2. las monedas vuelan de la tarjeta al contador de arriba
    //   3. y solo entonces aparecen los botones
    //
    // Todo con Time.unscaledDeltaTime: el GameOver puede llegar con timeScale
    // a 0 si venimos de un anuncio, y con deltaTime normal la animación se
    // quedaría congelada para siempre.

    private bool _haySiguiente;

    IEnumerator Celebrar(Datos d)
    {
        // Los botones no existen todavía: si estuvieran ahí, el pulgar los
        // pulsaría a media animación sin haber visto nada
        MostrarBotones(false);

        yield return Esperar(0.25f);

        // 1. Las estrellas, una a una
        for (int i = 0; i < _numEstrellas; i++)
        {
            yield return CaerEstrella(i);
            yield return Esperar(0.16f);
        }

        // Sin estrellas no hay nada que rematar con pausa
        if (_numEstrellas > 0) yield return Esperar(0.18f);

        // 2. El premio: primero las monedas, después las gemas
        if (d.monedas > 0)
        {
            yield return Volar(d.monedas, _premioMonedas, _saldoMonedas,
                               Iconos.Icono.Moneda, HudUI.ColorOro, esMoneda: true);
            yield return Esperar(0.12f);
        }
        if (d.gemas > 0)
        {
            yield return Volar(d.gemas, _premioGemas, _saldoGemas,
                               Iconos.Icono.Gema, HudUI.ColorGema, esMoneda: false);
        }

        Rematar();
        _celebracion = null;
    }

    /// <summary>
    /// Cierre de la celebración, y también el atajo cuando el jugador toca la
    /// pantalla: deja todo en su estado final de una vez. Es lo que garantiza
    /// que nunca se quede sin botones, pase lo que pase con la animación.
    /// </summary>
    void Rematar()
    {
        for (int i = 0; i < 3; i++)
        {
            _relleno[i].style.scale    = new StyleScale(new Scale(Vector2.one));
            _relleno[i].style.opacity  = 1f;
            _fogonazo[i].style.opacity = 0f;
        }
        // El contador salta a su valor final de una vez, sin importar cuántas
        // monedas quedaran en el aire
        _contMonedas = _metaMonedas;
        _contGemas   = _metaGemas;
        _saldoMonedas.text = _contMonedas.ToString();
        _saldoGemas.text   = _contGemas.ToString();
        MostrarBotones(true);
    }

    void MostrarBotones(bool v)
    {
        var modo = v ? DisplayStyle.Flex : DisplayStyle.None;
        _siguiente.style.display  = (v && _haySiguiente) ? DisplayStyle.Flex : DisplayStyle.None;
        _reintentar.style.display = modo;
        _tienda.parent.style.display = modo;
    }

    /// <summary>Espera en tiempo real, cortable si el jugador toca la pantalla.</summary>
    IEnumerator Esperar(float segundos)
    {
        float t = 0f;
        while (t < segundos && !_saltar)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
        if (_saltar) Rematar();
    }

    /// <summary>
    /// Una estrella entra desde arriba, grande, y rebota al asentarse. El
    /// destello se enciende justo cuando aterriza, no antes: el ojo lee el
    /// golpe, no la caída.
    /// </summary>
    IEnumerator CaerEstrella(int indice)
    {
        var r = _relleno[indice];
        var f = _fogonazo[indice];

        const float dur = 0.34f;
        float t = 0f;
        while (t < dur && !_saltar)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / dur);

            // De 2.6x a 1x con un rebote corto al final
            float escala = Mathf.Lerp(2.6f, 1f, Suavizar(p));
            if (p > 0.72f) escala += Mathf.Sin((p - 0.72f) / 0.28f * Mathf.PI) * 0.16f;

            r.style.scale   = new StyleScale(new Scale(new Vector2(escala, escala)));
            r.style.opacity = Mathf.Clamp01(p * 2.2f);
            yield return null;
        }

        r.style.scale   = new StyleScale(new Scale(Vector2.one));
        r.style.opacity = 1f;

        if (_saltar) yield break;

        // Destello: crece y se apaga
        float td = 0f;
        const float durD = 0.42f;
        while (td < durD && !_saltar)
        {
            td += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(td / durD);
            f.style.opacity = 1f - p;
            float s = Mathf.Lerp(0.55f, 1.35f, p);
            f.style.scale = new StyleScale(new Scale(new Vector2(s, s)));
            f.MarkDirtyRepaint();
            yield return null;
        }
        f.style.opacity = 0f;
    }

    /// <summary>
    /// Los iconos de premio vuelan de su chip al contador de arriba, y el
    /// contador sube con cada uno que llega — no salta al total. Es la misma
    /// idea que el animador viejo de uGUI, pero dentro del panel de UI Toolkit:
    /// el de uGUI apuntaba al header del juego, que en esta pantalla no existe.
    /// </summary>
    IEnumerator Volar(int cantidad, VisualElement desde, Label contador,
                      Iconos.Icono icono, Color color, bool esMoneda)
    {
        Rect orig = desde.worldBound;
        Rect dest = contador.worldBound;
        if (orig.width < 1f || dest.width < 1f) { Sumar(cantidad, contador, esMoneda); yield break; }

        Vector2 origen  = orig.center - _capa.worldBound.position;
        Vector2 destino = dest.center - _capa.worldBound.position;

        // Ocho iconos como mucho: con 75 monedas no se lanzan 75 objetos
        int piezas = Mathf.Clamp(cantidad, 1, 8);
        int porPieza = cantidad / piezas, resto = cantidad % piezas;

        int enVuelo = 0;
        for (int i = 0; i < piezas; i++)
        {
            int valor = porPieza + (i < resto ? 1 : 0);
            enVuelo++;
            StartCoroutine(UnaPieza(origen, destino, icono, color, () =>
            {
                Sumar(valor, contador, esMoneda);
                enVuelo--;
            }));

            yield return Esperar(0.07f);
            if (_saltar) break;
        }

        // Esperar a las que siguen en el aire, con tope por si algo va mal
        float t = 0f;
        while (enVuelo > 0 && t < 2f && !_saltar)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }
    }

    void Sumar(int cantidad, Label contador, bool esMoneda)
    {
        // Si el jugador ya saltó, Rematar() puso el contador en su valor final:
        // una moneda que aterrice después no debe volver a sumarse
        if (_saltar || cantidad <= 0) return;

        if (esMoneda) { _contMonedas = Mathf.Min(_metaMonedas, _contMonedas + cantidad);
                        contador.text = _contMonedas.ToString(); }
        else          { _contGemas   = Mathf.Min(_metaGemas,   _contGemas   + cantidad);
                        contador.text = _contGemas.ToString(); }

        // Latido del contador: sin esto el número cambia y nadie lo nota
        StartCoroutine(Latir(contador.parent));
    }

    IEnumerator UnaPieza(Vector2 origen, Vector2 destino, Iconos.Icono icono,
                         Color color, System.Action alLlegar)
    {
        var pieza = Iconos.Crear(icono, color, 56f);
        pieza.AddToClassList("resultado__volador");
        pieza.pickingMode = PickingMode.Ignore;
        _capa.Add(pieza);

        // Dispersión: ocho monedas en línea recta parecen una sola
        Vector2 salida = origen + Random.insideUnitCircle * 26f;
        float arco = Random.Range(70f, 150f);

        const float dur = 0.55f;
        float t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / dur);

            Vector2 pos = Vector2.Lerp(salida, destino, Suavizar(p));
            pos.y -= Mathf.Sin(p * Mathf.PI) * arco;   // sube y baja

            pieza.style.left = pos.x - 28f;
            pieza.style.top  = pos.y - 28f;
            pieza.style.scale = new StyleScale(new Scale(Vector2.one * Mathf.Lerp(1.15f, 0.45f, p)));
            yield return null;
        }

        pieza.RemoveFromHierarchy();
        alLlegar?.Invoke();
    }

    IEnumerator Latir(VisualElement el)
    {
        if (el == null) yield break;
        const float dur = 0.2f;
        float t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float s = 1f + 0.22f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / dur));
            el.style.scale = new StyleScale(new Scale(new Vector2(s, s)));
            yield return null;
        }
        el.style.scale = new StyleScale(new Scale(Vector2.one));
    }

    /// <summary>Arranque y frenada suaves (ease-in-out).</summary>
    static float Suavizar(float p) => p * p * (3f - 2f * p);

    static Color ColorRating(int estrellas) => estrellas switch
    {
        3 => new Color(1f,    0.84f, 0.20f),
        2 => new Color(0.80f, 0.84f, 0.88f),
        1 => new Color(0.85f, 0.58f, 0.32f),
        _ => new Color(0.55f, 0.58f, 0.68f),
    };

    /// <summary>
    /// Una estrella de cinco puntas. El hueco va solo con el contorno y la
    /// ganada rellena: así el número se cuenta de un vistazo, que es lo que no
    /// se podía hacer cuando las tres se pintaban siempre iguales.
    /// </summary>
    void DibujarEstrella(MeshGenerationContext ctx, bool relleno, int indice)
    {
        // El relleno de una estrella que no se ganó no se pinta nunca: se deja
        // el hueco a la vista, que es justo lo que el jugador tiene que ver
        if (relleno && indice >= _numEstrellas) return;

        Rect r = ctx.visualElement.contentRect;
        if (r.width < 8f || r.height < 8f) return;

        float radio = Mathf.Min(r.width, r.height) * 0.5f - 2f;
        var centro  = new Vector2(r.width * 0.5f, r.height * 0.5f);

        var p = ctx.painter2D;
        p.BeginPath();
        for (int i = 0; i < 10; i++)
        {
            // Alterna punta y valle: diez vértices, empezando arriba
            float rad = (i % 2 == 0) ? radio : radio * 0.42f;
            float ang = -90f + i * 36f;
            var v = centro + new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad) * rad,
                                         Mathf.Sin(ang * Mathf.Deg2Rad) * rad);
            if (i == 0) p.MoveTo(v); else p.LineTo(v);
        }
        p.ClosePath();

        if (relleno)
        {
            p.fillColor = ColorRating(_numEstrellas);
            p.Fill();
        }
        else
        {
            p.strokeColor = new Color(1f, 1f, 1f, 0.22f);
            p.lineWidth   = 2.5f;
            p.Stroke();
        }
    }

    /// <summary>
    /// El golpe de luz del aterrizaje: rayos que salen del centro. Dibujados,
    /// no una imagen, por lo mismo que el resto de iconos del juego — pesan
    /// cero y escalan sin pixelarse.
    /// </summary>
    void DibujarFogonazo(MeshGenerationContext ctx)
    {
        Rect r = ctx.visualElement.contentRect;
        if (r.width < 8f || r.height < 8f) return;

        var centro = new Vector2(r.width * 0.5f, r.height * 0.5f);
        float largo = Mathf.Min(r.width, r.height) * 0.5f;

        var p = ctx.painter2D;
        p.strokeColor = ColorRating(_numEstrellas);
        p.lineWidth   = 5f;

        // Doce rayos alternando corto y largo, para que no parezca una rueda
        for (int i = 0; i < 12; i++)
        {
            float ang = i * 30f * Mathf.Deg2Rad;
            var dir   = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
            float r0  = largo * 0.42f;
            float r1  = largo * ((i % 2 == 0) ? 0.95f : 0.68f);

            p.BeginPath();
            p.MoveTo(centro + dir * r0);
            p.LineTo(centro + dir * r1);
            p.Stroke();
        }
    }
}
