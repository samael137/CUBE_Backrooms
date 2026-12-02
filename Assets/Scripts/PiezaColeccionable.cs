using UnityEngine;

public class PiezaColeccionable : MonoBehaviour, IInteractuable
{
    [Header("Configuración de la pieza")]
    public string nombrePieza = "Pieza";
    public bool esPiezaOficial = false;

    private bool yaRecogida;

    public string TextoInteraccion => $"Recoger {nombrePieza}";

    public void Interactuar()
    {
        if (yaRecogida) return;
        yaRecogida = true;

        if (esPiezaOficial)
        {
            InventarioJugador inventario = UtilidadesJuego.BuscarInventarioJugador();
            if (inventario != null)
                inventario.AgregarPieza();
        }

        gameObject.SetActive(false);
    }
}
