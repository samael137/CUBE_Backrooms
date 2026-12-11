using UnityEngine;

/// <summary>
/// Shows and hides an existing instructions panel that you built by hand with
/// TextMeshPro. This script does NOT draw any text; it only toggles the panel.
/// It runs on game time, so it freezes while paused or dead, and it stays hidden
/// whenever the game is paused or the Game Over screen is showing.
/// Put it on an always-active object (e.g. "Instrucciones") and assign the panel.
/// </summary>
public class MostrarInstrucciones : MonoBehaviour
{
    [Tooltip("The panel to show (e.g. PanelInstrucciones). It will be shown after the delay.")]
    public GameObject panel;

    [Tooltip("Seconds of gameplay after the scene loads before the panel appears.")]
    public float retraso = 3f;

    [Tooltip("How long the panel stays visible, in seconds of gameplay.")]
    public float duracion = 8f;

    [Tooltip("Optional. Assign the panel's Canvas Group to fade in/out instead of popping.")]
    public CanvasGroup canvasGroup;

    [Tooltip("Fade duration when a Canvas Group is assigned, in seconds.")]
    public float fade = 0.4f;

    private enum Fase { Espera, Entrada, Visible, Salida, Terminado }

    private Fase fase = Fase.Espera;
    private float cronometro;
    private float alpha;

    private void Start()
    {
        if (panel == null)
        {
            enabled = false;
            return;
        }

        // Start hidden so the panel never flashes on the first frame.
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }

        panel.SetActive(false);
    }

    private void Update()
    {
        // Paused or dead: freeze the sequence and keep the panel hidden so it
        // never covers the pause menu or the Game Over screen.
        bool bloqueado = Time.timeScale <= 0f || GameOverManager.GameOverMostrado;

        if (!bloqueado)
            Avanzar(Time.deltaTime);

        AplicarVisibilidad(bloqueado);
    }

    private void Avanzar(float dt)
    {
        switch (fase)
        {
            case Fase.Espera:
                cronometro += dt;
                if (cronometro >= retraso)
                {
                    cronometro = 0f;
                    fase = Fase.Entrada;
                }
                break;

            case Fase.Entrada:
                if (canvasGroup != null && fade > 0f)
                {
                    cronometro += dt;
                    alpha = Mathf.Clamp01(cronometro / fade);
                    if (alpha >= 1f)
                    {
                        alpha = 1f;
                        cronometro = 0f;
                        fase = Fase.Visible;
                    }
                }
                else
                {
                    alpha = 1f;
                    cronometro = 0f;
                    fase = Fase.Visible;
                }
                break;

            case Fase.Visible:
                alpha = 1f;
                cronometro += dt;
                if (cronometro >= duracion)
                {
                    cronometro = 0f;
                    fase = Fase.Salida;
                }
                break;

            case Fase.Salida:
                if (canvasGroup != null && fade > 0f)
                {
                    cronometro += dt;
                    alpha = 1f - Mathf.Clamp01(cronometro / fade);
                    if (alpha <= 0f)
                    {
                        alpha = 0f;
                        fase = Fase.Terminado;
                    }
                }
                else
                {
                    alpha = 0f;
                    fase = Fase.Terminado;
                }
                break;
        }
    }

    private void AplicarVisibilidad(bool bloqueado)
    {
        bool deberiaVerse = !bloqueado &&
            (fase == Fase.Entrada || fase == Fase.Visible || fase == Fase.Salida);

        if (panel != null)
            panel.SetActive(deberiaVerse);

        if (canvasGroup != null)
            canvasGroup.alpha = deberiaVerse ? alpha : 0f;
    }
}
