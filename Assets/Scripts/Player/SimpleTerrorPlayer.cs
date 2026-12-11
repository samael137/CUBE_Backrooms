using System.Collections;
using UnityEngine;

public class SimpleTerrorPlayer : MonoBehaviour
{
    [Header("Referencias")]
    public Transform camara;
    public CharacterController controller;

    [Header("Velocidades")]
    public float velocidadCaminar = 2.8f;
    public float velocidadCorrer = 5.0f;
    public float sensibilidadMouse = 2.0f;
    public float gravedad = 15.0f;

    [Header("Balanceo de Pasos (Headbob)")]
    public float velocidadPaso = 9.0f;
    public float alturaPaso = 0.035f;

    [Header("Cámara en Mano (Natural)")]
    public bool camaraNatural = true;
    public float intensidadPulso = 0.6f;
    public float velocidadPulso = 0.85f;
    public float inclinacionLateral = 1.2f;
    public float suavizadoMouse = 16f;

    [Header("Linterna Natural (Opcional)")]
    public Transform luzLinterna;
    public float balanceoLinterna = 2.5f;
    public float inerciaGiroLinterna = 2.5f;
    public float suavizadoLinterna = 10f;

    [Header("Audio: Pasos")]
    public AudioSource audioPasos;
    public AudioClip clipPaso;
    [Range(0f, 1f)] public float volumenPasos = 0.8f;

    [Header("Audio: Respiración")]
    public AudioSource audioRespiracion;
    public AudioClip clipRespiracion;
    [Range(0f, 1f)] public float volumenReposo = 0.2f;
    [Range(0f, 1f)] public float volumenCorriendo = 0.8f;

    [Header("Animación al Despertar")]
    public bool animacionDespertar = true;
    public float duracionLevantarse = 2.0f;

    private float rotacionX;
    private float velocidadY;
    private Vector3 posCamaraOriginal;
    private Quaternion rotLinternaOriginal = Quaternion.identity;
    private float timerPasos;
    private Vector3 velocidadActual;
    private float mouseXSuave;
    private float mouseYSuave;
    private float inclinacionActual;
    private bool pasoDisparado;
    private bool levantandose;

    void Start()
    {
        if (controller == null)
            controller = GetComponent<CharacterController>();

        if (camara != null)
            posCamaraOriginal = camara.localPosition;

        if (luzLinterna != null)
            rotLinternaOriginal = luzLinterna.localRotation;

        if (audioRespiracion != null && clipRespiracion != null)
        {
            audioRespiracion.clip = clipRespiracion;
            audioRespiracion.loop = true;
            audioRespiracion.volume = volumenReposo;
            audioRespiracion.Play();
        }

        UtilidadesJuego.ConfigurarCursor(true);

        if (animacionDespertar && camara != null)
            StartCoroutine(AnimacionLevantarseDelSuelo());
    }

    private void OnDisable()
    {
        DetenerSonidos();
    }

    public void DetenerSonidos()
    {
        UtilidadesJuego.DetenerAudio(audioRespiracion);
        UtilidadesJuego.DetenerAudio(audioPasos);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool bloqueado = Cursor.lockState == CursorLockMode.Locked && !Cursor.visible;
            UtilidadesJuego.ConfigurarCursor(!bloqueado);
        }

        if (levantandose) return;

        RotarCamara();

        bool corriendo = Input.GetKey(KeyCode.LeftShift);
        float velocidad = MoverJugador(corriendo);

