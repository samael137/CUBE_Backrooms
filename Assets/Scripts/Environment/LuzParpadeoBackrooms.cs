using System.Collections;
using UnityEngine;

/// <summary>
/// Parpadea la luz de forma fija (sin aleatoriedad) y luego la deja encendida un tiempo.
/// </summary>
[RequireComponent(typeof(Light))]
public class LuzParpadeoBackrooms : MonoBehaviour
{
    [Header("Tiempos fijos (segundos)")]
    public float tiempoSinParpadear = 10f;
    public int cantidadParpadeos = 4;
    public float duracionParpadeo = 0.08f;

    [Header("Intensidad al parpadear")]
    [Range(0f, 1f)]
    public float intensidadApagada = 0.05f;

    [Header("Opcional: Panel emisivo")]
    public Renderer rendererEmisivo;

    private Light luz;
    private float intensidadOriginal;
    private Material materialEmisivo;
    private Color colorEmisionOriginal;

    void Start()
    {
        luz = GetComponent<Light>();
        intensidadOriginal = luz.intensity;
        UtilidadesJuego.PrepararEmision(rendererEmisivo, out materialEmisivo, out colorEmisionOriginal);
        StartCoroutine(CicloParpadeo());
    }

    IEnumerator CicloParpadeo()
    {
        WaitForSeconds esperaParpadeo = new WaitForSeconds(duracionParpadeo);
        WaitForSeconds esperaFija = new WaitForSeconds(tiempoSinParpadear);

        while (true)
        {
            for (int i = 0; i < cantidadParpadeos; i++)
            {
                AplicarIntensidad(intensidadApagada);
                yield return esperaParpadeo;

                AplicarIntensidad(1f);
                yield return esperaParpadeo;
            }

            yield return esperaFija;
        }
    }

    void AplicarIntensidad(float factor)
    {
        if (luz != null)
            luz.intensity = intensidadOriginal * factor;

        UtilidadesJuego.AplicarEmision(materialEmisivo, colorEmisionOriginal, factor);
    }
}
