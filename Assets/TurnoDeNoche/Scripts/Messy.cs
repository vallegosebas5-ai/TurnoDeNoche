using UnityEngine;

// Un objeto fuera de lugar (silla caída, libro en el piso, mesa volcada...).
// Al mirarlo aparece una silueta transparente donde va. Con E vuelve a su lugar.
public class Messy : MonoBehaviour
{
    public string displayName = "Objeto";

    [Tooltip("Posición correcta (dónde debe quedar al acomodarlo).")]
    public Vector3 targetPos;
    [Tooltip("Rotación correcta en grados.")]
    public Vector3 targetEuler;

    [HideInInspector] public bool isGhost;

    public bool Fixed { get; private set; }

    Vector3 messyPos;
    Quaternion messyRot;
    GameObject ghost;
    float anim = -1f;
    Vector3 fromPos;
    Quaternion fromRot;

    static bool makingGhost;
    static Material ghostMat;

    void Awake()
    {
        if (makingGhost || isGhost) return;
        messyPos = transform.position;
        messyRot = transform.rotation;
        MakeGhost();
    }

    // Copia transparente del objeto en su lugar correcto.
    void MakeGhost()
    {
        if (ghostMat == null)
        {
            Shader sh = Shader.Find("Sprites/Default");
            if (sh == null) sh = Shader.Find("Unlit/Transparent");
            ghostMat = new Material(sh) { color = new Color(0.3f, 0.95f, 0.85f, 0.28f) };
        }

        makingGhost = true;
        ghost = Instantiate(gameObject, targetPos, Quaternion.Euler(targetEuler), transform.parent);
        makingGhost = false;

        ghost.name = name + " (silueta)";
        Messy gm = ghost.GetComponent<Messy>();
        if (gm) { gm.isGhost = true; Destroy(gm); }
        foreach (Collider c in ghost.GetComponentsInChildren<Collider>(true)) Destroy(c);
        foreach (Renderer r in ghost.GetComponentsInChildren<Renderer>(true))
        {
            Material[] mats = new Material[Mathf.Max(1, r.sharedMaterials.Length)];
            for (int i = 0; i < mats.Length; i++) mats[i] = ghostMat;
            r.sharedMaterials = mats;
        }
        ghost.SetActive(false);
    }

    public void ShowGhost(bool on)
    {
        if (ghost) ghost.SetActive(on && !Fixed);
    }

    public void Fix()
    {
        if (Fixed) return;
        Fixed = true;
        ShowGhost(false);
        fromPos = transform.position;
        fromRot = transform.rotation;
        anim = 0f;
    }

    void Update()
    {
        if (isGhost || anim < 0f) return;
        anim += Time.deltaTime / 0.45f;
        float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(anim));
        transform.SetPositionAndRotation(Vector3.Lerp(fromPos, targetPos, t), Quaternion.Slerp(fromRot, Quaternion.Euler(targetEuler), t));
        if (anim >= 1f) anim = -1f;
    }

    public void ResetMess()
    {
        if (isGhost) return;
        Fixed = false;
        anim = -1f;
        transform.SetPositionAndRotation(messyPos, messyRot);
        ShowGhost(false);
    }
}
