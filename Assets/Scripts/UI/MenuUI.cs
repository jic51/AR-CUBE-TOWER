using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// El menú principal, en UI Toolkit.
///
/// Era la última pantalla que seguía siendo la original de uGUI, y se notaba:
/// el jugador abría el juego, veía una pantalla con unos colores y una
/// tipografía, y al entrar a jugar se encontraba otra distinta. La primera
/// pantalla es la que dice de qué va el producto, así que era justo la peor
/// donde dejar la interfaz vieja.
///
/// Lo que cambia, además del aspecto:
///   · El botón grande abre la LISTA de niveles, no la última partida. El
///     jugador ve su progreso y sus estrellas antes de entrar, que es el
///     momento en que decide si sigue jugando.
///   · Los recursos viven aquí, en la propia pantalla. Antes había que
///     encender el header viejo de uGUI solo para el bonus diario, y quedaba
///     flotando con otro estilo sobre el menú.
///   · El nombre y el avatar se enseñan pero no se editan aquí: se tocan y se
///     abre Ajustes. Un solo campo de texto en todo el juego, y en la pantalla
///     donde un fallo del teclado no impide jugar.
/// </summary>
public class MenuUI : MonoBehaviour
{
    private static MenuUI _instancia;

    private VisualElement _capa, _avatar, _saldos;
    private Label _nombre, _racha, _version;
    private Label _monedas, _gemas, _vidas;
    private Button _jugar;

    // ── API ───────────────────────────────────────────────────────────────

    public static void Abrir()
    {
        var m = Instancia();
        m.RefrescarDatos();
        m._capa.style.display = DisplayStyle.Flex;
        m._capa.BringToFront();
    }

    public static void Cerrar()
    {
        if (_instancia != null) _instancia._capa.style.display = DisplayStyle.None;
    }

    /// <summary>¿Está el menú a la vista? Lo usa el bonus diario.</summary>
    public static bool Visible =>
        _instancia != null && _instancia._capa.style.display != DisplayStyle.None;

    /// <summary>
    /// Adónde vuelan las monedas del bonus diario mientras el menú está
    /// abierto. Sin esto iban al header viejo, que estaba apagado, así que el
    /// bonus se sumaba sin que se viera nada.
    /// </summary>
    public static Vector2? PuntoMonedas() => Punto(_instancia?._monedas);
    public static Vector2? PuntoGemas()   => Punto(_instancia?._gemas);

    static Vector2? Punto(VisualElement el)
    {
        if (!Visible) return null;
        return CapaUI.PuntoPantalla(el);
    }

    /// <summary>Repinta los contadores. La llama EconomiaManager al cambiar algo.</summary>
    public static void Refrescar()
    {
        if (_instancia != null && Visible) _instancia.RefrescarDatos();
    }

    static MenuUI Instancia()
    {
        if (_instancia != null) return _instancia;
        var go = new GameObject("MenuUI");
        DontDestroyOnLoad(go);
        _instancia = go.AddComponent<MenuUI>();
        _instancia.Construir();
        return _instancia;
    }

    // ── Construcción ──────────────────────────────────────────────────────

    void Construir()
    {
        _capa = CapaUI.NuevaCapa("capa-menu");
        _capa.AddToClassList("capa-menu");

        // Fondo propio y opaco: en el menú no hay nada de AR que enseñar, y la
        // cámara se queda apagada hasta que empieza una partida
        var fondo = new VisualElement { pickingMode = PickingMode.Position };
        fondo.AddToClassList("menu__fondo");
        _capa.Add(fondo);

        // ── Barra de recursos ─────────────────────────────────────────────
        _saldos = new VisualElement { pickingMode = PickingMode.Ignore };
        _saldos.AddToClassList("menu__saldos");
        _monedas = Chip(_saldos, Iconos.Icono.Moneda,  HudUI.ColorOro);
        _gemas   = Chip(_saldos, Iconos.Icono.Gema,    HudUI.ColorGema);
        _vidas   = Chip(_saldos, Iconos.Icono.Corazon, HudUI.ColorVida);
        fondo.Add(_saldos);

        // ── Perfil: avatar + nombre, que abren Ajustes ────────────────────
        var perfil = new Button(() => AjustesUI.Abrir());
        perfil.AddToClassList("menu__perfil");
        fondo.Add(perfil);

        _avatar = new VisualElement { pickingMode = PickingMode.Ignore };
        _avatar.AddToClassList("menu__avatar");
        perfil.Add(_avatar);

        var textos = new VisualElement { pickingMode = PickingMode.Ignore };
        textos.AddToClassList("menu__perfil-textos");
        _nombre = new Label("Builder") { pickingMode = PickingMode.Ignore };
        _nombre.AddToClassList("menu__nombre");
        _racha  = new Label("") { pickingMode = PickingMode.Ignore };
        _racha.AddToClassList("menu__racha");
        textos.Add(_nombre);
        textos.Add(_racha);
        perfil.Add(textos);

        // ── Título ────────────────────────────────────────────────────────
        var centro = new VisualElement { pickingMode = PickingMode.Ignore };
        centro.AddToClassList("menu__centro");
        fondo.Add(centro);

        var marca = new VisualElement { pickingMode = PickingMode.Ignore };
        marca.AddToClassList("menu__marca");
        marca.Add(Iconos.Crear(Iconos.Icono.Cubo, HudUI.ColorOro, 96f));
        centro.Add(marca);

        var t1 = new Label("AR CUBE") { pickingMode = PickingMode.Ignore };
        t1.AddToClassList("menu__titulo");
        centro.Add(t1);

        var t2 = new Label("TOWER") { pickingMode = PickingMode.Ignore };
        t2.AddToClassList("menu__titulo");
        t2.AddToClassList("menu__titulo--acento");
        centro.Add(t2);

        // ── Acciones ──────────────────────────────────────────────────────
        var acciones = new VisualElement { pickingMode = PickingMode.Ignore };
        acciones.AddToClassList("menu__acciones");
        fondo.Add(acciones);

        // El botón grande abre la lista, no la última partida: el jugador ve
        // dónde va antes de entrar
        _jugar = new Button(() => LevelManager.Instance?.MostrarSeleccionNivelDesdeMenu())
        {
            text = "PLAY"
        };
        _jugar.AddToClassList("menu__jugar");
        acciones.Add(_jugar);

        var fila = new VisualElement { pickingMode = PickingMode.Ignore };
        fila.AddToClassList("menu__fila");
        BotonIcono(fila, Iconos.Icono.Bolsa,     "Store",    () => TiendaUI.Abrir());
        BotonIcono(fila, Iconos.Icono.Engranaje, "Settings",  () => AjustesUI.Abrir());
        acciones.Add(fila);

        _version = new Label("") { pickingMode = PickingMode.Ignore };
        _version.AddToClassList("menu__version");
        fondo.Add(_version);

        // Si el jugador abre el juego y el bonus diario cae antes de haber
        // jugado nunca, HudUI todavía no existe y nadie ha dicho adónde vuelan
        // las monedas. Se apunta aquí para que el bonus se vea desde el primer
        // día; cuando HudUI se construya, sobrescribe con su cadena completa.
        AnimadorMonedas.ObjetivoMonedasPantalla ??= PuntoMonedas;
        AnimadorMonedas.ObjetivoGemasPantalla   ??= PuntoGemas;

        _capa.style.display = DisplayStyle.None;
    }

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

