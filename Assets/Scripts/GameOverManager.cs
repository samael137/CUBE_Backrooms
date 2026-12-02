using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Administrador de la pantalla de Game Over y reinicio de partida.
/// </summary>
public class GameOverManager : MonoBehaviour
{
    [Header("Panel UI")]
    public GameObject panelGameOver;

    void Start()
    {
        if (panelGameOver != null)
            panelGameOver.SetActive(false);
    }

    public void MostrarGameOver()
    {
        if (panelGameOver != null)
            panelGameOver.SetActive(true);

        UtilidadesJuego.ConfigurarCursor(false);
    }

    public void ReiniciarPartida()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void SalirDelJuego()
    {
        UtilidadesJuego.SalirDelJuego();
    }
}
