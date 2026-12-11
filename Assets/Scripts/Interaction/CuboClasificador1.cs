using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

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

    [Header("Escena destino (si no hay Panel Final)")]
    public string nombreEscenaDestino = "Escenario_2";

    [Header("Panel Final / Victoria (opcional)")]
    public GameObject panelFinal;

    [Header("Transición Noclip (Video)")]
    public GameObject pantallaTransicion;
    public VideoPlayer videoTransicion;

    private bool yaActivado;
    private bool reproduciendoTransicion;
    private InventarioJugador inventarioJugador;

    private void Start()
    {
        inventarioJugador = UtilidadesJuego.BuscarInventarioJugador();

        if (pantallaTransicion != null) pantallaTransicion.SetActive(false);
        if (panelFinal != null) panelFinal.SetActive(false);
    }

    private void Update()
    {
        if (reproduciendoTransicion && Input.GetKeyDown(KeyCode.Space))
            TerminarVideoYContinuar();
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
                ActivarSaltoNoclip();
            }

            return;
        }

        if (!inventarioJugador.TieneTodasLasPiezas()) return;

        yaActivado = true;
        ActivarSaltoNoclip();
    }

    private void ActivarSaltoNoclip()
    {
        foreach (BacteriaPerseguidor bacteria in FindObjectsByType<BacteriaPerseguidor>(FindObjectsSortMode.None))
            bacteria.DesactivarEnemigo();

        if (inventarioJugador.TryGetComponent(out SimpleTerrorPlayer playerScript))
        {
            playerScript.DetenerSonidos();
            playerScript.enabled = false;
        }

        DetenerSonidosExteriores();
        ControladorFog.ReiniciarSiExiste();

        if (videoTransicion != null && pantallaTransicion != null)
        {
            pantallaTransicion.SetActive(true);
            reproduciendoTransicion = true;
            videoTransicion.loopPointReached += AlTerminarTransicion;
            videoTransicion.Play();
            return;
        }

        FinalizarActivacion();
    }

    private void AlTerminarTransicion(VideoPlayer source)
    {
        TerminarVideoYContinuar();
    }

    private void TerminarVideoYContinuar()
    {
        if (!reproduciendoTransicion) return;
        reproduciendoTransicion = false;

        if (videoTransicion != null)
        {
            videoTransicion.loopPointReached -= AlTerminarTransicion;
            videoTransicion.Stop();
        }

        FinalizarActivacion();
    }

    private void FinalizarActivacion()
    {
        if (panelFinal != null)
        {
            if (pantallaTransicion != null) pantallaTransicion.SetActive(false);
            if (panelFinal.TryGetComponent(out Image fondo))
                fondo.color = Color.black;

            panelFinal.transform.SetAsLastSibling();
            panelFinal.SetActive(true);
            UtilidadesJuego.ConfigurarCursor(false);
            return;
        }

        SceneManager.LoadScene(nombreEscenaDestino);
    }

    private void DetenerSonidosExteriores()
    {
        foreach (JumpscareTrigger susto in FindObjectsByType<JumpscareTrigger>(FindObjectsSortMode.None))
            susto.DetenerSusto();

        foreach (SonidoAleatorio3D sonidoAmbiental in FindObjectsByType<SonidoAleatorio3D>(FindObjectsSortMode.None))
            sonidoAmbiental.DetenerSonido();

        HashSet<AudioSource> fuentesVideo = ObtenerFuentesDeVideo();
        foreach (AudioSource audio in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (!fuentesVideo.Contains(audio))
                UtilidadesJuego.DetenerAudio(audio);
        }
    }

    private HashSet<AudioSource> ObtenerFuentesDeVideo()
    {
        HashSet<AudioSource> fuentes = new HashSet<AudioSource>();
        if (videoTransicion == null || videoTransicion.audioOutputMode != VideoAudioOutputMode.AudioSource)
            return fuentes;

        for (ushort i = 0; i < videoTransicion.controlledAudioTrackCount; i++)
        {
            AudioSource fuente = videoTransicion.GetTargetAudioSource(i);
            if (fuente != null)
                fuentes.Add(fuente);
        }

        return fuentes;
    }
}
