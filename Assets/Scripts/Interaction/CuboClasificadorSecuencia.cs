using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class CuboClasificadorSecuencia : MonoBehaviour
{
    public static bool EnTransicion { get; private set; }

    [Header("Escena destino (si no hay Panel Final)")]
    public string nombreEscenaDestino = "Escenario_2";

    [Header("Panel Final / Victoria (opcional)")]
    public GameObject panelFinal;

    [Header("Transición Noclip (Video)")]
    public GameObject pantallaTransicion;
    public VideoPlayer videoTransicion;

    private bool reproduciendoTransicion;

    private void Start()
    {
        EnTransicion = false;
        if (pantallaTransicion != null) pantallaTransicion.SetActive(false);
        if (panelFinal != null) panelFinal.SetActive(false);
    }

    private void OnDisable()
    {
        EnTransicion = false;
    }

    private void Update()
    {
        if (reproduciendoTransicion && Input.GetKeyDown(KeyCode.Space))
            TerminarVideoYContinuar();
    }

    public void ActivarSecuencia(InventarioJugador inventarioJugador)
    {
        EnTransicion = true;

        foreach (BacteriaPerseguidor bacteria in FindObjectsByType<BacteriaPerseguidor>(FindObjectsSortMode.None))
            bacteria.DesactivarEnemigo();

        if (inventarioJugador != null && inventarioJugador.TryGetComponent(out SimpleTerrorPlayer playerScript))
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
