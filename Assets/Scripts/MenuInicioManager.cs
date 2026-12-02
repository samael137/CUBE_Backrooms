using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

/// <summary>
/// Controla el menú de inicio: secuencia de videos al iniciar y transición al salir.
/// </summary>
public class MenuInicioManager : MonoBehaviour
{
    [Header("Escena destino")]
    public string nombreEscenaJuego = "Escena1";

    [Header("UI y Video")]
    public GameObject panelMenu;
    public GameObject pantallaVideo;
    public VideoPlayer videoPlayer;

    [Header("Secuencia de Videos")]
    public VideoClip videoIntro;
    public VideoClip videoBackrooms;
    public VideoClip videoTransferencia;
    [Range(0.1f, 2f)] public float velocidadReproduccion = 1f;

    private int pasoActual; // 0=intro, 1=backrooms, 2=transferencia->jugar, 3=transferencia->salir
    private bool reproduciendoVideo;
    private bool accionFinalEjecutada;

    private void Start()
    {
        Time.timeScale = 1f;
        UtilidadesJuego.ConfigurarCursor(false);

        if (panelMenu != null) panelMenu.SetActive(true);
        if (pantallaVideo != null) pantallaVideo.SetActive(false);
    }

    private void Update()
    {
        if (!reproduciendoVideo || accionFinalEjecutada) return;
        if (!Input.GetKeyDown(KeyCode.Space) && !Input.GetKeyDown(KeyCode.Escape)) return;

        if (pasoActual == 3)
            EjecutarAccionFinal(true);
        else if (pasoActual < 2 && videoTransferencia != null)
            ReproducirPaso(2, videoTransferencia);
        else
            EjecutarAccionFinal(false);
    }

    public void IniciarJuego()
    {
        if (accionFinalEjecutada || reproduciendoVideo) return;

        if (videoPlayer != null && pantallaVideo != null)
        {
            if (videoIntro != null) { ActivarVideo(0, videoIntro); return; }
            if (videoBackrooms != null) { ActivarVideo(1, videoBackrooms); return; }
            if (videoTransferencia != null) { ActivarVideo(2, videoTransferencia); return; }
        }

        EjecutarAccionFinal(false);
    }

    public void SalirDelJuego()
    {
        if (accionFinalEjecutada || reproduciendoVideo) return;

        if (videoPlayer != null && pantallaVideo != null && videoTransferencia != null)
            ActivarVideo(3, videoTransferencia);
        else
            EjecutarAccionFinal(true);
    }

    private void ActivarVideo(int paso, VideoClip clip)
    {
        if (panelMenu != null) panelMenu.SetActive(false);
        pantallaVideo.SetActive(true);
        reproduciendoVideo = true;
        videoPlayer.loopPointReached += AlTerminarVideo;
        ReproducirPaso(paso, clip);
    }

    private void ReproducirPaso(int paso, VideoClip clip)
    {
        pasoActual = paso;
        videoPlayer.clip = clip;
        videoPlayer.playbackSpeed = velocidadReproduccion;
        videoPlayer.Play();
    }

    private void AlTerminarVideo(VideoPlayer source)
    {
        if (pasoActual == 0 && videoBackrooms != null) { ReproducirPaso(1, videoBackrooms); return; }
        if (pasoActual <= 1 && videoTransferencia != null) { ReproducirPaso(2, videoTransferencia); return; }

        EjecutarAccionFinal(pasoActual == 3);
    }

    private void EjecutarAccionFinal(bool salir)
    {
        if (accionFinalEjecutada) return;
        accionFinalEjecutada = true;

        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= AlTerminarVideo;
            videoPlayer.Stop();
        }

        if (salir)
            UtilidadesJuego.SalirDelJuego();
        else
            SceneManager.LoadScene(nombreEscenaJuego);
    }
}
