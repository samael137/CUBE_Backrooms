using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Administrador de la pantalla de Game Over y reinicio de partida.
/// </summary>
public class GameOverManager : MonoBehaviour
{
    [Header("Panel UI")]
    public GameObject panelGameOver;

    /// <summary>True while the game over screen is showing. Other systems use it to stop.</summary>
    public static bool GameOverMostrado { get; private set; }

    void Start()
    {
        GameOverMostrado = false;

        if (panelGameOver != null)
            panelGameOver.SetActive(false);
    }

    public void MostrarGameOver()
    {
        GameOverMostrado = true;
        Time.timeScale = 0f;

        if (panelGameOver != null)
        {
            if (panelGameOver.TryGetComponent(out Image fondo))
                fondo.color = Color.black;

            panelGameOver.transform.SetAsLastSibling();
            panelGameOver.SetActive(true);
        }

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
