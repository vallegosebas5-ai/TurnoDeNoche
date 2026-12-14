using UnityEngine;

// Marca la puerta de salida. Al interactuar, el GameManager pregunta si se termina el turno.
// En la escena de arresto la policía la abre de golpe (Burst) y entra por ahí.
public class ExitDoor : MonoBehaviour
{
    [Tooltip("Si la policía puede entrar por acá en la escena de arresto (no en la camioneta).")]
    public bool policeEntry = true;
    Vector3 pos0;
    Quaternion rot0;
    Bounds b0;
    bool saved;
    float angle, target, sign = 1f;
    Vector3 hinge;

    void Awake() { Save(); }

    void Save()
    {
        if (saved) return;
        saved = true;
        pos0 = transform.position;
        rot0 = transform.rotation;
        Renderer r = GetComponent<Renderer>();
        Collider c = GetComponent<Collider>();
        b0 = r ? r.bounds : (c ? c.bounds : new Bounds(transform.position, new Vector3(0.1f, 2.15f, 1.2f)));
    }

    // Centro del hueco a la altura del piso
    public Vector3 Center { get { Save(); return new Vector3(b0.center.x, b0.min.y, b0.center.z); } }

    // Dirección del largo de la puerta (sobre la pared)
    public Vector3 Along { get { Save(); return b0.size.x > b0.size.z ? Vector3.right : Vector3.forward; } }

    // Abre la puerta de golpe hacia "inward" (hacia adentro del departamento)
    public void Burst(Vector3 inward)
    {
        Save();
        Vector3 la = Along;
        float half = Mathf.Max(b0.extents.x, b0.extents.z);
        hinge = new Vector3(b0.center.x, 0f, b0.center.z) - la * half;
        sign = Vector3.Cross(la, inward).y >= 0f ? 1f : -1f;
        target = 100f;
        if (GameManager.I) GameManager.I.PlayDoor(true);
    }

    void Update()
    {
        if (Mathf.Approximately(angle, target)) return;
        float na = Mathf.MoveTowards(angle, target, 380f * Time.deltaTime);
        transform.RotateAround(hinge, Vector3.up, (na - angle) * sign);
        angle = na;
    }

    public void ResetExit()
    {
        if (!saved) return;
        transform.SetPositionAndRotation(pos0, rot0);
        angle = target = 0f;
    }
}
