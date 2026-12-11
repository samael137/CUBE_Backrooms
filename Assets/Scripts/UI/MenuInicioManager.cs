using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

/// <summary>
/// Controla el menu de inicio: intro, video de espera con menu y video de inicio de juego.
/// </summary>
public class MenuInicioManager : MonoBehaviour
{
    [Header("Escena destino")]
    public string nombreEscenaJuego = "Escena1";

    [Header("UI y Video")]
    public GameObject panelMenu;
    public GameObject pantallaVideo;
    public VideoPlayer videoPlayer;

    [Header("Secuencia Inicio (automatica)")]
    public VideoClip videoCarga;
    public VideoClip videoBackrooms;
    public VideoClip videoEsperaMenu;

    [Header("UI sobre video de espera (opcional)")]
    public GameObject fondoMenu;
    public GameObject tituloMenu;

    [Header("Omitir")]
    public GameObject botonOmitir;

    [Header("Compatibilidad")]
    public VideoClip videoIntro;
    public VideoClip videoTransferencia;
    [Range(0.1f, 2f)] public float velocidadReproduccion = 1f;

    private int pasoActual; // 0=carga, 1=espera(menu), 2=backroom(iniciar juego)
    private bool reproduciendoVideo;
    private bool menuListo;
    private bool cargandoJuego;

    private void Start()
    {
        Time.timeScale = 1f;
        UtilidadesJuego.ConfigurarCursor(false);

        if (pantallaVideo != null) pantallaVideo.SetActive(false);
        if (panelMenu != null) panelMenu.SetActive(false);
        if (botonOmitir != null) botonOmitir.SetActive(false);

        VideoClip carga = videoCarga != null ? videoCarga : videoIntro;

        if (videoPlayer != null && pantallaVideo != null && carga != null)
        {
            IniciarSecuenciaInicio(carga);
        }
        else
        {
            MostrarMenuEnEspera();
        }
    }

    private void Update()
    {
        if (!reproduciendoVideo || cargandoJuego) return;
        if (!Input.GetKeyDown(KeyCode.Space) && !Input.GetKeyDown(KeyCode.Escape)) return;

        // Durante la intro se puede saltar al menu de espera.
        if (pasoActual == 0)
            MostrarMenuEnEspera();
    }

    public void IniciarJuego()
    {
        if (!menuListo || cargandoJuego) return;

        if (videoPlayer != null && pantallaVideo != null && videoBackrooms != null)
        {
            ReproducirBackroomYIniciar();
            return;
        }

        CargarJuego();
    }

    public void SalirDelJuego()
    {
        if (!menuListo || cargandoJuego) return;
        UtilidadesJuego.SalirDelJuego();
    }

    public void OmitirVideo()
    {
        if (!reproduciendoVideo || pasoActual != 2) return;
        CargarJuego();
    }

    private void IniciarSecuenciaInicio(VideoClip carga)
    {
        reproduciendoVideo = true;
        menuListo = false;
        cargandoJuego = false;

        if (panelMenu != null) panelMenu.SetActive(false);
        if (pantallaVideo != null) pantallaVideo.SetActive(true);

        videoPlayer.loopPointReached -= AlTerminarVideo;
        videoPlayer.loopPointReached += AlTerminarVideo;
        ReproducirPaso(0, carga);
    }

    private void ReproducirPaso(int paso, VideoClip clip, bool loop = false)
    {
        if (clip == null)
        {
            if (paso == 0)
                MostrarMenuEnEspera();
            else
                MostrarMenuEnEspera();
            return;
        }

        pasoActual = paso;
        reproduciendoVideo = true;
        videoPlayer.isLooping = loop;
        videoPlayer.clip = clip;
        videoPlayer.playbackSpeed = velocidadReproduccion;
        videoPlayer.Play();
        ActualizarBotonOmitir();
    }

    private void AlTerminarVideo(VideoPlayer source)
    {
        if (pasoActual == 0)
        {
            MostrarMenuEnEspera();
            return;
        }

        if (pasoActual == 2)
        {
            CargarJuego();
            return;
        }
    }

    private void MostrarMenuEnEspera()
    {
        if (videoEsperaMenu != null && videoPlayer != null && pantallaVideo != null)
        {
            pasoActual = 1;
            reproduciendoVideo = true;
            menuListo = true;
            cargandoJuego = false;

            if (pantallaVideo != null) pantallaVideo.SetActive(true);
            if (panelMenu != null) panelMenu.SetActive(true);
            if (fondoMenu != null) fondoMenu.SetActive(false);
            if (tituloMenu != null) tituloMenu.SetActive(false);

            videoPlayer.loopPointReached -= AlTerminarVideo;
            videoPlayer.loopPointReached += AlTerminarVideo;
            videoPlayer.isLooping = true;
            videoPlayer.clip = videoEsperaMenu;
            videoPlayer.playbackSpeed = velocidadReproduccion;
            videoPlayer.Play();
            ActualizarBotonOmitir();
            UtilidadesJuego.ConfigurarCursor(false);
            return;
        }

        if (videoPlayer != null)
            videoPlayer.loopPointReached -= AlTerminarVideo;

        reproduciendoVideo = false;
        menuListo = true;
        cargandoJuego = false;

        if (pantallaVideo != null) pantallaVideo.SetActive(false);
        if (panelMenu != null) panelMenu.SetActive(true);
        if (fondoMenu != null) fondoMenu.SetActive(true);
        if (tituloMenu != null) tituloMenu.SetActive(true);
        if (botonOmitir != null) botonOmitir.SetActive(false);
        UtilidadesJuego.ConfigurarCursor(false);
    }

    private void ReproducirBackroomYIniciar()
    {
        menuListo = false;
        cargandoJuego = true;
        reproduciendoVideo = true;

        if (panelMenu != null) panelMenu.SetActive(false);
        if (pantallaVideo != null) pantallaVideo.SetActive(true);

        videoPlayer.loopPointReached -= AlTerminarVideo;
        videoPlayer.loopPointReached += AlTerminarVideo;
        ReproducirPaso(2, videoBackrooms);
    }

    private void CargarJuego()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= AlTerminarVideo;
            videoPlayer.Stop();
        }

        SceneManager.LoadScene(nombreEscenaJuego);
    }

    private void ActualizarBotonOmitir()
    {
        if (botonOmitir != null)
            botonOmitir.SetActive(reproduciendoVideo && pasoActual == 2 && cargandoJuego);
    }
}
