using UnityEngine;

// Una mancha que se aclara poco a poco mientras el jugador la limpia.
// Si "hidden" está activado, solo se ve (y se puede limpiar) con la linterna UV.
public class Stain : MonoBehaviour
{
    [Tooltip("Las manchas más grandes tardan más en limpiarse.")]
    public float size = 1f;

    [Tooltip("Mancha oculta: solo aparece con la linterna UV.")]
    public bool hidden;

    [Tooltip("Mancha en pared o mueble: se limpia con la esponja, no con el trapeador.")]
    public bool needsSponge;

    [HideInInspector] public float dirt = 1f; // 1 = sucia, 0 = limpia

    Renderer rend;
    Collider col;
    Color baseColor;
    Vector3 baseScale;
    bool init;

    void Awake() { Init(); }

    void Init()
    {
        if (init) return;
        init = true;
        rend = GetComponent<Renderer>();
        col = GetComponent<Collider>();
        baseColor = rend.material.color;
        baseScale = transform.localScale;
        if (hidden) SetUV(false);
    }

    // Devuelve true en el momento en que la mancha queda limpia.
    public bool Clean(float amount, float finishThreshold = 0f)
    {
        if (dirt <= 0f) return false;
        dirt = Mathf.Max(0f, dirt - amount / size);
        if (dirt <= finishThreshold) dirt = 0f;

        Color c = baseColor;
        c.a = baseColor.a * (0.15f + 0.85f * dirt);
        rend.material.color = c;
        transform.localScale = baseScale * (0.75f + 0.25f * dirt);

        if (dirt <= 0f)
        {
            gameObject.SetActive(false);
            return true;
        }
        return false;
    }

    public void SetUV(bool on)
    {
        Init();
        if (!hidden) return;
        if (rend) rend.enabled = on;
        if (col) col.enabled = on;
    }

    public void ResetStain()
    {
        Init();
        dirt = 1f;
        gameObject.SetActive(true);
        rend.material.color = baseColor;
        transform.localScale = baseScale;
    }
}
