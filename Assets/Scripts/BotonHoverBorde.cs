using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Muestra solo un borde al pasar el mouse (sin rellenar el fondo).
/// </summary>
public class BotonHoverBorde : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public Color colorNormal = new Color(1f, 1f, 1f, 0f);
    public Color colorHover = new Color(0.9f, 0.76f, 0.36f, 1f);
    public Color colorClick = new Color(1f, 0.85f, 0.4f, 1f);
    public float grosor = 2f;

    private Image[] lineas;

    private void Awake()
    {
        CrearBordeSiHaceFalta();
        Aplicar(colorNormal);
    }

    private void OnEnable()
    {
        Aplicar(colorNormal);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Aplicar(colorHover);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Aplicar(colorNormal);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Aplicar(colorClick);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Aplicar(colorHover);
    }

    private void Aplicar(Color color)
    {
        if (lineas == null) return;
        for (int i = 0; i < lineas.Length; i++)
        {
            if (lineas[i] != null)
                lineas[i].color = color;
        }
    }

    private void CrearBordeSiHaceFalta()
    {
        if (lineas != null && lineas.Length == 4) return;

        lineas = new Image[4];
        lineas[0] = CrearLinea("BordeTop", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -grosor), new Vector2(0f, 0f));
        lineas[1] = CrearLinea("BordeBottom", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, grosor));
        lineas[2] = CrearLinea("BordeLeft", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(grosor, 0f));
        lineas[3] = CrearLinea("BordeRight", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-grosor, 0f), new Vector2(0f, 0f));
    }

    private Image CrearLinea(string nombre, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        Transform existente = transform.Find(nombre);
        GameObject go = existente != null ? existente.gameObject : new GameObject(nombre, typeof(RectTransform), typeof(Image));
        if (go.transform.parent != transform)
            go.transform.SetParent(transform, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = offsetMin;
        rt.offsetMax = offsetMax;

        Image img = go.GetComponent<Image>();
        img.raycastTarget = false;
        img.color = colorNormal;
        return img;
    }
}
