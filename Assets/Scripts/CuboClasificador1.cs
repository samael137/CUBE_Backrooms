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

    private bool yaActivado = false;
    private InventarioJugador inventarioJugador;
    private static readonly WaitForSeconds EsperaAviso = new WaitForSeconds(2f);

    private void Start()
    {
        inventarioJugador = ObtenerInventarioJugador();

        if (pantallaTransicion != null)
            pantallaTransicion.SetActive(false);

        if (panelFinal != null)
            panelFinal.SetActive(false);
    }

    public void Interactuar()
    {
        if (yaActivado) return;

        if (inventarioJugador == null)
            inventarioJugador = ObtenerInventarioJugador();

        if (inventarioJugador == null) return;

        if (!inventarioJugador.TieneTodasLasPiezas())
        {
            Debug.Log(">>> Te faltan piezas para activar el cubo clasificador.");
            if (textoAvisoFaltanPiezas != null)
                StartCoroutine(MostrarAvisoFaltanPiezas());
            return;
        }

        yaActivado = true;
        ActivarSaltoNoclip();
    }

    private InventarioJugador ObtenerInventarioJugador()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador == null)
        {
            Debug.Log(">>> No se encontró al jugador.");
            return null;
        }

        InventarioJugador inventario = jugador.GetComponent<InventarioJugador>();
        if (inventario == null)
        {
            Debug.Log(">>> El jugador no tiene InventarioJugador.");
            return null;
        }

        return inventario;
    }

    private IEnumerator MostrarAvisoFaltanPiezas()
    {
        textoAvisoFaltanPiezas.gameObject.SetActive(true);
        textoAvisoFaltanPiezas.text = $"Te faltan piezas ({inventarioJugador.piezasRecogidas}/{inventarioJugador.piezasNecesarias})";
        yield return EsperaAviso;
        textoAvisoFaltanPiezas.gameObject.SetActive(false);
    }

    private void ActivarSaltoNoclip()
    {
        Debug.Log(">>> Cubo Clasificador activado. Saltando a Escenario 2...");

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null && jugador.TryGetComponent(out SimpleTerrorPlayer playerScript))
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
            if (pantallaTransicion != null)
                pantallaTransicion.SetActive(false);

            panelFinal.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        SceneManager.LoadScene(nombreEscenaDestino);
    }
}
