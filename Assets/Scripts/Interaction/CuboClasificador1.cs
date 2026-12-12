using UnityEngine;

public class CuboClasificador1 : MonoBehaviour, IInteractuable
{
    public string TextoInteraccion
    {
        get
        {
            if (inventarioJugador == null)
                inventarioJugador = UtilidadesJuego.BuscarInventarioJugador();

            if (inventarioJugador != null && inventarioJugador.TienePiezaEnMano())
                return "Depositar pieza en el cubo";

            if (inventarioJugador != null && inventarioJugador.TieneTodasLasPiezas())
                return "Activar Cubo Clasificador";

            return "Cubo Clasificador (necesita piezas)";
        }
    }

    [Header("Secuencia Final")]
    public CuboClasificadorSecuencia secuencia;

    private bool yaActivado;
    private InventarioJugador inventarioJugador;

    private void Start()
    {
        inventarioJugador = UtilidadesJuego.BuscarInventarioJugador();

        if (secuencia == null)
            secuencia = GetComponent<CuboClasificadorSecuencia>();
    }

    public void Interactuar()
    {
        if (yaActivado) return;

        if (inventarioJugador == null)
            inventarioJugador = UtilidadesJuego.BuscarInventarioJugador();

        if (inventarioJugador == null) return;

        if (inventarioJugador.TienePiezaEnMano())
        {
            inventarioJugador.DepositarPiezaEnCubo();

            if (inventarioJugador.TieneTodasLasPiezas())
            {
                yaActivado = true;
                if (secuencia != null)
                    secuencia.ActivarSecuencia(inventarioJugador);
            }

            return;
        }

        if (!inventarioJugador.TieneTodasLasPiezas()) return;

        yaActivado = true;
        if (secuencia != null)
            secuencia.ActivarSecuencia(inventarioJugador);
    }
}
