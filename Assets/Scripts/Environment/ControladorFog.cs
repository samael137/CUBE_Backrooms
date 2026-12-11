using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Administra de forma centralizada el Fog actual de la escena (RenderSettings)
/// combinando persecuciones activas y efectos temporales como el jumpscare.
/// </summary>
public class ControladorFog : MonoBehaviour
{
    private static ControladorFog instancia;

    [Header("Límites del Fog (con cantidadFog = 1)")]
    public float densidadMaximaExpCuadrada = 0.18f;
    public float densidadMaximaExponencial = 0.25f;
    public float distanciaFinLinealMinima = 2.7f;

    private bool fogBaseActivo;
    private FogMode modoBase;
    private float densidadBase;
    private float inicioBase;
    private float finBase;

    private readonly Dictionary<int, float> fuentesPersecucion = new Dictionary<int, float>();
    private float duracionSubidaPersecucion = 0.8f;
    private float duracionBajadaPersecucion = 2.5f;

    private float intensidadActual;
    private float intensidadTemporal;
    private float intensidadObjetivoTemporal = 1f;
    private float duracionSubidaTemporal = 0.35f;
    private float tiempoRestanteRetencionTemporal;
    private float duracionBajadaTemporal = 2.5f;
    private bool subiendoTemporal;

    public static ControladorFog ObtenerOCrear()
    {
        if (instancia != null) return instancia;

        instancia = FindFirstObjectByType<ControladorFog>();
        if (instancia != null) return instancia;

        GameObject obj = new GameObject("[ControladorFog]");
        instancia = obj.AddComponent<ControladorFog>();
        return instancia;
    }

