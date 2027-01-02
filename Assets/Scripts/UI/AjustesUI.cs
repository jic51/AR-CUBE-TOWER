using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Ajustes, en UI Toolkit. Sustituye al PanelConfiguracion de uGUI.
///
/// Aquí vive lo único editable del perfil: el nombre y el avatar. Se decidió
/// así el 2027-01-02 en vez de dejarlo en el menú porque los campos de texto de
/// UI Toolkit abren el teclado de Android por una vía distinta a la de uGUI, y
/// si eso falla en algún teléfono es mejor que el fallo caiga en una pantalla
/// secundaria y no en la primera que se ve al abrir el juego.
///
/// El selector de avatar también está aquí dentro, y no se reutiliza el
/// AvatarPickerUI viejo: ese es uGUI, y el Canvas queda POR DEBAJO del panel de
/// UI Toolkit (sortingOrder 100), así que se habría abierto invisible.
///
/// Privacidad y términos abren la landing, que ya las tiene publicadas. Las
/// tiendas de aplicaciones exigen que sean accesibles desde dentro de la app.
/// </summary>
public class AjustesUI : MonoBehaviour
{
    private static AjustesUI _instancia;

    private VisualElement _capa, _avatares, _confirmar;
    private TextField     _nombre;
    private Label         _estadoSonido, _estadoVibracion;

    private const string URL_PRIVACIDAD = "https://jic51.github.io/AR-CUBE-TOWER/privacy.html";
    private const string URL_TERMINOS   = "https://jic51.github.io/AR-CUBE-TOWER/terms.html";

    // Las mismas claves que usaba PanelConfiguracion: si se cambiaran, el
    // jugador que ya había apagado el sonido se lo encontraría encendido
    private const string KEY_SONIDO    = "cfg_sonido";
    private const string KEY_VIBRACION = "cfg_vibracion";

    public static bool SonidoActivo    => PlayerPrefs.GetInt(KEY_SONIDO, 1)    == 1;
    public static bool VibracionActiva => PlayerPrefs.GetInt(KEY_VIBRACION, 1) == 1;

    /// <summary>
    /// Aplica las preferencias guardadas. Se llama al arrancar, porque si no el
    /// sonido vuelve encendido en cada sesión por mucho que el jugador lo apague.
    /// </summary>
    public static void AplicarPreferencias()
    {
        AudioListener.pause = !SonidoActivo;
    }

    // ── API ───────────────────────────────────────────────────────────────

    public static void Abrir()
    {
        var a = Instancia();
        a.Refrescar();
        a._capa.style.display = DisplayStyle.Flex;
        a._capa.BringToFront();
    }

    public static void Cerrar()
    {
        if (_instancia == null) return;
        _instancia.GuardarNombre();
        _instancia.OcultarConfirmacion();
        _instancia._capa.style.display = DisplayStyle.None;
    }

    static AjustesUI Instancia()
    {
        if (_instancia != null) return _instancia;
        var go = new GameObject("AjustesUI");
        DontDestroyOnLoad(go);
        _instancia = go.AddComponent<AjustesUI>();
        _instancia.Construir();
        return _instancia;
    }

    // ── Construcción ──────────────────────────────────────────────────────