    static void BotonIcono(VisualElement padre, Iconos.Icono icono, string texto,
                           System.Action accion)
    {
        var b = new Button(accion);
        b.AddToClassList("menu__boton");
        b.Add(Iconos.Crear(icono, HudUI.ColorPlomo, 34f));

        var l = new Label(texto) { pickingMode = PickingMode.Ignore };
        l.AddToClassList("menu__boton-texto");
        b.Add(l);

        padre.Add(b);
    }

    // ── Datos ─────────────────────────────────────────────────────────────

    // Último valor pintado, para no repintar en cada fotograma
    private int _ultMonedas = -1, _ultGemas = -1, _ultVidas = -1;

    /// <summary>
    /// El bonus diario llega con monedas volando, y el contador tiene que subir
    /// con ellas. AnimadorMonedas lleva esa cuenta en PlayerHeaderUI (lo ya
    /// sumado menos lo que sigue en el aire), así que se lee de ahí en vez de
    /// del saldo real, que saltaría al total antes de que llegue la primera.
    /// </summary>
    void Update()
    {
        if (_capa == null || _capa.style.display == DisplayStyle.None) return;
        if (EconomiaManager.Instance == null) return;

        int m = PlayerHeaderUI.MonedasMostradas;
        int g = PlayerHeaderUI.GemasMostradas;
        int v = EconomiaManager.Instance.Vidas;
        if (m == _ultMonedas && g == _ultGemas && v == _ultVidas) return;

        _ultMonedas = m; _ultGemas = g; _ultVidas = v;
        _monedas.text = m.ToString();
        _gemas.text   = g.ToString();
        _vidas.text   = v + "/" + EconomiaManager.MAX_VIDAS;
    }

    void RefrescarDatos()
    {
        var eco = EconomiaManager.Instance;
        if (eco != null)
        {
            _ultMonedas = PlayerHeaderUI.MonedasMostradas;
            _ultGemas   = PlayerHeaderUI.GemasMostradas;
            _ultVidas   = eco.Vidas;
            _monedas.text = _ultMonedas.ToString();
            _gemas.text   = _ultGemas.ToString();
            _vidas.text   = _ultVidas + "/" + EconomiaManager.MAX_VIDAS;
        }

        var datos = GameManager.Instance?.GetDatos();
        if (datos != null)
        {
            _nombre.text = string.IsNullOrEmpty(datos.nombreUsuario)
                         ? "Builder" : datos.nombreUsuario;

            // La racha solo se enseña si de verdad hay racha: "day 1" todos los
            // días es ruido, y encima desanima
            bool hayRacha = datos.rachaDias > 1;
            _racha.text = hayRacha ? datos.rachaDias + "-day streak" : "";
            _racha.style.display = hayRacha ? DisplayStyle.Flex : DisplayStyle.None;

            PintarAvatar(datos.avatarId);
        }

        _version.text = "v" + Application.version;
    }

    /// <summary>
    /// El avatar sigue siendo un Sprite del catálogo de la escena: son dibujos
    /// que el usuario ya tenía hechos y no hay por qué rehacerlos con Painter2D.
    /// Si el catálogo no está asignado queda el círculo gris, que es feo pero no
    /// rompe nada: el botón del perfil sigue abriendo Ajustes.
    /// </summary>
    void PintarAvatar(int id)
    {
        var catalogo = GameManager.Instance?.catalogoAvatares;
        if (catalogo == null || catalogo.Length == 0) return;

        var sprite = catalogo[Mathf.Clamp(id, 0, catalogo.Length - 1)];
        if (sprite != null) _avatar.style.backgroundImage = new StyleBackground(sprite);
    }
}
