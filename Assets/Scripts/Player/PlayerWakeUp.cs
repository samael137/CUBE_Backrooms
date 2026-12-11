using System.Collections;
using UnityEngine;

public class PlayerWakeUp : MonoBehaviour
{
    [Header("Animación al Despertar")]
    public bool animacionDespertar = true;
    public float duracionLevantarse = 2.0f;

    public bool EstaLevantandose { get; private set; }

    public void Iniciar(Transform camara)
    {
        if (animacionDespertar && camara != null)
            StartCoroutine(AnimacionLevantarseDelSuelo(camara));
    }

    private IEnumerator AnimacionLevantarseDelSuelo(Transform camara)
    {
        EstaLevantandose = true;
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
        EstaLevantandose = false;
    }
}
