using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Referencias")]
    public Transform camara;
    public TMPro.TextMeshProUGUI textoAviso;

    [Header("Configuración")]
    public float distanciaMaxima = 3f;
    public LayerMask capaInteractuable;

    void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked || camara == null)
        {
            if (textoAviso != null) textoAviso.gameObject.SetActive(false);
            return;
        }

        IInteractuable objetivo = null;
        if (Physics.Raycast(camara.position, camara.forward, out RaycastHit hit, distanciaMaxima, capaInteractuable))
            objetivo = hit.collider.GetComponent<IInteractuable>();

        if (objetivo == null)
        {
            if (textoAviso != null) textoAviso.gameObject.SetActive(false);
            return;
        }

        if (textoAviso != null)
        {
            textoAviso.gameObject.SetActive(true);
            textoAviso.text = "[E] " + objetivo.TextoInteraccion;
        }

        if (Input.GetKeyDown(KeyCode.E))
            objetivo.Interactuar();
    }
}
