using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

/// <summary>
/// Controla el menu de inicio: secuencia de videos al iniciar y menu final sobre video.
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

    [Header("Compatibilidad")]
    public VideoClip videoIntro;
    public VideoClip videoTransferencia;
    [Range(0.1f, 2f)] public float velocidadReproduccion = 1f;

    private int pasoActual; // 0=carga, 1=backrooms, 2=espera(menu)
    private bool reproduciendoSecuenciaInicio;
    private bool menuListo;

    private void Start()
    {
        Time.timeScale = 1f;
        UtilidadesJuego.ConfigurarCursor(false);

        if (pantallaVideo != null) pantallaVideo.SetActive(false);
        if (panelMenu != null) panelMenu.SetActive(false);

        VideoClip carga = videoCarga != null ? videoCarga : videoIntro;

        if (videoPlayer != null && pantallaVideo != null && carga != null)
        {
            IniciarSecuenciaInicio(carga);
        }
        else
        {
            MostrarMenuSobreVideo(false);
        }
    }

    private void Update()
    {
        if (!reproduciendoSecuenciaInicio) return;
        if (!Input.GetKeyDown(KeyCode.Space) && !Input.GetKeyDown(KeyCode.Escape)) return;

        SaltarSecuenciaInicio();
    }

    public void IniciarJuego()
    {
        if (!menuListo) return;
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void SalirDelJuego()
    {
        if (!menuListo) return;
        UtilidadesJuego.SalirDelJuego();
    }

    private void IniciarSecuenciaInicio(VideoClip carga)
    {
        reproduciendoSecuenciaInicio = true;
        menuListo = false;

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
            MostrarMenuSobreVideo(false);
            return;
        }

        pasoActual = paso;
        videoPlayer.isLooping = loop;
        videoPlayer.clip = clip;
        videoPlayer.playbackSpeed = velocidadReproduccion;
        videoPlayer.Play();
    }

    private void AlTerminarVideo(VideoPlayer source)
    {
        if (pasoActual == 0 && videoBackrooms != null)
        {
            ReproducirPaso(1, videoBackrooms);
            return;
        }

        if (pasoActual <= 1 && videoEsperaMenu != null)
        {
            ReproducirPaso(2, videoEsperaMenu, true);
            MostrarMenuSobreVideo(true);
            return;
        }

        MostrarMenuSobreVideo(videoEsperaMenu != null && pasoActual == 2);
    }

    private void SaltarSecuenciaInicio()
    {
        if (videoEsperaMenu != null)
        {
            ReproducirPaso(2, videoEsperaMenu, true);
            MostrarMenuSobreVideo(true);
            return;
        }

        MostrarMenuSobreVideo(false);
    }

    private void MostrarMenuSobreVideo(bool mostrarVideoDetras)
    {
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= AlTerminarVideo;

        reproduciendoSecuenciaInicio = false;
        menuListo = true;

        if (pantallaVideo != null) pantallaVideo.SetActive(mostrarVideoDetras);
        if (panelMenu != null) panelMenu.SetActive(true);

        // Cuando el menu va encima del video de espera, ocultar fondo/titulo para no taparlo.
        if (fondoMenu != null) fondoMenu.SetActive(!mostrarVideoDetras);
        if (tituloMenu != null) tituloMenu.SetActive(!mostrarVideoDetras);

        UtilidadesJuego.ConfigurarCursor(false);
    }
}
