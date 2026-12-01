using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Permite alternar rápidamente entre Escena 1 y Escena 2 pulsando una tecla (útil para pruebas).
/// </summary>
public class CambioRapidoEscena : MonoBehaviour
{
    public KeyCode teclaCambiar = KeyCode.F5;
    public string nombreEscena1 = "Juego";
    public string nombreEscena2 = "Escena2";

    private void Update()
    {
        if (!Input.GetKeyDown(teclaCambiar)) return;

        string escenaActual = SceneManager.GetActiveScene().name;
        string siguienteEscena = (escenaActual == nombreEscena1) ? nombreEscena2 : nombreEscena1;

        Time.timeScale = 1f;
        SceneManager.LoadScene(siguienteEscena);
    }
}
