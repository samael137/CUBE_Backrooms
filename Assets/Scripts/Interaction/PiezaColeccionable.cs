using UnityEngine;

public class PiezaColeccionable : MonoBehaviour, IInteractuable
{
    [Header("Configuración de la pieza")]
    public string nombrePieza = "Pieza";
    public bool esPiezaOficial = false;

    [Header("UI")]
    public GameObject iconoUI;

    private bool yaRecogida;

    public string TextoInteraccion
    {
        get
        {
            if (esPiezaOficial)
            {
                InventarioJugador inventario = UtilidadesJuego.BuscarInventarioJugador();
                if (inventario != null && inventario.TienePiezaEnMano())
                    return "Ya llevás una pieza. Depositala en el cubo";
            }

            return $"Recoger {nombrePieza}";
        }
    }

    public void Interactuar()
    {
        if (yaRecogida) return;

        if (esPiezaOficial)
        {
            InventarioJugador inventario = UtilidadesJuego.BuscarInventarioJugador();
            if (inventario == null) return;

            if (!inventario.RecogerPieza(iconoUI))
                return;

            yaRecogida = true;
            gameObject.SetActive(false);
            return;
        }

        yaRecogida = true;
        gameObject.SetActive(false);
    }
}
