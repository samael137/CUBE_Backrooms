using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Control de IA para el enemigo Bacteria Perseguidor en los Backrooms.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class BacteriaPerseguidor : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform jugador;

    [Header("Distancias")]
    public float distanciaDeteccion = 12f;
    public float distanciaAtaque = 2.0f;

    [Header("Velocidades")]
    public float velocidadPatrullaje = 1.8f;
    public float velocidadAlerta = 5.5f;
    public float velocidadPersecucion = 3.6f;

    [Header("Patrullaje / Deambular")]
    public bool patrullajeActivo = true;
    public float radioPatrullaje = 15f;
    public float tiempoEsperaMin = 2.0f;
    public float tiempoEsperaMax = 4.0f;

    [Header("Animación")]
    public Animator animator;

    [Header("Audio")]
    public AudioSource audioEnemigo;
    public AudioClip clipPersecucion;
    public float duracionFadePersecucion = 2.5f;

    [Header("Audio Corazón (Cercanía)")]
    public AudioSource audioCorazon;
    public float distanciaCorazon = 14f;
    public float volumenMaxCorazon = 1f;

    [Header("Fog en Persecución")]
    public bool activarFogPersecucion = true;
    [Range(0f, 2f)]
    [Tooltip("Cantidad de fog durante la persecución (0 = sin cambio, 1 = normal, 2 = muy denso).")]
    public float cantidadFog = 1f;
    [Tooltip("Distancia máxima durante la persecución para activar el fog (0 = usar distanciaDeteccion).")]
    public float distanciaFogPersecucion = 0f;
    public float duracionAparicionFog = 0.8f;
    public float duracionDesaparicionFog = 2.5f;

    [Header("Captura")]
    public BacteriaCaptura bacteriaCaptura;

    private NavMeshAgent agent;
    private float aceleracionOriginal = 8f;
    private float volumenOriginalPersecucion = 1f;
    private Coroutine fadePersecucionCoroutine;
    private bool persiguiendo;
    private bool investigando;
    private bool atrapado;
    private bool esperandoEnPunto;
    private float timerEspera;
    private ControladorFog controladorFog;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        aceleracionOriginal = agent.acceleration;
        ConfigurarAgente(patrullajeActivo ? velocidadPatrullaje : velocidadPersecucion, 0.5f, aceleracionOriginal);

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (jugador == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) jugador = playerObj.transform;
        }

        if (audioEnemigo != null)
        {
            volumenOriginalPersecucion = audioEnemigo.volume;
            if (clipPersecucion != null)
            {
                audioEnemigo.clip = clipPersecucion;
                audioEnemigo.loop = true;
                audioEnemigo.playOnAwake = false;
            }
        }

        if (audioCorazon != null)
        {
            audioCorazon.loop = true;
            audioCorazon.volume = 0f;
        }

        if (bacteriaCaptura == null)
            bacteriaCaptura = GetComponent<BacteriaCaptura>();

        if (patrullajeActivo)
            BuscarNuevoPuntoPatrulla();

        controladorFog = ControladorFog.ObtenerOCrear();
    }

    private void OnDisable()
    {
        if (controladorFog != null)
            controladorFog.LiberarFuente(GetInstanceID());
    }

    void Update()
    {
        if (atrapado) return;

        ActualizarLatidoCorazon();

        if (animator != null)
            animator.SetFloat("Velocidad", agent.velocity.magnitude);

        if (IntentarPerseguirJugador())
        {
            ActualizarFogPersecucion();
            return;
        }

        if (persiguiendo)
        {
            persiguiendo = false;
            ConfigurarAgente(velocidadPatrullaje, 0.5f, aceleracionOriginal);

            if (audioEnemigo != null && audioEnemigo.isPlaying && fadePersecucionCoroutine == null)
                fadePersecucionCoroutine = StartCoroutine(DesvanecerAudioPersecucion());

            BuscarNuevoPuntoPatrulla();
        }

        ActualizarFogPersecucion();

        if (investigando)
        {
            ActualizarInvestigacion();
            return;
        }

        if (patrullajeActivo)
            ActualizarPatrullaje();
    }

    private void ConfigurarAgente(float velocidad, float distanciaParada, float aceleracion)
    {
        agent.isStopped = false;
        agent.speed = velocidad;
        agent.stoppingDistance = distanciaParada;
        agent.acceleration = aceleracion;
    }

    private bool IntentarPerseguirJugador()
    {
        if (jugador == null) return false;

        float distancia = Vector3.Distance(transform.position, jugador.position);
        if (distancia > distanciaDeteccion) return false;

        if (!persiguiendo)
        {
            persiguiendo = true;
            investigando = false;
            esperandoEnPunto = false;
            ConfigurarAgente(velocidadPersecucion, distanciaAtaque, aceleracionOriginal);

            if (fadePersecucionCoroutine != null)
            {
                StopCoroutine(fadePersecucionCoroutine);
                fadePersecucionCoroutine = null;
            }

            if (audioEnemigo != null)
            {
                audioEnemigo.volume = volumenOriginalPersecucion;
                if (!audioEnemigo.isPlaying)
                    audioEnemigo.Play();
            }
        }

        agent.SetDestination(jugador.position);

        if (distancia <= distanciaAtaque)
            AtraparJugador();

        return true;
    }

    public void InvestigarLugar(Vector3 puntoObjetivo)
    {
        if (atrapado || persiguiendo || agent == null || !agent.isOnNavMesh) return;

        if (NavMesh.SamplePosition(puntoObjetivo, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            investigando = true;
            esperandoEnPunto = false;
            ConfigurarAgente(velocidadAlerta, 0.5f, 20f);
            agent.SetDestination(hit.position);
        }
    }

    private void ActualizarInvestigacion()
    {
        if (agent.pathPending) return;
        if (agent.hasPath && agent.remainingDistance > agent.stoppingDistance + 0.3f) return;

        investigando = false;
        esperandoEnPunto = false;
        ConfigurarAgente(velocidadPatrullaje, 0.5f, aceleracionOriginal);

        if (patrullajeActivo)
            BuscarNuevoPuntoPatrulla();
    }

    private void ActualizarPatrullaje()
    {
        if (!agent.hasPath && !esperandoEnPunto)
        {
            BuscarNuevoPuntoPatrulla();
            return;
        }

        if (agent.pathPending || agent.remainingDistance > agent.stoppingDistance + 0.3f) return;

        if (!esperandoEnPunto)
        {
            esperandoEnPunto = true;
            timerEspera = Random.Range(tiempoEsperaMin, tiempoEsperaMax);
            return;
        }

        timerEspera -= Time.deltaTime;
        if (timerEspera <= 0f)
        {
            esperandoEnPunto = false;
            BuscarNuevoPuntoPatrulla();
        }
    }

    private void BuscarNuevoPuntoPatrulla()
    {
        Vector3 puntoAleatorio = transform.position + Random.insideUnitSphere * radioPatrullaje;
        if (NavMesh.SamplePosition(puntoAleatorio, out NavMeshHit hit, radioPatrullaje, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    private void AtraparJugador()
    {
        atrapado = true;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;

        if (animator != null)
            animator.SetFloat("Velocidad", 0f);

        if (jugador != null && jugador.TryGetComponent(out SimpleTerrorPlayer scriptPlayer))
            scriptPlayer.enabled = false;

        UtilidadesJuego.DetenerAudio(audioEnemigo);
        UtilidadesJuego.DetenerAudio(audioCorazon);

        if (bacteriaCaptura != null)
            bacteriaCaptura.EjecutarCaptura();
    }

    private void ActualizarLatidoCorazon()
    {
        if (audioCorazon == null || jugador == null) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);
        bool cerca = distancia <= distanciaCorazon;
        float volumenObjetivo = cerca ? (1f - Mathf.Clamp01(distancia / distanciaCorazon)) * volumenMaxCorazon : 0f;

        if (cerca && !audioCorazon.isPlaying)
            audioCorazon.Play();

        audioCorazon.volume = Mathf.Lerp(audioCorazon.volume, volumenObjetivo, Time.deltaTime * 5f);

        if (!cerca && audioCorazon.isPlaying && audioCorazon.volume < 0.01f)
        {
            audioCorazon.volume = 0f;
            audioCorazon.Stop();
        }
    }

    private IEnumerator DesvanecerAudioPersecucion()
    {
        float volumenInicio = audioEnemigo.volume;
        float tiempo = 0f;

        while (tiempo < duracionFadePersecucion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tiempo / duracionFadePersecucion));
            audioEnemigo.volume = Mathf.Lerp(volumenInicio, 0f, t);
            yield return null;
        }

        audioEnemigo.Stop();
        audioEnemigo.volume = volumenOriginalPersecucion;
        fadePersecucionCoroutine = null;
    }

    public void DesactivarEnemigo()
    {
        atrapado = true;
        persiguiendo = false;
        investigando = false;

        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }

        if (animator != null)
            animator.SetFloat("Velocidad", 0f);

        if (fadePersecucionCoroutine != null)
        {
            StopCoroutine(fadePersecucionCoroutine);
            fadePersecucionCoroutine = null;
        }

        UtilidadesJuego.DetenerAudio(audioEnemigo);
        UtilidadesJuego.DetenerAudio(audioCorazon);

        if (controladorFog != null)
            controladorFog.LiberarFuente(GetInstanceID());
    }

    private void ActualizarFogPersecucion()
    {
        if (controladorFog == null)
            controladorFog = ControladorFog.ObtenerOCrear();

        float rangoFog = distanciaFogPersecucion > 0f ? distanciaFogPersecucion : distanciaDeteccion;
        bool cercaYPersiguiendo = activarFogPersecucion && !atrapado && persiguiendo && jugador != null &&
                                  Vector3.Distance(transform.position, jugador.position) <= rangoFog;

        controladorFog.EstablecerPersecucion(
            GetInstanceID(),
            cercaYPersiguiendo ? cantidadFog : 0f,
            duracionAparicionFog,
            duracionDesaparicionFog
        );
    }
}
