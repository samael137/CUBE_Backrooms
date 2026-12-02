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
    private float alturaCamaraOriginal;
    private float timerPasos;
    private Vector3 velocidadActual;
    private bool pasoDisparado;
    private bool levantandose;

    void Start()
    {
        if (controller == null)
            controller = GetComponent<CharacterController>();

        if (camara != null)
            alturaCamaraOriginal = camara.localPosition.y;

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
        ActualizarRespiracion(corriendo, velocidad);
    }

    private void RotarCamara()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadMouse;

        rotacionX = Mathf.Clamp(rotacionX - mouseY, -80f, 80f);
        if (camara != null)
            camara.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);

        transform.Rotate(0f, mouseX, 0f);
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
            float ySuave = Mathf.Lerp(camara.localPosition.y, alturaCamaraOriginal, Time.deltaTime * 5f);
            camara.localPosition = new Vector3(camara.localPosition.x, ySuave, camara.localPosition.z);
            return;
        }

        timerPasos += Time.deltaTime * velocidadPaso * (corriendo ? 1.4f : 1.0f);
        float seno = Mathf.Sin(timerPasos);
        camara.localPosition = new Vector3(camara.localPosition.x, alturaCamaraOriginal + seno * alturaPaso, camara.localPosition.z);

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