    void Construir()
    {
        _capa = CapaUI.NuevaCapa("capa-ajustes");
        _capa.AddToClassList("capa-ajustes");

        var fondo = new VisualElement { pickingMode = PickingMode.Position };
        fondo.AddToClassList("ajustes__fondo");
        _capa.Add(fondo);

        // Cabecera con el botón de volver
        var cabecera = new VisualElement { pickingMode = PickingMode.Ignore };
        cabecera.AddToClassList("ajustes__cabecera");
        fondo.Add(cabecera);

        var volver = new Button(Cerrar) { text = "←" };
        volver.AddToClassList("ajustes__volver");
        cabecera.Add(volver);

        var titulo = new Label("SETTINGS") { pickingMode = PickingMode.Ignore };
        titulo.AddToClassList("ajustes__titulo");
        cabecera.Add(titulo);

        var scroll = new ScrollView(ScrollViewMode.Vertical);
        scroll.AddToClassList("ajustes__scroll");
        // Igual que en la tienda: sin esto la lista se queda donde la suelta el
        // dedo, que es el fallo V27
        scroll.touchScrollBehavior = ScrollView.TouchScrollBehavior.Elastic;
        fondo.Add(scroll);

        // ── Perfil ────────────────────────────────────────────────────────
        Seccion(scroll, "PROFILE");

        // isDelayed: sin esto el valor cambia en CADA pulsación y se guardaría
        // en disco letra por letra. Así solo cambia al confirmar o salir.
        _nombre = new TextField { maxLength = 16, isDelayed = true };
        _nombre.AddToClassList("ajustes__nombre");
        // Se guarda al salir del campo y también en cuanto el valor se confirma:
        // en móvil la gente cierra el teclado tocando fuera, sin pulsar nada
        _nombre.RegisterCallback<BlurEvent>(_ => GuardarNombre());
        _nombre.RegisterValueChangedCallback(_ => GuardarNombre());
        Fila(scroll, "Name", _nombre);

        _avatares = new VisualElement { pickingMode = PickingMode.Ignore };
        _avatares.AddToClassList("ajustes__avatares");
        Fila(scroll, "Avatar", _avatares);

        // ── Opciones ──────────────────────────────────────────────────────
        Seccion(scroll, "OPTIONS");
        _estadoSonido    = Interruptor(scroll, "Sound",     KEY_SONIDO,    v => AudioListener.pause = !v);
        _estadoVibracion = Interruptor(scroll, "Vibration", KEY_VIBRACION, null);

        // ── Información ───────────────────────────────────────────────────
        Seccion(scroll, "ABOUT");
        Enlace(scroll, "Privacy policy",  URL_PRIVACIDAD);
        Enlace(scroll, "Terms of use",    URL_TERMINOS);

        var version = new Label("Version " + Application.version) { pickingMode = PickingMode.Ignore };
        version.AddToClassList("ajustes__version");
        scroll.Add(version);

        // ── Zona peligrosa ────────────────────────────────────────────────
        var borrar = new Button(MostrarConfirmacion) { text = "Delete all progress" };
        borrar.AddToClassList("ajustes__borrar");
        scroll.Add(borrar);

        ConstruirConfirmacion();

        _capa.style.display = DisplayStyle.None;
    }

    /// <summary>
    /// Confirmación de borrado. En su propia capa sobre todo lo demás, porque
    /// es la única acción del juego que no tiene vuelta atrás.
    /// </summary>
    void ConstruirConfirmacion()
    {
        _confirmar = new VisualElement { pickingMode = PickingMode.Position };
        _confirmar.AddToClassList("ajustes__velo");
        _capa.Add(_confirmar);

        var tarjeta = new VisualElement { pickingMode = PickingMode.Ignore };
        tarjeta.AddToClassList("ajustes__dialogo");
        _confirmar.Add(tarjeta);

        var t = new Label("Delete everything?") { pickingMode = PickingMode.Ignore };
        t.AddToClassList("ajustes__dialogo-titulo");
        tarjeta.Add(t);

        var d = new Label("Your levels, stars, coins and gems will be gone. " +
                          "This cannot be undone.") { pickingMode = PickingMode.Ignore };
        d.AddToClassList("ajustes__dialogo-texto");
        tarjeta.Add(d);

        // Cancelar primero y destacado: el botón que se pulsa sin mirar tiene
        // que ser el que no rompe nada
        var cancelar = new Button(OcultarConfirmacion) { text = "Keep my progress" };
        cancelar.AddToClassList("ajustes__dialogo-boton");
        cancelar.AddToClassList("ajustes__dialogo-boton--seguro");
        tarjeta.Add(cancelar);

        var si = new Button(BorrarTodo) { text = "Delete" };
        si.AddToClassList("ajustes__dialogo-boton");
        si.AddToClassList("ajustes__dialogo-boton--peligro");
        tarjeta.Add(si);

        _confirmar.style.display = DisplayStyle.None;
    }

    // ── Piezas ────────────────────────────────────────────────────────────

    static void Seccion(VisualElement padre, string texto)
    {
        var l = new Label(texto) { pickingMode = PickingMode.Ignore };
        l.AddToClassList("ajustes__seccion");
        padre.Add(l);
    }

    /// <summary>Fila de etiqueta a la izquierda y control a la derecha.</summary>
    static void Fila(VisualElement padre, string etiqueta, VisualElement control)
    {
        var fila = new VisualElement { pickingMode = PickingMode.Ignore };
        fila.AddToClassList("ajustes__fila");

        var l = new Label(etiqueta) { pickingMode = PickingMode.Ignore };
        l.AddToClassList("ajustes__etiqueta");
        fila.Add(l);
        fila.Add(control);

        padre.Add(fila);
    }

