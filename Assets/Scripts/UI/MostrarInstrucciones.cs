using System.Collections;
using UnityEngine;

/// <summary>
/// Shows and hides an existing instructions panel that you already built by hand
/// with TextMeshPro. This script does NOT draw any text; it only toggles the panel.
/// Put it on an always-active object (e.g. "Instrucciones") and assign the panel.
/// </summary>
public class MostrarInstrucciones : MonoBehaviour
{
    [Tooltip("The panel to show (e.g. PanelInstrucciones). It will be shown after the delay.")]
    public GameObject panel;

    [Tooltip("Seconds after the scene loads before the panel appears.")]
    public float retraso = 3f;

    [Tooltip("How long the panel stays visible, in seconds.")]
    public float duracion = 8f;

    [Tooltip("Optional. Assign the panel's Canvas Group to fade in/out instead of popping.")]
    public CanvasGroup canvasGroup;

    [Tooltip("Fade duration when a Canvas Group is assigned, in seconds.")]
    public float fade = 0.4f;

    private IEnumerator Start()
    {
        if (panel == null)
            yield break;

        if (canvasGroup != null)
        {
            // Keep it active but invisible so it can fade in.
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            panel.SetActive(true);
        }
        else
        {
            panel.SetActive(false);
        }

        if (retraso > 0f)
            yield return new WaitForSecondsRealtime(retraso);

        if (canvasGroup != null)
            yield return Fade(0f, 1f);
        else
            panel.SetActive(true);

        yield return new WaitForSecondsRealtime(duracion);

        if (canvasGroup != null)
        {
            yield return Fade(1f, 0f);
            panel.SetActive(false);
        }
        else
        {
            panel.SetActive(false);
        }
    }

    private IEnumerator Fade(float desde, float hasta)
    {
        float t = 0f;
        while (t < fade)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(desde, hasta, t / fade);
            yield return null;
        }
        canvasGroup.alpha = hasta;
    }
}
