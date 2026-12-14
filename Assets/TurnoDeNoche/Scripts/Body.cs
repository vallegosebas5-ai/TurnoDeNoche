using UnityEngine;

// Un cuerpo. Hay que cargarlo (E) y llevarlo a la puerta de salida para subirlo a la camioneta.
// Es obligatorio para ganar el nivel. Puede estar en una pose (sentado, desplomado sobre un
// escritorio, contra la pared): al levantarlo cambia al modelo acostado para arrastrarlo.
public class Body : MonoBehaviour
{
    public string displayName = "Cuerpo";

    [Header("Poses (opcional)")]
    public GameObject poseVisual;     // cómo se lo encuentra
    public GameObject dragVisual;     // acostado (cuando lo sueltas)
    public GameObject carryVisual;    // doblado sobre el hombro (cuando lo llevas)
    [Tooltip("Dónde va sobre el hombro, respecto del jugador")]
    public Vector3 shoulderPos = new Vector3(0.36f, 1.32f, 0.30f);
    public float shoulderYaw = 155f;
    public Vector3 lyingCenter = new Vector3(0f, 0.16f, 0f);
    public Vector3 lyingSize = new Vector3(0.9f, 0.34f, 1.8f);
    Vector3 poseCenter, poseSize;

    [Header("Nivel 3: gotea si se carga sin envolver")]
    [HideInInspector] public bool wrapped;
    [HideInInspector] public bool carried;
    Vector3 lastDrip;
    int drips;
    const int MaxDrips = 14;
    readonly System.Collections.Generic.List<Renderer> wrapRends = new System.Collections.Generic.List<Renderer>();
    readonly System.Collections.Generic.List<Material[]> wrapOrig = new System.Collections.Generic.List<Material[]>();

    Vector3 startPos;
    Quaternion startRot;
    Transform startParent;
    Collider col;
    bool init;

    void Awake() { Init(); }

    void Init()
    {
        if (init) return;
        init = true;
        startPos = transform.position;
        startRot = transform.rotation;
        startParent = transform.parent;
        col = GetComponent<Collider>();
        BoxCollider box = col as BoxCollider;
        if (box) { poseCenter = box.center; poseSize = box.size; }
    }

    void ShowCarry(bool carry)
    {
        if (carryVisual == null) return;
        carryVisual.SetActive(carry);
        if (poseVisual) poseVisual.SetActive(false);
        if (dragVisual) dragVisual.SetActive(!carry);
    }

    void ShowLying(bool lying)
    {
        if (carryVisual) carryVisual.SetActive(false);
        if (dragVisual) dragVisual.SetActive(lying || poseVisual == null);
        if (poseVisual == null || dragVisual == null) return;
        poseVisual.SetActive(!lying);
        dragVisual.SetActive(lying);
        BoxCollider box = col as BoxCollider;
        if (box) { box.center = lying ? lyingCenter : poseCenter; box.size = lying ? lyingSize : poseSize; }
    }

    // El jugador se lo carga al hombro derecho (piernas adelante, torso colgando por la espalda).
    // Si no está el modelo del hombro, lo arrastra por el piso como antes.
    public void PickUp(Transform holder)
    {
        Init();
        carried = true;
        lastDrip = holder.position;
        if (col) col.enabled = false;
        transform.SetParent(holder, false);
        if (carryVisual != null)
        {
            ShowCarry(true);
            transform.localPosition = shoulderPos;
            transform.localRotation = Quaternion.Euler(0f, shoulderYaw, 0f);
        }
        else
        {
            ShowLying(true);
            transform.localPosition = new Vector3(0.05f, 0.02f, 1.25f);
            transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        }
    }

    public void Drop(Vector3 position, Quaternion rotation)
    {
        Init();
        carried = false;
        transform.SetParent(startParent, true);
        // apoyarlo en el piso que haya debajo (puede ser otro piso de la casa)
        float y = startPos.y;
        RaycastHit hit;
        if (Physics.Raycast(new Vector3(position.x, position.y + 1.2f, position.z), Vector3.down, out hit, 4f, ~0, QueryTriggerInteraction.Ignore)) y = hit.point.y;
        transform.position = new Vector3(position.x, y, position.z);
        transform.rotation = rotation;
        ShowLying(true);
        if (col) col.enabled = true;
    }

    public void Deliver()
    {
        Init();
        carried = false;
        transform.SetParent(startParent, true);
        gameObject.SetActive(false);
    }

    public void ResetBody()
    {
        Init();
        carried = false;
        drips = 0;
        Unwrap();
        transform.SetParent(startParent, true);
        transform.SetPositionAndRotation(startPos, startRot);
        ShowLying(false);
        if (col) col.enabled = true;
        gameObject.SetActive(true);
    }

    // ---------- Gotas de sangre y sábana (nivel 3) ----------

    void Update()
    {
        if (!carried || wrapped) return;
        GameManager gm = GameManager.I;
        if (gm == null || !gm.bodiesDrip || SaveData.S.bodyBag || drips >= MaxDrips) return;
        Vector3 p = transform.parent ? transform.parent.position : transform.position;
        Vector3 d = p - lastDrip; d.y = 0f;
        if (d.magnitude < 1.4f) return;
        lastDrip = p;
        if (gm.SpawnDrip(p)) drips++;
    }

    // Envuelve el cuerpo en una sábana (o en una bolsa negra si se compró): deja de gotear
    public void Wrap(Material sheet)
    {
        if (wrapped || sheet == null) return;
        wrapped = true;
        wrapRends.Clear(); wrapOrig.Clear();
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            wrapRends.Add(r);
            wrapOrig.Add(r.sharedMaterials);
            Material[] ms = new Material[r.sharedMaterials.Length];
            for (int i = 0; i < ms.Length; i++) ms[i] = sheet;
            r.sharedMaterials = ms;
        }
    }

    void Unwrap()
    {
        if (!wrapped) return;
        wrapped = false;
        for (int i = 0; i < wrapRends.Count; i++) if (wrapRends[i]) wrapRends[i].sharedMaterials = wrapOrig[i];
        wrapRends.Clear(); wrapOrig.Clear();
    }
}
