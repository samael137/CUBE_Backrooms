using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

/// <summary>
/// Controla el menú de inicio: reproduce la secuencia de videos al iniciar y la transición al salir.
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

    private int pasoActual = 0; // 0 = intro, 1 = backrooms, 2 = transferencia -> jugar, 3 = transferencia -> salir
    private bool reproduciendoVideo = false;
    private bool accionFinalEjecutada = false;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (panelMenu != null)
            panelMenu.SetActive(true);

        if (pantallaVideo != null)
            pantallaVideo.SetActive(false);
    }

    private void Update()
    {
        if (!reproduciendoVideo || accionFinalEjecutada) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape))
        {
            if (pasoActual == 3)
                CerrarAplicacion();
            else if (pasoActual < 2 && videoTransferencia != null)
            {
                pasoActual = 2;
                ReproducirClip(videoTransferencia);
            }
            else
                CargarJuego();
        }
    }

    /// <summary>
    /// Asignar al botón "Iniciar" en el Canvas.
    /// </summary>
    public void IniciarJuego()
    {
        if (accionFinalEjecutada || reproduciendoVideo) return;

        if (videoPlayer == null || pantallaVideo == null)
        {
            CargarJuego();
            return;
        }

        PrepararPantallaVideo();

        if (videoIntro != null)
        {
            pasoActual = 0;
            ReproducirClip(videoIntro);
        }
        else if (videoBackrooms != null)
        {
            pasoActual = 1;
            ReproducirClip(videoBackrooms);
        }
        else if (videoTransferencia != null)
        {
            pasoActual = 2;
            ReproducirClip(videoTransferencia);
        }
        else
        {
            CargarJuego();
        }
    }

    /// <summary>
    /// Asignar al botón "Salir" en el Canvas.
    /// </summary>
    public void SalirDelJuego()
    {
        if (accionFinalEjecutada || reproduciendoVideo) return;

        if (videoPlayer != null && pantallaVideo != null && videoTransferencia != null)
        {
            PrepararPantallaVideo();
            pasoActual = 3;
            ReproducirClip(videoTransferencia);
            return;
        }

        CerrarAplicacion();
    }

    private void PrepararPantallaVideo()
    {
        if (panelMenu != null)
            panelMenu.SetActive(false);

        pantallaVideo.SetActive(true);
        reproduciendoVideo = true;
        videoPlayer.loopPointReached += AlTerminarVideo;
    }

    private void ReproducirClip(VideoClip clip)
    {
        videoPlayer.clip = clip;
        videoPlayer.playbackSpeed = velocidadReproduccion;
        videoPlayer.Play();
    }

    private void AlTerminarVideo(VideoPlayer source)
    {
        if (pasoActual == 0)
        {
            if (videoBackrooms != null)
            {
                pasoActual = 1;
                ReproducirClip(videoBackrooms);
                return;
            }
            pasoActual = 1;
        }

        if (pasoActual == 1 && videoTransferencia != null)
        {
            pasoActual = 2;
            ReproducirClip(videoTransferencia);
            return;
        }

        if (pasoActual == 3)
            CerrarAplicacion();
        else
            CargarJuego();
    }

    private void CargarJuego()
    {
        if (accionFinalEjecutada) return;
        accionFinalEjecutada = true;
        DetenerVideo();
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    private void CerrarAplicacion()
    {
        if (accionFinalEjecutada) return;
        accionFinalEjecutada = true;
        DetenerVideo();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void DetenerVideo()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= AlTerminarVideo;
            videoPlayer.Stop();
        }
    }
}
