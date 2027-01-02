using System;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Interfaz de la fase de colocación (setup) en UI Toolkit: el mensaje guía de
/// arriba y el botón de anclar de abajo.
///
/// Lo que arregla del setup viejo (video del 2026-12-29, V19 y V20):
///   · El botón ANCHOR era pequeño, rojo y estaba en una esquina. Es la acción
///     que abre la partida, en el único momento en que el jugador todavía no
///     sabe qué hacer, y había que buscarlo. Ahora es ancho, dorado —el color
///     de acción principal del juego—, va abajo y en el centro, y late para que
///     no haya que buscarlo.
///   · El mensaje guía era un TextMeshPro suelto sobre la cámara. Ahora va en
///     una píldora translúcida, que se lee igual sobre una pared blanca que
///     sobre una alfombra oscura.
///
/// Cuidado con los toques: en AR la capa NO puede capturarlos (lo dice
/// <see cref="CapaUI"/>), solo el botón. Y como SetupFase mueve la plataforma
/// con el toque, necesita saber si el dedo cayó sobre el botón: para eso está
/// <see cref="TocaBoton"/>, porque el EventSystem de uGUI no ve esta capa.
/// </summary>
public class SetupUI : MonoBehaviour
{
    private static SetupUI _instancia;

    private VisualElement _capa, _pildora;
    private Label         _texto;
    private Button        _anclar, _pausa;
    private Action        _alAnclar;
    private bool          _botonVisible;

    // ── API ───────────────────────────────────────────────────────────────

    /// <summary>Mensaje guía de arriba. Cadena vacía o null lo oculta.</summary>
    public static void Guia(string texto)
    {
        if (string.IsNullOrEmpty(texto))
        {
            if (_instancia != null) _instancia._pildora.style.display = DisplayStyle.None;
            return;
        }
        var s = Instancia();
        s._texto.text = texto;
        s._pildora.style.display = DisplayStyle.Flex;
        s._capa.style.display    = DisplayStyle.Flex;
    }

    /// <summary>Muestra u oculta el botón de anclar. alPulsar solo hace falta al mostrarlo.</summary>
    public static void MostrarAnclar(bool visible, Action alPulsar = null)
    {
        if (!visible)
        {
            if (_instancia == null) return;
            _instancia._botonVisible = false;
            _instancia._anclar.style.display = DisplayStyle.None;
            return;
        }

        var s = Instancia();
        s._alAnclar     = alPulsar;
        s._botonVisible = true;
        s._anclar.style.display = DisplayStyle.Flex;
        s._capa.style.display   = DisplayStyle.Flex;
    }

    /// <summary>Se acabó el setup: fuera mensaje y botón.</summary>
    public static void Ocultar()
    {
        if (_instancia == null) return;      // nunca crea la instancia al cerrar
        _instancia._botonVisible = false;
        // Cada pieza por separado, no solo la capa: si solo se ocultara la
        // capa, el siguiente mensaje guía la volvería a mostrar y con ella
        // reaparecería el botón de anclar sin que haya plataforma todavía
        _instancia._pildora.style.display = DisplayStyle.None;
        _instancia._anclar.style.display  = DisplayStyle.None;
        _instancia._capa.style.display    = DisplayStyle.None;
    }

    /// <summary>
    /// ¿Ese punto de pantalla cae sobre alguno de los botones del setup?
    /// SetupFase lo pregunta antes de arrastrar la plataforma: sin esto, el
    /// mismo toque que pulsa ANCHOR o PAUSA la mueve a los pies del jugador.
    /// El EventSystem de uGUI no ve esta capa, de ahí que haya que calcularlo.
    /// </summary>
    public static bool TocaBoton(Vector2 posPantalla)
    {
        var s = _instancia;
        if (s == null || s._capa == null) return false;
        if (s._capa.resolvedStyle.display == DisplayStyle.None) return false;

        return (s._botonVisible && Dentro(s._anclar, posPantalla))
            || Dentro(s._pausa, posPantalla);
    }

