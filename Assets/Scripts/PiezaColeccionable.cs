using UnityEngine;

public class PiezaColeccionable : MonoBehaviour, IInteractuable
{
    [Header("Configuración de la pieza")]
    public string nombrePieza = "Pieza";      // Ej: "Esfera", "Cubo 4D", "Triángulo", "Estrella"
    public bool esPiezaOficial = false;        // Marcar true solo en Esfera y Cubo 4D

    private bool yaRecogida = false;
    private InventarioJugador inventarioJugador;

    public string TextoInteraccion => $"Recoger {nombrePieza}";

    private void Start()
    {
        if (esPiezaOficial)
            inventarioJugador = BuscarInventarioJugador();
    }

    public void Interactuar()
    {
        if (yaRecogida) return;

        yaRecogida = true;
        Debug.Log($">>> {nombrePieza} recogida.");

        if (esPiezaOficial)
            NotificarInventario();

        gameObject.SetActive(false); // Desaparece de la escena
    }

    private void NotificarInventario()
    {
        if (inventarioJugador == null)
            inventarioJugador = BuscarInventarioJugador();

        if (inventarioJugador != null)
            inventarioJugador.AgregarPieza();
    }

    private InventarioJugador BuscarInventarioJugador()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        return jugador != null ? jugador.GetComponent<InventarioJugador>() : null;
    }
}