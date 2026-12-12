using UnityEngine;

/// <summary>
/// Pause menu for the gameplay scene. Toggles the panel with Escape and freezes
/// the game through Time.timeScale. Put it on an always-active container (e.g.
/// "Pausa") and assign its child panel. It does not draw anything by itself.
/// </summary>
[DisallowMultipleComponent]
public class PauseManager : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Panel shown while paused (e.g. PanelPausa).")]
    public GameObject panelPausa;

    private bool pausado;

    private void Start()
    {
        if (panelPausa != null)
            panelPausa.SetActive(false);

        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (GameOverManager.GameOverMostrado || CuboClasificadorSecuencia.EnTransicion)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
            AlternarPausa();
    }

    public void AlternarPausa()
    {
        if (pausado)
            Reanudar();
        else
            Pausar();
    }

    public void Pausar()
    {
        pausado = true;
        Time.timeScale = 0f;
        UtilidadesJuego.ConfigurarCursor(false);

        if (panelPausa != null)
        {
            panelPausa.transform.SetAsLastSibling();
            panelPausa.SetActive(true);
        }
    }

    public void Reanudar()
    {
        pausado = false;
        Time.timeScale = 1f;
        UtilidadesJuego.ConfigurarCursor(true);

        if (panelPausa != null)
            panelPausa.SetActive(false);
    }

    public void ReiniciarPartida()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public void SalirDelJuego()
    {
        Time.timeScale = 1f;
        UtilidadesJuego.SalirDelJuego();
    }
}
