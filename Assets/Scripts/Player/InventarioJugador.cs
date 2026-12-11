using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class InventarioJugador : MonoBehaviour
{
    [Header("Contador de piezas oficiales")]
    public int piezasRecogidas = 0;
    public int piezasNecesarias = 2;

    [Header("UI (compatibilidad por orden)")]
    [FormerlySerializedAs("iconoCubo")] public GameObject iconoPieza1;
    [FormerlySerializedAs("iconoEsfera")] public GameObject iconoPieza2;

    [Header("Mensaje")]
    public TMPro.TextMeshProUGUI textoMensaje;
    public float duracionMensaje = 2f;

    private bool llevaPieza;
    private GameObject iconoPiezaEnMano;
    private Coroutine coroutineMensaje;

    void Start()
    {
        if (textoMensaje != null)
        {
            textoMensaje.text = "";
            textoMensaje.gameObject.SetActive(false);
        }

        ActualizarUI();
    }

    public bool TienePiezaEnMano()
    {
        return llevaPieza;
    }

    public bool RecogerPieza(GameObject iconoUI)
    {
        if (llevaPieza) return false;
        if (piezasRecogidas >= piezasNecesarias) return false;

        llevaPieza = true;
        iconoPiezaEnMano = iconoUI;
        Debug.Log(">>> Pieza recogida. Llevála al cubo clasificador.");
        MostrarMensaje("Llevalo al cubo clasificador");
        return true;
    }

    private void MostrarMensaje(string mensaje)
    {
        if (textoMensaje == null) return;
        if (coroutineMensaje != null) StopCoroutine(coroutineMensaje);
        coroutineMensaje = StartCoroutine(MostrarMensajeTemporal(mensaje));
    }

    private IEnumerator MostrarMensajeTemporal(string mensaje)
    {
        textoMensaje.gameObject.SetActive(true);
        textoMensaje.text = mensaje;
        yield return new WaitForSeconds(duracionMensaje);
        textoMensaje.text = "";
        textoMensaje.gameObject.SetActive(false);
        coroutineMensaje = null;
    }

    public bool DepositarPiezaEnCubo()
    {
        if (!llevaPieza) return false;

        llevaPieza = false;
        GameObject iconoUI = iconoPiezaEnMano;
        iconoPiezaEnMano = null;

        if (piezasRecogidas < piezasNecesarias)
        {
            piezasRecogidas++;
            Debug.Log($">>> Pieza depositada en el cubo. Llevás {piezasRecogidas}/{piezasNecesarias}");
        }

        if (iconoUI != null)
            iconoUI.SetActive(true);
        else
            ActualizarUI();

        return true;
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

    public void RegistrarPieza(GameObject iconoUI)
    {
        if (piezasRecogidas < piezasNecesarias)
        {
            piezasRecogidas++;
            Debug.Log($">>> Pieza oficial recogida. Llevás {piezasRecogidas}/{piezasNecesarias}");
        }

        if (iconoUI != null)
            iconoUI.SetActive(true);
        else
            ActualizarUI();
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
