using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Pantalla de pausa en UI Toolkit.
///
/// Lo que arregla de la pausa vieja (captura del teléfono, 2027-01-01, V14 y V25):
///   · Era un panel azul opaco de borde a borde. En un juego AR, pausar
///     enseñaba una pared lisa y desaparecía la mesa del jugador. Ahora es
///     vidrio sobre la cámara: el mundo sigue ahí, solo que atenuado.
///   · Los botones eran verde, naranja, blanco y rojo, cada uno de su padre y
///     ninguno del tema. Ahora hay una sola acción principal —seguir jugando—
///     y el resto en segundo plano.
///   · Para ver los recursos había que encender el header viejo de uGUI, que
///     es justo el que desentonaba. Aquí van en la propia tarjeta.
///
/// Se monta sola. La lógica no cambia: cada botón llama al mismo método de
/// GameManager que llamaba el panel viejo.
/// </summary>
public class PausaUI : MonoBehaviour
{
    private static PausaUI _instancia;

    private VisualElement _capa, _velo;
    private Label         _monedas, _gemas, _vidas;
    private bool          _abierta;

    public static bool Abierta => _instancia != null && _instancia._abierta;

    public static void Abrir()
    {
        var p = Instancia();
        p._abierta = true;
        p._capa.style.display = DisplayStyle.Flex;
        p._capa.BringToFront();   // por encima del HUD y de la capa del setup
        p.Refrescar();
    }

    public static void Cerrar()
    {
        if (_instancia == null) return;
        _instancia._abierta = false;
        _instancia._capa.style.display = DisplayStyle.None;
    }

    static PausaUI Instancia()
    {
        if (_instancia != null) return _instancia;
        var go = new GameObject("PausaUI");
        DontDestroyOnLoad(go);
        _instancia = go.AddComponent<PausaUI>();
        _instancia.Construir();
        return _instancia;
    }

    // ── Construcción ──────────────────────────────────────────────────────

    void Construir()
    {
        _capa = CapaUI.NuevaCapa("capa-pausa");
        _capa.AddToClassList("capa-pausa");

        // El velo SÍ captura: estando en pausa no debe poder tocarse el juego
        // de debajo. Pero es translúcido, no opaco: la cámara se sigue viendo.
        _velo = new VisualElement { pickingMode = PickingMode.Position };
        _velo.AddToClassList("pausa__velo");
        _capa.Add(_velo);

        var tarjeta = new VisualElement { pickingMode = PickingMode.Ignore };
        tarjeta.AddToClassList("pausa__tarjeta");

        var titulo = new Label("PAUSED") { pickingMode = PickingMode.Ignore };
        titulo.AddToClassList("pausa__titulo");
        tarjeta.Add(titulo);

        var saldos = new VisualElement { pickingMode = PickingMode.Ignore };
        saldos.AddToClassList("pausa__saldos");
        _monedas = Chip(saldos, Iconos.Icono.Moneda,  HudUI.ColorOro);
        _gemas   = Chip(saldos, Iconos.Icono.Gema,    HudUI.ColorGema);
        _vidas   = Chip(saldos, Iconos.Icono.Corazon, HudUI.ColorVida);
        tarjeta.Add(saldos);

        // Una sola acción principal: seguir jugando. Lo demás, en segundo plano.
        var seguir = new Button(() => GameManager.Instance?.BotonReanudar()) { text = "RESUME" };
        seguir.AddToClassList("pausa__boton");
        seguir.AddToClassList("pausa__boton--primario");
        tarjeta.Add(seguir);

        var tienda = new Button(() => GameManager.Instance?.BotonAbrirTienda()) { text = "Store" };
        tienda.AddToClassList("pausa__boton");
        tarjeta.Add(tienda);

        // Reiniciar y salir recargan la escena y pierden la partida: van abajo,
        // separados y sin color de alarma, que invitaba a pulsarlos
        var fila = new VisualElement { pickingMode = PickingMode.Ignore };
        fila.AddToClassList("pausa__fila");

        var reiniciar = new Button(() => GameManager.Instance?.BotonReintentar()) { text = "Restart" };
        reiniciar.AddToClassList("pausa__boton");
        reiniciar.AddToClassList("pausa__boton--plano");
        fila.Add(reiniciar);

        var menu = new Button(() => GameManager.Instance?.BotonMenu()) { text = "Main menu" };
        menu.AddToClassList("pausa__boton");
        menu.AddToClassList("pausa__boton--plano");
        fila.Add(menu);

        tarjeta.Add(fila);
        _capa.Add(tarjeta);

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

    void Refrescar()
    {
        var eco = EconomiaManager.Instance;
        if (eco == null) return;
        _monedas.text = eco.Monedas.ToString();
        _gemas.text   = eco.Gemas.ToString();
        _vidas.text   = eco.Vidas + "/" + EconomiaManager.MAX_VIDAS;
    }
}
