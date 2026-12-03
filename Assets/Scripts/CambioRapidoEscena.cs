using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Permite alternar rápidamente entre Escena 1 y Escena 2 pulsando F5.
/// </summary>
public class CambioRapidoEscena : MonoBehaviour
{
    public KeyCode teclaCambiar = KeyCode.F5;
    public string nombreEscena1 = "Escena1";
    public string nombreEscena2 = "Escena2";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RegistrarEnCambioDeEscena()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
        AsegurarEnEscenaActual();
    }

    private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        AsegurarEnEscenaActual();
    }

    private static void AsegurarEnEscenaActual()
    {
        string escena = SceneManager.GetActiveScene().name;
        if (escena != "Escena1" && escena != "Escena2") return;

        if (FindFirstObjectByType<CambioRapidoEscena>() == null)
            new GameObject("CambioRapidoEscena").AddComponent<CambioRapidoEscena>();
    }

    private void Update()
    {
        if (!Input.GetKeyDown(teclaCambiar)) return;

        string escenaActual = SceneManager.GetActiveScene().name;
        string siguienteEscena = (escenaActual == nombreEscena1) ? nombreEscena2 : nombreEscena1;

        Time.timeScale = 1f;
        SceneManager.LoadScene(siguienteEscena);
    }
}
