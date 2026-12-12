using System.Collections;
using UnityEngine;

public class BacteriaCaptura : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform jugador;
    public Camera camaraJugador;

    [Header("Muerte / Jumpscare")]
    public Transform puntoCabeza;
    public float fuerzaTemblorCamara = 0.08f;
    public float duracionSusto = 4.0f;
    public float fovZoomFinal = 38f;

    [Header("Audio")]
    public AudioSource audioGritoMuerte;

    public void EjecutarCaptura()
    {
        if (jugador != null)
            transform.LookAt(new Vector3(jugador.position.x, transform.position.y, jugador.position.z));

        StartCoroutine(CinematicaMuerte());
    }

    private IEnumerator CinematicaMuerte()
    {
        if (audioGritoMuerte != null)
            audioGritoMuerte.Play();

        yield return StartCoroutine(EjecutarEnfoqueYTemblorCamara());

        GameOverManager manager = FindFirstObjectByType<GameOverManager>();
        if (manager != null)
            manager.MostrarGameOver();
        else
            UtilidadesJuego.ConfigurarCursor(false);
    }

    private IEnumerator EjecutarEnfoqueYTemblorCamara()
    {
        Vector3 posOriginal = camaraJugador != null ? camaraJugador.transform.localPosition : Vector3.zero;
        float fovOriginal = camaraJugador != null ? camaraJugador.fieldOfView : 60f;
        float tiempo = 0f;

        while (tiempo < duracionSusto)
        {
            float progresoSuave = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(tiempo / duracionSusto));

            if (camaraJugador != null)
            {
                Vector3 objetivo = puntoCabeza != null ? puntoCabeza.position : transform.position;
                Quaternion rotDeseada = Quaternion.LookRotation((objetivo - camaraJugador.transform.position).normalized);
                camaraJugador.transform.rotation = Quaternion.Slerp(camaraJugador.transform.rotation, rotDeseada, Time.deltaTime * 18f);

                Vector3 temblor = new Vector3(
                    Random.Range(-fuerzaTemblorCamara, fuerzaTemblorCamara),
                    Random.Range(-fuerzaTemblorCamara, fuerzaTemblorCamara),
                    0f
                );
                camaraJugador.transform.localPosition = posOriginal + temblor;
                camaraJugador.fieldOfView = Mathf.Lerp(fovOriginal, fovZoomFinal, progresoSuave);
            }

            tiempo += Time.deltaTime;
            yield return null;
        }

        if (camaraJugador != null)
        {
            camaraJugador.transform.localPosition = posOriginal;
            camaraJugador.fieldOfView = fovZoomFinal;
        }
    }
}
