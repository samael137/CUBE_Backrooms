using System.Collections;
using UnityEngine;

/// <summary>
/// Controla el parpadeo errático y los apagones estilo película de terror / Backrooms.
/// </summary>
public class HorrorFlickerLight : MonoBehaviour
{
    [Header("Componentes")]
    public Light targetLight;
    public Renderer bulbRenderer;

    [Header("Intensidad")]
    public float baseIntensity = 4.0f;
    public float minFlickerIntensity = 0.2f;

    [Header("Tiempos de Parpadeo Rápido")]
    public float minFlickerSpeed = 0.04f;
    public float maxFlickerSpeed = 0.15f;

    [Header("Apagón Total (Blackout)")]
    public bool enableBlackouts = true;
    public float minTimeBetweenBlackouts = 6.0f;
    public float maxTimeBetweenBlackouts = 16.0f;
    public float minBlackoutDuration = 0.8f;
    public float maxBlackoutDuration = 3.5f;

    private Material bulbMaterial;
    private Color originalEmissionColor;
    private bool isBlackout;

    private void Awake()
    {
        if (targetLight == null)
            targetLight = GetComponent<Light>();

        if (targetLight != null)
            baseIntensity = targetLight.intensity;

        UtilidadesJuego.PrepararEmision(bulbRenderer, out bulbMaterial, out originalEmissionColor);
    }

    private void Start()
    {
        if (targetLight == null) return;

        StartCoroutine(FlickerLoop());
        if (enableBlackouts)
            StartCoroutine(BlackoutLoop());
    }

    private IEnumerator FlickerLoop()
    {
        while (true)
        {
            if (!isBlackout)
            {
                float roll = Random.value;
                float intensidad = roll > 0.45f
                    ? Random.Range(baseIntensity * 0.75f, baseIntensity)
                    : (roll > 0.15f ? Random.Range(minFlickerIntensity, baseIntensity * 0.45f) : 0f);
                SetLight(intensidad);
            }

            yield return new WaitForSeconds(Random.Range(minFlickerSpeed, maxFlickerSpeed));
        }
    }

    private IEnumerator BlackoutLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minTimeBetweenBlackouts, maxTimeBetweenBlackouts));

            int sparks = Random.Range(3, 6);
            for (int i = 0; i < sparks; i++)
            {
                SetLight(0f);
                yield return new WaitForSeconds(0.04f);
                SetLight(baseIntensity * 1.2f);
                yield return new WaitForSeconds(0.05f);
            }

            isBlackout = true;
            SetLight(0f);
            yield return new WaitForSeconds(Random.Range(minBlackoutDuration, maxBlackoutDuration));

            isBlackout = false;
            SetLight(baseIntensity);
        }
    }

    private void SetLight(float intensity)
    {
        targetLight.intensity = intensity;
        targetLight.enabled = intensity > 0.01f;

        float factor = (intensity > 0.01f && baseIntensity > 0f) ? intensity / baseIntensity : 0f;
        UtilidadesJuego.AplicarEmision(bulbMaterial, originalEmissionColor, factor);
    }
}
