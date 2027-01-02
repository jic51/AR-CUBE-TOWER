using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Selección de nivel en UI Toolkit.
///
/// Lo que arregla de la lista vieja (vista en el video del 2026-12-29, V13):
///   · Los nombres se dibujaban FUERA de su caja. El prefab venía con 90 de
///     alto y LevelManager le forzaba 150 por LayoutElement; los textos, con
///     anclas fijas al rect original, se quedaban donde estaban. Aquí no hay
///     prefab ni anclas: cada fila se mide sola por su contenido.
///   · El texto se partía a media palabra ("[EFFICIEN CY]"). La etiqueta va
///     ahora en su propia píldora, que no se encoge.
///   · Las estrellas eran cuadrados grises — faltaba asignar sprites en el
///     Inspector. Se dibujan con Painter2D, como en la pantalla de resultado.
///   · Los colores no eran los del juego. Salen del tema, como el resto.
///
/// La lógica no cambia: al tocar una fila se llama a
/// <see cref="LevelManager.SeleccionarNivel"/>, que es quien sabe arrancar.
/// </summary>
public class NivelesUI : MonoBehaviour
{
    private static NivelesUI _instancia;

    private VisualElement _capa, _fondo, _lista;
    private ScrollView    _scroll;
    private Label         _saldoMonedas, _saldoGemas, _saldoVidas;
    private bool          _abierta;

    public static bool Abierta => _instancia != null && _instancia._abierta;

    // ── API ───────────────────────────────────────────────────────────────

    public static void Abrir(int nivelMaxDesbloqueado)
    {
        var n = Instancia();
        n._abierta = true;
        n._capa.style.display = DisplayStyle.Flex;
        n._capa.BringToFront();   // las capas se apilan por orden de creación
        n.Refrescar(nivelMaxDesbloqueado);
    }

    public static void Cerrar()
    {
        if (_instancia == null) return;
        _instancia._abierta = false;
        _instancia._capa.style.display = DisplayStyle.None;
    }

    static NivelesUI Instancia()
    {
        if (_instancia != null) return _instancia;
        var go = new GameObject("NivelesUI");
        DontDestroyOnLoad(go);
        _instancia = go.AddComponent<NivelesUI>();
        _instancia.Construir();
        return _instancia;
    }

    // ── Construcción ──────────────────────────────────────────────────────

    void Construir()
    {
        _capa = CapaUI.NuevaCapa("capa-niveles");

        // Captura los toques: detrás hay menú de uGUI que no debe recibirlos
        _fondo = new VisualElement { pickingMode = PickingMode.Position };
        _fondo.AddToClassList("niveles");
        _capa.Add(_fondo);

        var cabecera = new VisualElement { pickingMode = PickingMode.Ignore };
        cabecera.AddToClassList("niveles__cabecera");

        var volver = new Button(Cerrar) { text = "‹" };
        volver.AddToClassList("niveles__volver");
        cabecera.Add(volver);

        var titulo = new Label("Select a Level") { pickingMode = PickingMode.Ignore };
        titulo.AddToClassList("niveles__titulo");
        cabecera.Add(titulo);

        // El menú principal no enseña recursos (V5): al menos aquí se ven
        var saldos = new VisualElement { pickingMode = PickingMode.Ignore };
        saldos.AddToClassList("niveles__saldos");
        _saldoMonedas = Chip(saldos, Iconos.Icono.Moneda,  HudUI.ColorOro);
        _saldoGemas   = Chip(saldos, Iconos.Icono.Gema,    HudUI.ColorGema);
        _saldoVidas   = Chip(saldos, Iconos.Icono.Corazon, HudUI.ColorVida);
        cabecera.Add(saldos);
        _fondo.Add(cabecera);

        _scroll = new ScrollView(ScrollViewMode.Vertical);
        // Vuelve a su sitio al soltar. Por defecto la lista se queda donde la
        // deja el dedo, aunque sea fuera de sus límites (V27, visto en la tienda)
        _scroll.touchScrollBehavior = ScrollView.TouchScrollBehavior.Elastic;
        _scroll.AddToClassList("niveles__scroll");
        _lista = _scroll.contentContainer;
        _fondo.Add(_scroll);

        _capa.style.display = DisplayStyle.None;
    }

    static Label Chip(VisualElement padre, Iconos.Icono icono, Color color)
    {
        var chip = new VisualElement { pickingMode = PickingMode.Ignore };
        chip.AddToClassList("chip");
        var figura = Iconos.Crear(icono, color, 22f);
        figura.AddToClassList("chip__icono");
        chip.Add(figura);
        var valor = new Label("0") { pickingMode = PickingMode.Ignore };
        valor.AddToClassList("chip__valor");
        chip.Add(valor);
        padre.Add(chip);
        return valor;
    }

    // ── Pintado ───────────────────────────────────────────────────────────

    void Refrescar(int nivelMaxDesbloqueado)
    {
        var eco = EconomiaManager.Instance;
        if (eco != null)
        {
            _saldoMonedas.text = eco.Monedas.ToString();
            _saldoGemas.text   = eco.Gemas.ToString();
            _saldoVidas.text   = eco.Vidas + "/" + EconomiaManager.MAX_VIDAS;
        }

        var lm = LevelManager.Instance;
        if (lm == null || lm.niveles == null) return;

        int[] estrellas = SaveSystem.Cargar()?.estrellasNivel;

        _lista.Clear();
        VisualElement objetivo = null;

        for (int i = 0; i < lm.niveles.Length; i++)
        {
            bool desbloqueado = i <= nivelMaxDesbloqueado;
            var fila = Fila(lm.niveles[i], i, desbloqueado, Estrellas(estrellas, i));
            _lista.Add(fila);
            if (i == Mathf.Clamp(nivelMaxDesbloqueado, 0, lm.niveles.Length - 1))
                objetivo = fila;
        }

        // Con 40 niveles, obligar a bajar a mano hasta el 23 cada vez sería
        // molesto. ScrollTo necesita que el layout ya esté medido, de ahí el
        // retraso en vez de llamarlo aquí mismo.
        if (objetivo != null)
        {
            var destino = objetivo;
            _scroll.schedule.Execute(() => _scroll.ScrollTo(destino)).ExecuteLater(60);
        }
    }

