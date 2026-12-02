using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Jumpscare clásico con sacudida de imagen, sonido y oscurecimiento con desvanecimiento.
/// </summary>
public class JumpscareTrigger : MonoBehaviour
{
    [Header("Oscuridad Realista (Volume)")]
    public GameObject volumenOscuridad;
    public float tiempoRetencionOscuridad = 1.0f;
    public float tiempoDesvanecimiento = 1.5f;

    [Header("Elementos del Susto")]
    public GameObject imagenSusto;
    public AudioSource audioSusto;
    public AudioSource audioLatido;
    public float duracionSusto = 1.2f;

    [Header("Efecto de Sacudida (Shake)")]
    public float fuerzaSacudida = 25f;

    private bool yaSeActivo;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || yaSeActivo) return;

        yaSeActivo = true;
        if (TryGetComponent(out Collider col))
            col.enabled = false;

        StartCoroutine(EfectoSusto());
    }

    private IEnumerator EfectoSusto()
    {
        Volume vol = null;
        if (volumenOscuridad != null)
        {
            volumenOscuridad.SetActive(true);
            vol = volumenOscuridad.GetComponent<Volume>();
            if (vol != null) vol.weight = 1f;
        }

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

        if (tiempoRetencionOscuridad > 0f)
            yield return new WaitForSeconds(tiempoRetencionOscuridad);

        if (tiempoDesvanecimiento > 0f)
        {
            if (vol != null)
            {
                float fade = 0f;
                while (fade < tiempoDesvanecimiento)
                {
                    fade += Time.deltaTime;
                    vol.weight = Mathf.Lerp(1f, 0f, fade / tiempoDesvanecimiento);
                    yield return null;
                }
                vol.weight = 0f;
            }
            else
            {
                yield return new WaitForSeconds(tiempoDesvanecimiento);
            }
        }

        if (volumenOscuridad != null)
        {
            volumenOscuridad.SetActive(false);
            if (vol != null) vol.weight = 1f;
        }

        UtilidadesJuego.DetenerAudio(audioLatido);
        Destroy(gameObject);
    }
}
