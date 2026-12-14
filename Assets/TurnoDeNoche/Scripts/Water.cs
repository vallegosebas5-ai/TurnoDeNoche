using UnityEngine;

// Agua para enjuagar el trapeador y la esponja.
// Balde: se ensucia después de unos usos. Fregadero (infinite): agua limpia sin límite.
public class Water : MonoBehaviour
{
    public bool infinite;
    public int uses = 4;
    public Renderer waterRenderer;
    [Tooltip("Nombre que se muestra al enjuagar (vacío = balde o fregadero).")]
    public string displayLabel = "";

    int left;
    static readonly Color Clean = new Color(0.35f, 0.62f, 0.82f);
    static readonly Color Dirty = new Color(0.33f, 0.22f, 0.13f);

    void Awake()
    {
        left = uses;
        Paint();
    }

    public bool CanRinse { get { return infinite || left > 0; } }
    public string Label { get { return !string.IsNullOrEmpty(displayLabel) ? displayLabel : infinite ? "fregadero" : "balde"; } }
    public int UsesLeft { get { return left; } }

    public bool Rinse()
    {
        if (!CanRinse) return false;
        if (!infinite)
        {
            left--;
            Paint();
        }
        return true;
    }

    public void ResetWater()
    {
        left = uses;
        Paint();
    }

    void Paint()
    {
        if (!waterRenderer) return;
        float d = infinite || uses <= 0 ? 0f : 1f - (float)left / uses;
        Evidence.SetColor(waterRenderer.material, Color.Lerp(Clean, Dirty, d));
    }
}