    static int Estrellas(int[] guardadas, int indice)
        => guardadas != null && indice >= 0 && indice < guardadas.Length ? guardadas[indice] : 0;

    VisualElement Fila(DatosNivel nivel, int indice, bool desbloqueado, int estrellas)
    {
        var fila = new VisualElement();
        fila.AddToClassList("nivel");
        if (!desbloqueado) fila.AddToClassList("nivel--bloqueado");

        // ── Número, en su propio cuadro ───────────────────────────────────
        var cuadro = new VisualElement { pickingMode = PickingMode.Ignore };
        cuadro.AddToClassList("nivel__numero-caja");
        var numero = new Label((indice + 1).ToString()) { pickingMode = PickingMode.Ignore };
        numero.AddToClassList("nivel__numero");
        cuadro.Add(numero);
        fila.Add(cuadro);

        // ── Textos ────────────────────────────────────────────────────────
        var textos = new VisualElement { pickingMode = PickingMode.Ignore };
        textos.AddToClassList("nivel__textos");

        var linea = new VisualElement { pickingMode = PickingMode.Ignore };
        linea.AddToClassList("nivel__linea");

        var titulo = new Label(SoloNombre(nivel.nombre)) { pickingMode = PickingMode.Ignore };
        titulo.AddToClassList("nivel__nombre");
        linea.Add(titulo);

        if (!string.IsNullOrEmpty(nivel.etiquetaEspecial))
        {
            var etiqueta = new Label(nivel.etiquetaEspecial) { pickingMode = PickingMode.Ignore };
            etiqueta.AddToClassList("nivel__etiqueta");
            etiqueta.style.color = ColorEtiqueta(nivel.etiquetaEspecial);
            linea.Add(etiqueta);
        }
        textos.Add(linea);

        var detalle = new Label(desbloqueado ? nivel.descripcion : "Finish the level before to unlock")
            { pickingMode = PickingMode.Ignore };
        detalle.AddToClassList("nivel__detalle");
        textos.Add(detalle);

        // Meta y tiempo de un vistazo: la lista vieja solo tenía la frase larga
        if (desbloqueado)
        {
            var datos = new Label(Resumen(nivel)) { pickingMode = PickingMode.Ignore };
            datos.AddToClassList("nivel__datos");
            textos.Add(datos);
        }
        fila.Add(textos);

        // ── Estrellas o candado ───────────────────────────────────────────
        var derecha = new VisualElement { pickingMode = PickingMode.Ignore };
        derecha.AddToClassList("nivel__derecha");

        if (desbloqueado)
        {
            for (int e = 0; e < 3; e++)
            {
                var estrella = Iconos.Crear(Iconos.Icono.Estrella, HudUI.ColorOro, 26f);
                // Dibujar() fuerza alfa 1, así que la estrella vacía se apaga
                // bajando la opacidad del elemento, no su color
                if (e >= estrellas) estrella.style.opacity = 0.22f;
                derecha.Add(estrella);
            }
        }
        else
        {
            var candado = new Label("LOCKED") { pickingMode = PickingMode.Ignore };
            candado.AddToClassList("nivel__bloqueado");
            derecha.Add(candado);
        }
        fila.Add(derecha);

        if (desbloqueado)
        {
            // SeleccionarNivel se encarga de cerrar esta pantalla
            int destino = indice;
            fila.AddManipulator(new Clickable(() => LevelManager.Instance?.SeleccionarNivel(destino)));
        }

        return fila;
    }

    // ── Ayudas ────────────────────────────────────────────────────────────

    /// <summary>"Level 8 — Steady Hands" → "Steady Hands". El número ya va aparte.</summary>
    static string SoloNombre(string nombre)
    {
        if (string.IsNullOrEmpty(nombre)) return "";
        int guion = nombre.IndexOf('—');                       // raya larga
        if (guion < 0) guion = nombre.IndexOf('-');
        return guion >= 0 && guion + 1 < nombre.Length
             ? nombre.Substring(guion + 1).Trim()
             : nombre;
    }

    static string Resumen(DatosNivel nivel)
    {
        int cubos = Mathf.RoundToInt(nivel.metaAltura / LevelManager.CUBO);
        string s  = cubos + " cubes";
        if (nivel.tiempoLimite > 0f) s += "  ·  " + Mathf.RoundToInt(nivel.tiempoLimite) + "s";
        else                         s += "  ·  no time limit";
        if (nivel.cubosMaximos > 0)  s += "  ·  max " + nivel.cubosMaximos;
        if (nivel.snapDesactivado)   s += "  ·  no snap";
        return s;
    }

    static Color ColorEtiqueta(string etiqueta)
    {
        switch (etiqueta)
        {
            case "TIME TRIAL": return HudUI.ColorVida;
            case "EFFICIENCY": return HudUI.ColorCielo;
            case "PRECISION":  return HudUI.ColorGema;
            case "MASTER":     return HudUI.ColorOro;
            default:           return HudUI.ColorPlomo;
        }
    }
}
