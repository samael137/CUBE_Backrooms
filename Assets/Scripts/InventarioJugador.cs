using UnityEngine;

public class InventarioJugador : MonoBehaviour
{
    [Header("Contador de piezas oficiales")]
    public int piezasRecogidas = 0;
    public int piezasNecesarias = 2;

    [Header("UI")]
    public GameObject iconoCubo;
    public GameObject iconoEsfera;

    void Start()
    {
        ActualizarUI();
    }

    public void AgregarPieza()
    {
        if (piezasRecogidas < piezasNecesarias)
        {
            piezasRecogidas++;
            Debug.Log($">>> Pieza oficial recogida. Llevás {piezasRecogidas}/{piezasNecesarias}");
            ActualizarUI();
        }
    }

    public bool TieneTodasLasPiezas()
    {
        return piezasRecogidas >= piezasNecesarias;
    }

    void ActualizarUI()
    {
        if (iconoCubo != null) iconoCubo.SetActive(piezasRecogidas >= 1);
        if (iconoEsfera != null) iconoEsfera.SetActive(piezasRecogidas >= 2);
    }
}
