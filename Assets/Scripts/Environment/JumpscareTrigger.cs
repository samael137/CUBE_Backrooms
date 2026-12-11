using System.Collections;
using UnityEngine;

/// <summary>
/// Jumpscare clásico con sacudida de imagen, sonido y fog posterior con desvanecimiento gradual.
/// </summary>
public class JumpscareTrigger : MonoBehaviour
{
    [Header("Elementos del Susto")]
    public GameObject imagenSusto;
    public AudioSource audioSusto;
    public AudioSource audioLatido;
    public float duracionSusto = 1.2f;

    [Header("Efecto de Sacudida (Shake)")]
    public float fuerzaSacudida = 25f;

    [Header("Fog después del Susto")]
    public bool activarFogDespuesDelSusto = true;
    [Range(0f, 2f)]
    [Tooltip("Cantidad de fog después del susto (0 = sin cambio, 1 = normal, 2 = muy denso).")]
    public float cantidadFog = 1f;
    public float duracionAparicionFog = 0.35f;
    public float duracionFog = 4.5f;
    public float duracionDesvanecimientoFog = 2.5f;

    private bool yaSeActivo;
    private Coroutine sustoCoroutine;

    private void Start()
    {
        if (activarFogDespuesDelSusto)
            ControladorFog.ObtenerOCrear();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || yaSeActivo) return;

        yaSeActivo = true;
        if (TryGetComponent(out Collider col))
            col.enabled = false;

        sustoCoroutine = StartCoroutine(EfectoSusto());
    }

    public void DetenerSusto()
    {
        if (sustoCoroutine != null)
        {
            StopCoroutine(sustoCoroutine);
            sustoCoroutine = null;
        }

        if (imagenSusto != null)
            imagenSusto.SetActive(false);

        UtilidadesJuego.DetenerAudio(audioSusto);
        UtilidadesJuego.DetenerAudio(audioLatido);
    }

    private IEnumerator EfectoSusto()
    {
        Vector3 posOriginal = imagenSusto != null ? imagenSusto.transform.localPosition : Vector3.zero;
        if (imagenSusto != null) imagenSusto.SetActive(true);
        if (audioSusto != null) audioSusto.Play();
        if (audioLatido != null) audioLatido.Play();

        float tiempo = 0f;
        while (tiempo < duracionSusto)
        {
            if (imagenSusto != null)
            {
                imagenSusto.transform.localPosition = posOriginal + new Vector3(
                    Random.Range(-fuerzaSacudida, fuerzaSacudida),
                    Random.Range(-fuerzaSacudida, fuerzaSacudida),
                    0f
                );
            }
            tiempo += Time.deltaTime;
            yield return null;
        }

        if (imagenSusto != null)
        {
            imagenSusto.transform.localPosition = posOriginal;
            imagenSusto.SetActive(false);
        }

        if (activarFogDespuesDelSusto)
        {
            ControladorFog.ObtenerOCrear().ActivarFogTemporal(
                cantidadFog,
                duracionAparicionFog,
                duracionFog,
                duracionDesvanecimientoFog
            );

            if (duracionFog > 0f)
                yield return new WaitForSeconds(duracionFog);
        }

        UtilidadesJuego.DetenerAudio(audioLatido);
        Destroy(gameObject);
    }
}