    /// <summary>
    /// Rectángulo del elemento, pasado a coordenadas de PANTALLA. Es la misma
    /// cuenta de <see cref="CapaUI.PuntoPantalla"/>, con un margen de regalo
    /// porque el dedo tapa el botón y nadie acierta al píxel.
    /// </summary>
    static bool Dentro(VisualElement el, Vector2 posPantalla)
    {
        if (el?.panel == null) return false;
        if (el.resolvedStyle.display == DisplayStyle.None) return false;

        VisualElement raiz = el.panel.visualTree;
        float ancho = raiz.resolvedStyle.width, alto = raiz.resolvedStyle.height;
        if (ancho < 1f || alto < 1f) return false;

        Rect r = el.worldBound;              // coordenadas del panel, con Y hacia ABAJO
        if (r.width < 1f || r.height < 1f) return false;

        float ex = Screen.width / ancho, ey = Screen.height / alto;
        const float margen = 40f;            // píxeles de pantalla

        // Al pasar a coordenadas de pantalla la Y se invierte, así que el borde
        // inferior del elemento en el panel es el superior en pantalla
        float x0 = r.xMin * ex - margen;
        float x1 = r.xMax * ex + margen;
        float y0 = Screen.height - r.yMax * ey - margen;
        float y1 = Screen.height - r.yMin * ey + margen;

        return posPantalla.x >= x0 && posPantalla.x <= x1
            && posPantalla.y >= y0 && posPantalla.y <= y1;
    }

    static SetupUI Instancia()
    {
        if (_instancia != null) return _instancia;
        var go = new GameObject("SetupUI");
        DontDestroyOnLoad(go);
        _instancia = go.AddComponent<SetupUI>();
        _instancia.Construir();
        return _instancia;
    }

    // ── Construcción ──────────────────────────────────────────────────────

    void Construir()
    {
        // Sin clase propia: la capa no necesita reposicionarse, cada pieza se
        // coloca sola sobre el `.capa-pantalla` que ya trae NuevaCapa
        _capa = CapaUI.NuevaCapa("capa-setup");

        _pildora = new VisualElement { pickingMode = PickingMode.Ignore };
        _pildora.AddToClassList("setup__guia");
        _texto = new Label("") { pickingMode = PickingMode.Ignore };
        _texto.AddToClassList("setup__guia-texto");
        _pildora.Add(_texto);
        _capa.Add(_pildora);

        // Los dos únicos elementos de la capa que capturan toques
        _anclar = new Button(() => _alAnclar?.Invoke()) { text = "ANCHOR HERE" };
        _anclar.AddToClassList("setup__anclar");
        _capa.Add(_anclar);

        // Sin esto, si el teléfono no encontraba superficie el jugador quedaba
        // atrapado en el setup y solo podía matar la app
        _pausa = new Button(() => GameManager.Instance?.BotonPausar());
        _pausa.AddToClassList("setup__pausa");
        _pausa.tooltip = "Pause";
        var ico = new VisualElement { pickingMode = PickingMode.Ignore };
        ico.AddToClassList("hud__pausa-icono");   // el mismo icono que en partida
        _pausa.Add(ico);
        _capa.Add(_pausa);

        _pildora.style.display = DisplayStyle.None;
        _anclar.style.display  = DisplayStyle.None;
        _capa.style.display    = DisplayStyle.None;
    }

    void Update()
    {
        if (!_botonVisible || _anclar == null) return;

        // Late despacio. El botón viejo no se encontraba; este tiene que cantar
        // sin llegar a molestar mientras se coloca la plataforma.
        float p = 1f + 0.035f * Mathf.Sin(Time.unscaledTime * 3.2f);
        _anclar.style.scale = new StyleScale(new Scale(new Vector2(p, p)));
    }
}
