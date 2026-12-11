using UnityEngine;

/// <summary>
/// Funciones básicas compartidas entre los scripts del juego para evitar código repetido.
/// </summary>
public static class UtilidadesJuego
{
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    public static InventarioJugador BuscarInventarioJugador()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        return jugador != null ? jugador.GetComponent<InventarioJugador>() : null;
    }

    public static void ConfigurarCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }

    public static void SalirDelJuego()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public static void DetenerAudio(AudioSource audio)
    {
        if (audio != null && audio.isPlaying)
            audio.Stop();
    }

    public static void PrepararEmision(Renderer rend, out Material mat, out Color colorOriginal)
    {
        mat = null;
        colorOriginal = Color.black;

        if (rend == null) return;

        mat = rend.material;
        if (mat.HasProperty(EmissionColorId))
            colorOriginal = mat.GetColor(EmissionColorId);
    }

    public static void AplicarEmision(Material mat, Color colorOriginal, float factor)
    {
        if (mat != null && mat.HasProperty(EmissionColorId))
            mat.SetColor(EmissionColorId, colorOriginal * Mathf.Clamp01(factor));
    }
}