    /// <summary>
    /// Interruptor de encendido/apagado. No se usa el Toggle de UI Toolkit
    /// porque su casilla es diminuta para un dedo y no se puede estilar bien:
    /// esto es un botón entero que dice ON u OFF.
    /// </summary>
    static Label Interruptor(VisualElement padre, string etiqueta, string clave,
                             System.Action<bool> alCambiar)
    {
        var estado = new Label() { pickingMode = PickingMode.Ignore };
        estado.AddToClassList("ajustes__estado");

        void Pintar(bool v)
        {
            estado.text = v ? "ON" : "OFF";
            estado.EnableInClassList("ajustes__estado--on", v);
        }
        Pintar(PlayerPrefs.GetInt(clave, 1) == 1);

        var boton = new Button(() =>
        {
            bool nuevo = PlayerPrefs.GetInt(clave, 1) == 0;   // invierte
            PlayerPrefs.SetInt(clave, nuevo ? 1 : 0);
            PlayerPrefs.Save();
            Pintar(nuevo);
            alCambiar?.Invoke(nuevo);
        });
        boton.AddToClassList("ajustes__interruptor");
        boton.Add(estado);

        Fila(padre, etiqueta, boton);
        return estado;
    }

    static void Enlace(VisualElement padre, string texto, string url)
    {
        var b = new Button(() => Application.OpenURL(url)) { text = texto };
        b.AddToClassList("ajustes__enlace");
        padre.Add(b);
    }

    // ── Datos ─────────────────────────────────────────────────────────────

    void Refrescar()
    {
        var datos = GameManager.Instance?.GetDatos();
        if (datos != null)
            _nombre.SetValueWithoutNotify(
                string.IsNullOrEmpty(datos.nombreUsuario) ? "Builder" : datos.nombreUsuario);

        PintarAvatares(datos?.avatarId ?? 0);

        _estadoSonido.text    = SonidoActivo    ? "ON" : "OFF";
        _estadoSonido.EnableInClassList("ajustes__estado--on", SonidoActivo);
        _estadoVibracion.text = VibracionActiva ? "ON" : "OFF";
        _estadoVibracion.EnableInClassList("ajustes__estado--on", VibracionActiva);
    }

    void PintarAvatares(int elegido)
    {
        var catalogo = GameManager.Instance?.catalogoAvatares;
        _avatares.Clear();
        if (catalogo == null || catalogo.Length == 0) return;

        for (int i = 0; i < catalogo.Length; i++)
        {
            if (catalogo[i] == null) continue;
            int indice = i;

            var b = new Button(() =>
            {
                GameManager.Instance?.SeleccionarAvatar(indice);
                PintarAvatares(indice);
                MenuUI.Refrescar();
            });
            b.AddToClassList("ajustes__avatar");
            b.EnableInClassList("ajustes__avatar--elegido", i == elegido);
            b.style.backgroundImage = new StyleBackground(catalogo[i]);
            _avatares.Add(b);
        }
    }

    void GuardarNombre()
    {
        var datos = GameManager.Instance?.GetDatos();
        if (datos == null) return;

        string nuevo = (_nombre.value ?? "").Trim();
        // Un nombre vacío dejaba la barra del menú en blanco y parecía un fallo
        if (nuevo.Length == 0) { _nombre.SetValueWithoutNotify(datos.nombreUsuario); return; }
        if (nuevo == datos.nombreUsuario) return;

        datos.nombreUsuario = nuevo;
        SaveSystem.Guardar(datos);
        MenuUI.Refrescar();
    }

    // ── Borrado ───────────────────────────────────────────────────────────

    void MostrarConfirmacion()
    {
        _confirmar.style.display = DisplayStyle.Flex;
        _confirmar.BringToFront();
    }

    void OcultarConfirmacion()
    {
        if (_confirmar != null) _confirmar.style.display = DisplayStyle.None;
    }

    void BorrarTodo()
    {
        string ruta = System.IO.Path.Combine(Application.persistentDataPath, "jugador.json");
        if (System.IO.File.Exists(ruta)) System.IO.File.Delete(ruta);
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        Cerrar();

        // Recargar la escena para empezar de cero, igual que hacía el panel
        // viejo. Hay que soltar el ancla AR antes de que muera su manager.
        AnclaTorre.Liberar();
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
