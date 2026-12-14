using UnityEngine;

// Pieza de un mueble que se abre con E: puerta con bisagra (heladera, ropero, horno) o cajón.
// Va en la pieza móvil; su origen (pivote) es la bisagra.
public class Abrible : MonoBehaviour
{
    public enum Kind { Bisagra, Cajon }
    public Kind kind = Kind.Bisagra;
    public Vector3 axis = Vector3.up;        // eje local de la bisagra
    public float angle = 100f;               // grados al abrir
    public float slide = 0.32f;              // metros que sale el cajón
    public float speed = 2.6f;               // aperturas por segundo
    public string label = "la puerta";       // "Abrir " + label
    public Transform furniture;              // raíz del mueble (su +Z local es el frente)
    public Light innerLight;                 // luz interior (heladera)

    [HideInInspector] public bool isOpen;
    float t, sign = 1f;
    Quaternion rot0;
    Vector3 pos0;
    bool init;

    void Awake() { Init(); }

    void Init()
    {
        if (init) return;
        init = true;
        rot0 = transform.localRotation;
        pos0 = transform.localPosition;
        if (furniture == null) furniture = transform.parent;
        if (kind == Kind.Bisagra) sign = OutwardSign();
        if (innerLight) innerLight.enabled = false;
    }

    // Elige hacia qué lado girar para que la puerta salga hacia el frente del mueble
    float OutwardSign()
    {
        Renderer r = GetComponentInChildren<Renderer>();
        if (r == null || furniture == null) return 1f;
        Vector3 c = r.bounds.center;
        Vector3 pivot = transform.position;
        Vector3 worldAxis = transform.TransformDirection(axis);
        float best = 1f, bestZ = float.MinValue;
        foreach (float s in new[] { 1f, -1f })
        {
            Vector3 moved = pivot + Quaternion.AngleAxis(s * angle * 0.5f, worldAxis) * (c - pivot);
            float z = furniture.InverseTransformPoint(moved).z;
            if (z > bestZ) { bestZ = z; best = s; }
        }
        return best;
    }

    public void Toggle()
    {
        Init();
        isOpen = !isOpen;
        if (GameManager.I) GameManager.I.PlayFurniture(isOpen, kind == Kind.Cajon);
    }

    void Update()
    {
        float target = isOpen ? 1f : 0f;
        if (Mathf.Approximately(t, target)) return;
        t = Mathf.MoveTowards(t, target, speed * Time.deltaTime);
        float e = t * t * (3f - 2f * t);
        if (kind == Kind.Bisagra) transform.localRotation = rot0 * Quaternion.AngleAxis(sign * angle * e, axis);
        else transform.localPosition = pos0 + SlideDir() * (slide * e);
        if (innerLight) innerLight.enabled = t > 0.02f;
    }

    // "Hacia el frente" del mueble, en el espacio del padre de la pieza
    Vector3 SlideDir()
    {
        if (furniture == null || transform.parent == null) return Vector3.forward;
        return transform.parent.InverseTransformDirection(furniture.forward).normalized;
    }

    public void ResetState()
    {
        Init();
        isOpen = false;
        t = 0f;
        transform.localRotation = rot0;
        transform.localPosition = pos0;
        if (innerLight) innerLight.enabled = false;
    }
}