    public static void ReiniciarSiExiste()
    {
        if (instancia != null)
            instancia.RestaurarInmediato();
    }

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        CapturarFogBase();
    }

    private void OnDestroy()
    {
        if (instancia == this)
        {
            RestaurarFogBase();
            instancia = null;
        }
    }

    private void CapturarFogBase()
    {
        fogBaseActivo = RenderSettings.fog;
        modoBase = RenderSettings.fogMode;
        densidadBase = RenderSettings.fogDensity;
        inicioBase = RenderSettings.fogStartDistance;
        finBase = RenderSettings.fogEndDistance;
    }

    public void EstablecerPersecucion(int idFuente, float cantidadObjetivo, float duracionAparicion, float duracionDesaparicion)
    {
        fuentesPersecucion[idFuente] = Mathf.Max(0f, cantidadObjetivo);
        if (duracionAparicion > 0f) duracionSubidaPersecucion = duracionAparicion;
        if (duracionDesaparicion > 0f) duracionBajadaPersecucion = duracionDesaparicion;
    }

    public void LiberarFuente(int idFuente)
    {
        fuentesPersecucion.Remove(idFuente);
    }

    public void ActivarFogTemporal(float cantidadObjetivo, float duracionAparicion, float duracionRetencion, float duracionDesaparicion)
    {
        intensidadObjetivoTemporal = Mathf.Max(0f, cantidadObjetivo);
        if (intensidadObjetivoTemporal <= 0f) return;

        duracionSubidaTemporal = Mathf.Max(0.01f, duracionAparicion);
        tiempoRestanteRetencionTemporal = Mathf.Max(0f, duracionRetencion);
        duracionBajadaTemporal = Mathf.Max(0.05f, duracionDesaparicion);
        subiendoTemporal = true;
    }

    public void RestaurarInmediato()
    {
        fuentesPersecucion.Clear();
        intensidadTemporal = 0f;
        tiempoRestanteRetencionTemporal = 0f;
        subiendoTemporal = false;
        intensidadActual = 0f;
        RestaurarFogBase();
    }

    private void Update()
    {
        ActualizarFogTemporal();

        float objetivoPersecucion = 0f;
        foreach (float cantidad in fuentesPersecucion.Values)
        {
            if (cantidad > objetivoPersecucion)
                objetivoPersecucion = cantidad;
        }

        bool hayPersecucionActiva = objetivoPersecucion > 0.001f;
        float objetivoTotal = Mathf.Max(objetivoPersecucion, intensidadTemporal);

        float duracionCambio;
        if (objetivoTotal > intensidadActual)
        {
            duracionCambio = subiendoTemporal && intensidadTemporal >= objetivoPersecucion
                ? duracionSubidaTemporal
                : duracionSubidaPersecucion;
        }
        else
        {
            duracionCambio = !hayPersecucionActiva && intensidadTemporal > 0.001f
                ? duracionBajadaTemporal
                : duracionBajadaPersecucion;
        }

        float escalaVelocidad = Mathf.Max(1f, Mathf.Max(intensidadActual, objetivoTotal));
        float paso = (Time.deltaTime * escalaVelocidad) / Mathf.Max(0.01f, duracionCambio);

        intensidadActual = hayPersecucionActiva
            ? Mathf.MoveTowards(intensidadActual, objetivoTotal, paso)
            : Mathf.Max(intensidadTemporal, Mathf.MoveTowards(intensidadActual, objetivoTotal, paso));

        AplicarFog(intensidadActual);
    }

    private void ActualizarFogTemporal()
    {
        if (subiendoTemporal)
        {
            float pasoSubida = (Time.deltaTime * Mathf.Max(1f, intensidadObjetivoTemporal)) / Mathf.Max(0.01f, duracionSubidaTemporal);
            intensidadTemporal = Mathf.MoveTowards(intensidadTemporal, intensidadObjetivoTemporal, pasoSubida);

            if (intensidadTemporal >= intensidadObjetivoTemporal - 0.001f)
            {
                intensidadTemporal = intensidadObjetivoTemporal;
                subiendoTemporal = false;
            }
            return;
        }

        if (tiempoRestanteRetencionTemporal > 0f)
        {
            tiempoRestanteRetencionTemporal -= Time.deltaTime;
            return;
        }

        if (intensidadTemporal > 0f)
        {
            float pasoBajada = (Time.deltaTime * Mathf.Max(1f, intensidadObjetivoTemporal)) / Mathf.Max(0.01f, duracionBajadaTemporal);
            intensidadTemporal = Mathf.MoveTowards(intensidadTemporal, 0f, pasoBajada);
        }
    }

    private void AplicarFog(float intensidad)
    {
        if (intensidad <= 0.0001f)
        {
            RestaurarFogBase();
            return;
        }

        float factor = intensidad <= 1f
            ? Mathf.SmoothStep(0f, 1f, intensidad)
            : intensidad;

        RenderSettings.fog = true;

        switch (modoBase)
        {
            case FogMode.Linear:
                float finEnUno = Mathf.Max(0.8f, Mathf.Min(finBase * 0.45f, distanciaFinLinealMinima));
                float tLineal = Mathf.Clamp01(factor);
                RenderSettings.fogStartDistance = Mathf.Lerp(inicioBase, 0f, tLineal);
                RenderSettings.fogEndDistance = factor > 1f
                    ? Mathf.Max(0.4f, finEnUno / factor)
                    : Mathf.Lerp(finBase, finEnUno, tLineal);
                break;

            case FogMode.Exponential:
                float densidadMinExp = fogBaseActivo ? densidadBase : 0f;
                float densidadObjExp = Mathf.Max(densidadMinExp * 4f, densidadMaximaExponencial);
                RenderSettings.fogDensity = densidadMinExp + (densidadObjExp - densidadMinExp) * factor;
                break;

            case FogMode.ExponentialSquared:
            default:
                float densidadMinExpSq = fogBaseActivo ? densidadBase : 0f;
                float densidadObjExpSq = Mathf.Max(densidadMinExpSq * 5f, densidadMaximaExpCuadrada);
                RenderSettings.fogDensity = densidadMinExpSq + (densidadObjExpSq - densidadMinExpSq) * factor;
                break;
        }
    }

    private void RestaurarFogBase()
    {
        RenderSettings.fog = fogBaseActivo;
        RenderSettings.fogMode = modoBase;
        RenderSettings.fogDensity = densidadBase;
        RenderSettings.fogStartDistance = inicioBase;
        RenderSettings.fogEndDistance = finBase;
    }
}
