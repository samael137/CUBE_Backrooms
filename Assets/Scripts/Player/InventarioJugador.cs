using UnityEngine;
using UnityEngine.Serialization;

public class InventarioJugador : MonoBehaviour
{
    [Header("Contador de piezas oficiales")]
    public int piezasRecogidas = 0;
    public int piezasNecesarias = 2;

    [Header("UI")]
    [FormerlySerializedAs("iconoCubo")] public GameObject iconoPieza1;
    [FormerlySerializedAs("iconoEsfera")] public GameObject iconoPieza2;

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
        if (iconoPieza1 != null) iconoPieza1.SetActive(piezasRecogidas >= 1);
        if (iconoPieza2 != null) iconoPieza2.SetActive(piezasRecogidas >= 2);
    }
}
