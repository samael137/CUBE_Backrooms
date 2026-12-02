using System.Collections;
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

    [Header("Aviso opcional si faltan piezas")]
    public TMPro.TextMeshProUGUI textoAvisoFaltanPiezas;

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

        if (inventarioJugador == null) return;

        if (!inventarioJugador.TieneTodasLasPiezas())
        {
            if (textoAvisoFaltanPiezas != null)
                StartCoroutine(MostrarAvisoFaltanPiezas());
            return;
        }

        yaActivado = true;
        ActivarSaltoNoclip();
    }

    private IEnumerator MostrarAvisoFaltanPiezas()
    {
        textoAvisoFaltanPiezas.gameObject.SetActive(true);
        textoAvisoFaltanPiezas.text = $"Te faltan piezas ({inventarioJugador.piezasRecogidas}/{inventarioJugador.piezasNecesarias})";
        yield return new WaitForSeconds(2f);
        textoAvisoFaltanPiezas.gameObject.SetActive(false);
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
