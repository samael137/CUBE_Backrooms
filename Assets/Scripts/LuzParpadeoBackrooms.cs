using System.Collections;
using UnityEngine;

/// <summary>
/// Hace que una luz parpadee de forma aleatoria e independiente,
/// con pausas largas entre cada evento de parpadeo.
/// </summary>
[RequireComponent(typeof(Light))]
public class LuzParpadeoBackrooms : MonoBehaviour
{
    [Header("Intervalo largo entre parpadeos (segundos)")]
    public float tiempoMinEntreParpadeos = 8f;
    public float tiempoMaxEntreParpadeos = 25f;

    [Header("Duración de cada ráfaga de parpadeo")]
    public int parpadeosMinPorRafaga = 2;
    public int parpadeosMaxPorRafaga = 5;
    public float velocidadParpadeoMin = 0.04f;
    public float velocidadParpadeoMax = 0.14f;

    [Header("Intensidad al parpadear")]
    [Range(0f, 1f)]
    public float intensidadMinima = 0.05f;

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

        if (rendererEmisivo != null)
        {
            materialEmisivo = rendererEmisivo.material;
            if (materialEmisivo.HasProperty("_EmissionColor"))
                colorEmisionOriginal = materialEmisivo.GetColor("_EmissionColor");
        }

        StartCoroutine(CicloParpadeo());
    }

    IEnumerator CicloParpadeo()
    {
        // Desfase inicial aleatorio para que no todas las luces empiecen igual
        yield return new WaitForSeconds(Random.Range(0f, tiempoMaxEntreParpadeos));

        while (true)
        {
            int cantidad = Random.Range(parpadeosMinPorRafaga, parpadeosMaxPorRafaga + 1);

            for (int i = 0; i < cantidad; i++)
            {
                // Apagar / bajar intensidad
                float factor = Random.Range(intensidadMinima, 0.35f);
                AplicarIntensidad(factor);
                yield return new WaitForSeconds(Random.Range(velocidadParpadeoMin, velocidadParpadeoMax));

                // Encender de nuevo
                AplicarIntensidad(1f);
                yield return new WaitForSeconds(Random.Range(velocidadParpadeoMin, velocidadParpadeoMax));
            }

            // Esperar un buen rato hasta el próximo parpadeo
            float espera = Random.Range(tiempoMinEntreParpadeos, tiempoMaxEntreParpadeos);
            yield return new WaitForSeconds(espera);
        }
    }

    void AplicarIntensidad(float factor)
    {
        if (luz != null)
            luz.intensity = intensidadOriginal * factor;

        if (materialEmisivo != null && materialEmisivo.HasProperty("_EmissionColor"))
            materialEmisivo.SetColor("_EmissionColor", colorEmisionOriginal * factor);
    }
}
