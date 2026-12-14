using UnityEngine;

// Una prueba que el jugador debe guardar en la bolsa.
public class Evidence : MonoBehaviour
{
    public string displayName = "Prueba";

    Renderer[] rends;
    Color[] baseColors;
    bool highlighted;

    void Awake()
    {
        rends = GetComponentsInChildren<Renderer>(true);
        baseColors = new Color[rends.Length];
        for (int i = 0; i < rends.Length; i++) baseColors[i] = GetColor(rends[i].material);
    }

    public void SetHighlight(bool on)
    {
        if (on == highlighted || rends == null) return;
        highlighted = on;
        for (int i = 0; i < rends.Length; i++)
        {
            Color c = on ? Color.Lerp(baseColors[i], new Color(1f, 0.85f, 0.5f), 0.45f) : baseColors[i];
            SetColor(rends[i].material, c);
        }
    }

    public static Color GetColor(Material m)
    {
        if (m.HasProperty("_BaseColor")) return m.GetColor("_BaseColor");
        if (m.HasProperty("_Color")) return m.GetColor("_Color");
        return Color.white;
    }

    public static void SetColor(Material m, Color c)
    {
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
    }
}
