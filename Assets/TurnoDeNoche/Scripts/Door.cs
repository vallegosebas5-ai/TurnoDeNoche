using UnityEngine;

// Puerta que gira sobre su bisagra. Va en el objeto "bisagra"; la hoja es su hijo.
// Con E se abre hacia el lado contrario al jugador y con E se vuelve a cerrar.
public class Door : MonoBehaviour
{
    public float openAngle = 100f;
    public float speed = 240f;   // grados por segundo

    [HideInInspector] public bool isOpen;

    float angle, target;
    Quaternion closed;
    bool init;
    Vector3 center0, along0;

    // Centro del hueco (a la altura del piso) y dirección de la pared, medidos con la puerta cerrada
    public Vector3 DoorwayCenter { get { Init(); return center0; } }
    public Vector3 Along { get { Init(); return along0; } }

    void Awake() { Init(); }

    void Init()
    {
        if (init) return;
        init = true;
        closed = transform.localRotation;
        along0 = transform.right; along0.y = 0f; along0.Normalize();
        Renderer[] rs = GetComponentsInChildren<Renderer>(true);
        if (rs.Length > 0)
        {
            Bounds b = rs[0].bounds;
            foreach (Renderer r in rs) b.Encapsulate(r.bounds);
            center0 = new Vector3(b.center.x, transform.position.y, b.center.z);
        }
        else center0 = transform.position + along0 * 0.45f;
    }

    // La abre alejándose de "from" (la usa la policía para entrar)
    public void OpenFrom(Vector3 from)
    {
        Init();
        if (!isOpen) Toggle(from);
    }

    public void Toggle(Vector3 playerPos)
    {
        Init();
        if (isOpen)
        {
            isOpen = false;
            target = 0f;
        }
        else
        {
            isOpen = true;
            // La hoja está sobre el eje X de la bisagra; abrir con ángulo positivo la lleva hacia -Z.
            float side = Vector3.Dot(playerPos - transform.position, transform.forward);
            target = side > 0f ? openAngle : -openAngle;
        }
        if (GameManager.I) GameManager.I.PlayDoor(isOpen);
    }

    void Update()
    {
        if (Mathf.Approximately(angle, target)) return;
        angle = Mathf.MoveTowards(angle, target, speed * Time.deltaTime);
        transform.localRotation = closed * Quaternion.Euler(0f, angle, 0f);
    }

    public void ResetDoor()
    {
        Init();
        isOpen = false;
        angle = 0f;
        target = 0f;
        transform.localRotation = closed;
    }
}
