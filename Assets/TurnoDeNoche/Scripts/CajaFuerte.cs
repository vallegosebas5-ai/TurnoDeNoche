using UnityEngine;

// Caja fuerte con combinación (4 cifras de una hora). Al abrirla aparece lo que hay adentro.
public class CajaFuerte : MonoBehaviour, IUsable
{
    public string code = "0306";
    public Transform door;            // puerta que se abre (gira sobre su bisagra)
    public GameObject content;        // lo que hay adentro (un documento): aparece al abrir
    public bool isOpen { get; private set; }
    Quaternion closedRot;
    float openT;
    BoxCollider box;
    Vector3 boxCenter, boxSize;

    void Awake()
    {
        if (door) closedRot = door.localRotation;
        box = GetComponent<BoxCollider>();
        if (box) { boxCenter = box.center; boxSize = box.size; }
        if (content) content.SetActive(false);
        GameManager.Restarted += OnRestart;
    }

    void OnDestroy() { GameManager.Restarted -= OnRestart; }

    void OnRestart()
    {
        isOpen = false;
        openT = 0f;
        if (door) door.localRotation = closedRot;
        if (content) content.SetActive(false);
        if (box) { box.center = boxCenter; box.size = boxSize; }
    }

    public string Hint() { return isOpen ? "La caja fuerte está abierta" : "E · Probar una combinación"; }

    public void Use()
    {
        if (isOpen || GameManager.I == null) return;
        GameManager.I.OpenKeypad(this);
    }

    // true si la combinación es correcta
    public bool TryCode(string entered)
    {
        string a = entered.TrimStart('0'), b = code.TrimStart('0');
        if (a != b) return false;
        isOpen = true;
        if (content) content.SetActive(true);
        // el colisionador queda solo en el fondo, para poder agarrar lo que hay adentro
        if (box) { box.size = new Vector3(boxSize.x, boxSize.y, 0.08f); box.center = new Vector3(boxCenter.x, boxCenter.y, boxCenter.z - boxSize.z / 2f + 0.04f); }
        return true;
    }

    void Update()
    {
        if (!isOpen || door == null || openT >= 1f) return;
        openT = Mathf.Min(1f, openT + Time.deltaTime * 1.2f);
        float e = openT * openT * (3f - 2f * openT);
        door.localRotation = closedRot * Quaternion.Euler(0f, -100f * e, 0f);
    }
}
