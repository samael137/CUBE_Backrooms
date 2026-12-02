using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Control de IA para el enemigo Bacteria Perseguidor en los Backrooms.
/// Patrulla por el escenario buscando al jugador. Al detectarlo, corre hacia él.
/// Al atraparlo, frena, pasa a IDLE, enfoca la cámara a su cabeza y genera sacudida con rugido de muerte.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class BacteriaPerseguidor : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform jugador;             // El objeto Player a perseguir
    public Camera camaraJugador;          // La cámara en primera persona

    [Header("Distancias")]
    public float distanciaDeteccion = 12f; // Distancia para empezar a perseguir
    public float distanciaAtaque = 2.0f;   // Distancia donde te atrapa frente a frente

    [Header("Velocidades")]
    public float velocidadPatrullaje = 1.8f;   // Velocidad al deambular
    public float velocidadAlerta = 5.5f;       // Velocidad al ir a investigar un lugar
    public float velocidadPersecucion = 3.6f;  // Velocidad al perseguir

    [Header("Patrullaje / Deambular")]
    public bool patrullajeActivo = true;
    public float radioPatrullaje = 15f;        // Radio alrededor para buscar nuevo destino
    public float tiempoEsperaMin = 2.0f;       // Tiempo mínimo que espera al llegar a un punto
    public float tiempoEsperaMax = 4.0f;       // Tiempo máximo que espera al llegar a un punto

    [Header("Animación")]
    public Animator animator;

    [Header("Audio")]
    public AudioSource audioEnemigo;
    public AudioClip clipPersecucion;
    public AudioSource audioGritoMuerte;

    [Header("Audio Corazón (Cercanía)")]
    public AudioSource audioCorazon;
    public float distanciaCorazon = 14f;
    public float volumenMaxCorazon = 1f;

    [Header("Muerte / Jumpscare")]
    public Transform puntoCabeza;          // Hueso Bip001_Head
    public float fuerzaTemblorCamara = 0.08f;
    public float duracionSusto = 4.0f;
    public float fovZoomFinal = 38f;       // Zoom gradual y suave al ser atrapado
    public GameObject panelGameOver;       // Panel de Game Over (Paso 3)

    private NavMeshAgent agent;
    private float aceleracionOriginal = 8f;
    private bool persiguiendo = false;
    private bool investigando = false;
    private bool atrapado = false;
    private bool esperandoEnPunto = false;
    private float timerEspera = 0f;

    void Start()
    {
        InicializarAgenteYReferencias();
        InicializarAudioPersecucion();

        if (audioCorazon != null)
        {
            audioCorazon.loop = true;
            audioCorazon.volume = 0f;
        }

        if (patrullajeActivo)
            BuscarNuevoPuntoPatrulla();
    }

    void Update()
    {
        if (atrapado) return; // Al atraparte, se frena y el Animator queda en Idle

        ActualizarLatidoCorazon();
        ActualizarAnimacion(agent.velocity.magnitude);

        if (IntentarPerseguirJugador())
            return;

        if (persiguiendo)
            DetenerPersecucion();

        if (investigando)
        {
            ActualizarInvestigacion();
            return;
        }

        if (patrullajeActivo)
            ActualizarPatrullaje();
    }

    private void InicializarAgenteYReferencias()
    {
        agent = GetComponent<NavMeshAgent>();
        aceleracionOriginal = agent.acceleration;
        agent.speed = patrullajeActivo ? velocidadPatrullaje : velocidadPersecucion;
        agent.stoppingDistance = 0.5f;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (jugador == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                jugador = playerObj.transform;
        }

        if (camaraJugador == null && jugador != null)
            camaraJugador = jugador.GetComponentInChildren<Camera>();
    }

    private void InicializarAudioPersecucion()
    {
        if (audioEnemigo == null || clipPersecucion == null) return;

        audioEnemigo.clip = clipPersecucion;
        audioEnemigo.loop = true;
        audioEnemigo.playOnAwake = false;
    }

    private void ActualizarAnimacion(float velocidadActual)
    {
        if (animator != null)
            animator.SetFloat("Velocidad", velocidadActual);
    }

    /// <summary>
    /// Comprueba si el jugador está dentro del rango de detección y gestiona la persecución o captura.
    /// </summary>
    private bool IntentarPerseguirJugador()
    {
        if (jugador == null) return false;

        float distanciaAlJugador = Vector3.Distance(transform.position, jugador.position);
        if (distanciaAlJugador > distanciaDeteccion) return false;

        if (!persiguiendo)
            IniciarPersecucion();

        agent.SetDestination(jugador.position);

        if (distanciaAlJugador <= distanciaAtaque)
            AtraparJugador();

        return true;
    }

    private void IniciarPersecucion()
    {
        persiguiendo = true;
        investigando = false;
        esperandoEnPunto = false;
        agent.isStopped = false;
        agent.acceleration = aceleracionOriginal;
        agent.speed = velocidadPersecucion;
        agent.stoppingDistance = distanciaAtaque;

        if (audioEnemigo != null && !audioEnemigo.isPlaying)
            audioEnemigo.Play();
    }

    /// <summary>
    /// Envía a la Bacteria de inmediato hacia un punto de alerta. Si llega y no ve al jugador, vuelve a deambular.
    /// </summary>
    public void InvestigarLugar(Vector3 puntoObjetivo)
    {
        if (atrapado || persiguiendo || agent == null || !agent.isOnNavMesh) return;

        if (NavMesh.SamplePosition(puntoObjetivo, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            investigando = true;
            esperandoEnPunto = false;
            agent.isStopped = false;
            agent.acceleration = 20f;
            agent.speed = velocidadAlerta;
            agent.stoppingDistance = 0.5f;
            agent.SetDestination(hit.position);
        }
    }

    private void ActualizarInvestigacion()
    {
        if (agent.pathPending) return;

        if (!agent.hasPath || agent.remainingDistance <= agent.stoppingDistance + 0.3f)
            FinalizarInvestigacion();
    }

    private void FinalizarInvestigacion()
    {
        investigando = false;
        esperandoEnPunto = false;
        agent.acceleration = aceleracionOriginal;
        agent.speed = velocidadPatrullaje;
        agent.stoppingDistance = 0.5f;

        if (patrullajeActivo)
            BuscarNuevoPuntoPatrulla();
    }

    private void DetenerPersecucion()
    {
        persiguiendo = false;
        agent.speed = velocidadPatrullaje;
        agent.stoppingDistance = 0.5f;

        if (audioEnemigo != null && audioEnemigo.isPlaying)
            audioEnemigo.Stop();

        if (audioCorazon != null && audioCorazon.isPlaying)
            audioCorazon.Stop();

        BuscarNuevoPuntoPatrulla();
    }

    private void ActualizarPatrullaje()
    {
        // Si no tiene ruta o está atascado, buscar nuevo punto
        if (!agent.hasPath && !esperandoEnPunto)
        {
            BuscarNuevoPuntoPatrulla();
            return;
        }

        // Si ya llegó cerca del punto de patrullaje
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.3f)
        {
            if (!esperandoEnPunto)
            {
                esperandoEnPunto = true;
                timerEspera = Random.Range(tiempoEsperaMin, tiempoEsperaMax);
            }
            else
            {
                timerEspera -= Time.deltaTime;
                if (timerEspera <= 0f)
                {
                    esperandoEnPunto = false;
                    BuscarNuevoPuntoPatrulla();
                }
            }
        }
    }

    private void BuscarNuevoPuntoPatrulla()
    {
        Vector3 direccionAleatoria = Random.insideUnitSphere * radioPatrullaje;
        direccionAleatoria += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(direccionAleatoria, out hit, radioPatrullaje, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    void AtraparJugador()
    {
        atrapado = true;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;

        // 1. Poner a la bacteria en IDLE inmediatamente
        if (animator != null)
        {
            animator.SetFloat("Velocidad", 0f);
        }

        // 2. Congelar movimiento del jugador
        if (jugador != null)
        {
            SimpleTerrorPlayer scriptPlayer = jugador.GetComponent<SimpleTerrorPlayer>();
            if (scriptPlayer != null)
                scriptPlayer.enabled = false;
        }

        StartCoroutine(CinematicaMuerte());
    }

    IEnumerator CinematicaMuerte()
    {
        if (audioEnemigo != null && audioEnemigo.isPlaying)
            audioEnemigo.Stop();

        if (audioCorazon != null && audioCorazon.isPlaying)
            audioCorazon.Stop();

        if (audioGritoMuerte != null)
            audioGritoMuerte.Play();

        // Que la bacteria mire fijamente al jugador
        transform.LookAt(new Vector3(jugador.position.x, transform.position.y, jugador.position.z));

        yield return StartCoroutine(EjecutarEnfoqueYTemblorCamara());

        MostrarPantallaGameOver();
    }

    private IEnumerator EjecutarEnfoqueYTemblorCamara()
    {
        Vector3 posOriginalCamara = (camaraJugador != null) ? camaraJugador.transform.localPosition : Vector3.zero;
        float fovOriginal = (camaraJugador != null) ? camaraJugador.fieldOfView : 60f;
        float tiempo = 0f;

        while (tiempo < duracionSusto)
        {
            float progreso = Mathf.Clamp01(tiempo / duracionSusto);
            float progresoSuave = Mathf.SmoothStep(0f, 1f, progreso);

            if (camaraJugador != null)
            {
                Vector3 objetivo = (puntoCabeza != null) ? puntoCabeza.position : transform.position;
                Vector3 dir = (objetivo - camaraJugador.transform.position).normalized;
                Quaternion rotDeseada = Quaternion.LookRotation(dir);
                camaraJugador.transform.rotation = Quaternion.Slerp(camaraJugador.transform.rotation, rotDeseada, Time.deltaTime * 18f);

                float temblorX = Random.Range(-fuerzaTemblorCamara, fuerzaTemblorCamara);
                float temblorY = Random.Range(-fuerzaTemblorCamara, fuerzaTemblorCamara);
                camaraJugador.transform.localPosition = posOriginalCamara + new Vector3(temblorX, temblorY, 0f);

                camaraJugador.fieldOfView = Mathf.Lerp(fovOriginal, fovZoomFinal, progresoSuave);
            }

            tiempo += Time.deltaTime;
            yield return null;
        }

        if (camaraJugador != null)
        {
            camaraJugador.transform.localPosition = posOriginalCamara;
            camaraJugador.fieldOfView = fovZoomFinal;
        }
    }

    private void ActualizarLatidoCorazon()
    {
        if (audioCorazon == null || jugador == null) return;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (distancia <= distanciaCorazon)
        {
            float cercania = 1f - Mathf.Clamp01(distancia / distanciaCorazon);
            if (!audioCorazon.isPlaying)
                audioCorazon.Play();

            audioCorazon.volume = Mathf.Lerp(audioCorazon.volume, cercania * volumenMaxCorazon, Time.deltaTime * 5f);
        }
        else if (audioCorazon.isPlaying)
        {
            audioCorazon.volume = Mathf.Lerp(audioCorazon.volume, 0f, Time.deltaTime * 5f);
            if (audioCorazon.volume < 0.01f)
            {
                audioCorazon.volume = 0f;
                audioCorazon.Stop();
            }
        }
    }

    private void MostrarPantallaGameOver()
    {
        GameOverManager manager = FindFirstObjectByType<GameOverManager>();
        if (manager != null)
        {
            manager.MostrarGameOver();
        }
        else if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        Debug.Log(">>> PANTALLA GAME OVER <<<");
    }
}
