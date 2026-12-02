using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class CuboClasificador1 : MonoBehaviour, IInteractuable
{
    public string TextoInteraccion => "Activar Cubo Clasificador";

    [Header("Escena destino (si no hay Panel Final)")]
    public string nombreEscenaDestino = "Escenario_2";

    [Header("Panel Final / Victoria (opcional)")]
    public GameObject panelFinal;

    [Header("Transición Noclip (Video)")]
    public GameObject pantallaTransicion;
    public VideoPlayer videoTransicion;

    private bool yaActivado;
    private InventarioJugador inventarioJugador;

    private void Start()
    {
        inventarioJugador = UtilidadesJuego.BuscarInventarioJugador();

        if (pantallaTransicion != null) pantallaTransicion.SetActive(false);
        if (panelFinal != null) panelFinal.SetActive(false);
    }

    public void Interactuar()
    {
        if (yaActivado) return;

        if (inventarioJugador == null)
            inventarioJugador = UtilidadesJuego.BuscarInventarioJugador();

        if (inventarioJugador == null || !inventarioJugador.TieneTodasLasPiezas()) return;

        yaActivado = true;
        ActivarSaltoNoclip();
    }

    private void ActivarSaltoNoclip()
    {
        foreach (BacteriaPerseguidor bacteria in FindObjectsByType<BacteriaPerseguidor>(FindObjectsSortMode.None))
            bacteria.DesactivarEnemigo();

        if (inventarioJugador.TryGetComponent(out SimpleTerrorPlayer playerScript))
            playerScript.enabled = false;

        if (videoTransicion != null && pantallaTransicion != null)
        {
            pantallaTransicion.SetActive(true);
            videoTransicion.loopPointReached += AlTerminarTransicion;
            videoTransicion.Play();
            return;
        }

        FinalizarActivacion();
    }

    private void AlTerminarTransicion(VideoPlayer source)
    {
        videoTransicion.loopPointReached -= AlTerminarTransicion;
        FinalizarActivacion();
    }

    private void FinalizarActivacion()
    {
        if (panelFinal != null)
        {
            if (pantallaTransicion != null) pantallaTransicion.SetActive(false);
            panelFinal.SetActive(true);
            UtilidadesJuego.ConfigurarCursor(false);
            return;
        }

        SceneManager.LoadScene(nombreEscenaDestino);
    }
}