        ActualizarBalanceoYPasos(corriendo, velocidad);
        ActualizarLinternaNatural(velocidad);
        ActualizarRespiracion(corriendo, velocidad);
    }

    private void RotarCamara()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadMouse;

        if (camaraNatural)
        {
            mouseXSuave = Mathf.Lerp(mouseXSuave, mouseX, Time.deltaTime * suavizadoMouse);
            mouseYSuave = Mathf.Lerp(mouseYSuave, mouseY, Time.deltaTime * suavizadoMouse);
        }
        else
        {
            mouseXSuave = mouseX;
            mouseYSuave = mouseY;
        }

        rotacionX = Mathf.Clamp(rotacionX - mouseYSuave, -80f, 80f);
        transform.Rotate(0f, mouseXSuave, 0f);

        if (camara == null) return;

        float pulsoX = 0f;
        float pulsoY = 0f;
        float pulsoZ = 0f;

        if (camaraNatural)
        {
            float t = Time.time * velocidadPulso;
            pulsoX = (Mathf.PerlinNoise(t, 0f) - 0.5f) * 2f * intensidadPulso;
            pulsoY = (Mathf.PerlinNoise(0f, t) - 0.5f) * 2f * intensidadPulso;
            pulsoZ = (Mathf.PerlinNoise(t, t) - 0.5f) * 2f * intensidadPulso;

            float objetivoInclinacion = -Input.GetAxisRaw("Horizontal") * inclinacionLateral;
            inclinacionActual = Mathf.Lerp(inclinacionActual, objetivoInclinacion, Time.deltaTime * 6f);
        }

        camara.localRotation = Quaternion.Euler(rotacionX + pulsoX, pulsoY, pulsoZ + inclinacionActual);
    }

    private float MoverJugador(bool corriendo)
    {
        Vector3 entrada = transform.right * Input.GetAxisRaw("Horizontal") + transform.forward * Input.GetAxisRaw("Vertical");
        Vector3 objetivo = entrada.normalized * (corriendo ? velocidadCorrer : velocidadCaminar);

        velocidadActual = Vector3.Lerp(velocidadActual, objetivo, Time.deltaTime * 6f);
        velocidadY = controller.isGrounded ? -2f : velocidadY - gravedad * Time.deltaTime;

        Vector3 movimiento = new Vector3(velocidadActual.x, velocidadY, velocidadActual.z);
        controller.Move(movimiento * Time.deltaTime);

        return new Vector2(velocidadActual.x, velocidadActual.z).magnitude;
    }

    private void ActualizarBalanceoYPasos(bool corriendo, float velocidad)
    {
        if (camara == null) return;

        if (!controller.isGrounded || velocidad <= 0.2f)
        {
            timerPasos = 0f;
            pasoDisparado = false;
            camara.localPosition = Vector3.Lerp(camara.localPosition, posCamaraOriginal, Time.deltaTime * 5f);
            return;
        }

        timerPasos += Time.deltaTime * velocidadPaso * (corriendo ? 1.4f : 1.0f);
        float seno = Mathf.Sin(timerPasos);
        float balanceoX = camaraNatural ? Mathf.Cos(timerPasos * 0.5f) * alturaPaso * 0.4f : 0f;
        camara.localPosition = new Vector3(
            posCamaraOriginal.x + balanceoX,
            posCamaraOriginal.y + seno * alturaPaso,
            posCamaraOriginal.z
        );

        if (seno < -0.85f && !pasoDisparado)
        {
            if (audioPasos != null && clipPaso != null)
                audioPasos.PlayOneShot(clipPaso, volumenPasos);
            pasoDisparado = true;
        }
        else if (seno > 0f)
        {
            pasoDisparado = false;
        }
    }

    private void ActualizarLinternaNatural(float velocidad)
    {
        if (luzLinterna == null || !camaraNatural) return;

        float factorMovimiento = Mathf.Clamp01(velocidad / velocidadCaminar);
        float t = Time.time * velocidadPulso;

        float pulsoX = (Mathf.PerlinNoise(t, 2f) - 0.5f) * 2f * intensidadPulso * 2f;
        float pulsoY = (Mathf.PerlinNoise(2f, t) - 0.5f) * 2f * intensidadPulso * 2f;

        float vaivenX = Mathf.Sin(timerPasos) * balanceoLinterna * factorMovimiento;
        float vaivenY = Mathf.Cos(timerPasos * 0.5f) * balanceoLinterna * 0.8f * factorMovimiento;

        float inerciaX = Mathf.Clamp(mouseYSuave * inerciaGiroLinterna, -7f, 7f);
        float inerciaY = Mathf.Clamp(-mouseXSuave * inerciaGiroLinterna, -9f, 9f);

        Quaternion objetivo = rotLinternaOriginal * Quaternion.Euler(pulsoX + vaivenX + inerciaX, pulsoY + vaivenY + inerciaY, 0f);
        luzLinterna.localRotation = Quaternion.Slerp(luzLinterna.localRotation, objetivo, Time.deltaTime * suavizadoLinterna);
    }

    private void ActualizarRespiracion(bool corriendo, float velocidad)
    {
        if (audioRespiracion == null) return;
        float deseado = (corriendo && velocidad > 0.2f) ? volumenCorriendo : volumenReposo;
        audioRespiracion.volume = Mathf.Lerp(audioRespiracion.volume, deseado, Time.deltaTime * 2f);
    }

    private IEnumerator AnimacionLevantarseDelSuelo()
    {
        levantandose = true;
        Vector3 posFinal = camara.localPosition;
        Vector3 posInicio = new Vector3(posFinal.x, posFinal.y - 1.0f, posFinal.z);
        Quaternion rotInicio = Quaternion.Euler(25f, 0f, 35f);

        float tiempo = 0f;
        while (tiempo < duracionLevantarse)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, tiempo / duracionLevantarse);
            camara.localPosition = Vector3.Lerp(posInicio, posFinal, t);
            camara.localRotation = Quaternion.Slerp(rotInicio, Quaternion.identity, t);
            yield return null;
        }

        camara.localPosition = posFinal;
        camara.localRotation = Quaternion.identity;
        rotacionX = 0f;
        levantandose = false;
    }
}
