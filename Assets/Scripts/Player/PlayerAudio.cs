using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Audio: Pasos")]
    public AudioSource audioPasos;
    public AudioClip clipPaso;
    [Range(0f, 1f)] public float volumenPasos = 0.8f;

    [Header("Audio: Respiración")]
    public AudioSource audioRespiracion;
    public AudioClip clipRespiracion;
    [Range(0f, 1f)] public float volumenReposo = 0.2f;
    [Range(0f, 1f)] public float volumenCorriendo = 0.8f;

    public void InicializarRespiracion()
    {
        if (audioRespiracion != null && clipRespiracion != null)
        {
            audioRespiracion.clip = clipRespiracion;
            audioRespiracion.loop = true;
            audioRespiracion.volume = volumenReposo;
            audioRespiracion.Play();
        }
    }

    public void ActualizarRespiracion(bool corriendo, float velocidad)
    {
        if (audioRespiracion == null) return;

        float deseado = (corriendo && velocidad > 0.2f) ? volumenCorriendo : volumenReposo;
        audioRespiracion.volume = Mathf.Lerp(audioRespiracion.volume, deseado, Time.deltaTime * 2f);
    }

    public void ReproducirPaso()
    {
        if (audioPasos != null && clipPaso != null)
            audioPasos.PlayOneShot(clipPaso, volumenPasos);
    }

    public void DetenerSonidos()
    {
        UtilidadesJuego.DetenerAudio(audioRespiracion);
        UtilidadesJuego.DetenerAudio(audioPasos);
    }

    private void OnDisable()
    {
        DetenerSonidos();
    }
}
