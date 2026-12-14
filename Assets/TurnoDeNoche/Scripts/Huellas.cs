using UnityEngine;

// Barro en los zapatos: al entrar desde afuera deja huellas (manchas nuevas) hasta pisar el felpudo.
public class Huellas : MonoBehaviour
{
    public static Huellas I;
    [Tooltip("Cuántas huellas deja después de pisar el barro.")]
    public int stepsAfterMud = 14;
    public float footprintSize = 0.32f;
    ZonaPiso[] zones;
    float mud;           // pasos de barro que quedan en las suelas
    bool left, hinted;
    Material printMat;

    void Awake()
    {
        I = this;
#if UNITY_2023_1_OR_NEWER
        zones = FindObjectsByType<ZonaPiso>(FindObjectsSortMode.None);
#else
        zones = FindObjectsOfType<ZonaPiso>();
#endif
        GameManager.Restarted += OnRestart;
    }

    void OnDestroy() { GameManager.Restarted -= OnRestart; }
    void OnRestart() { mud = 0f; hinted = false; }

    public float Mud { get { return mud; } }

    void Update()
    {
        if (PlayerController.I == null || GameManager.I == null || GameManager.I.phase != GameManager.Phase.Play) return;
        Vector3 p = PlayerController.I.transform.position;
        foreach (ZonaPiso z in zones)
        {
            if (z == null || !z.Contains(p)) continue;
            if (z.felpudo) mud = Mathf.Max(0f, mud - Time.deltaTime * 12f);   // un par de pasos sobre el felpudo
            else if (!SaveData.S.shoeCovers) mud = stepsAfterMud;
        }
    }

    // Lo llama el GameManager en cada paso del jugador
    public void OnStep(Vector3 feet)
    {
        GameManager gm = GameManager.I;
        if (gm == null || mud < 1f || SaveData.S.shoeCovers) return;
        if (!gm.InsideRoom(feet)) return;      // afuera la lluvia lo lava
        foreach (ZonaPiso z in zones) if (z != null && z.Contains(feet)) return;
        mud -= 1f;
        left = !left;
        Transform t = PlayerController.I.transform;
        Vector3 pos = feet + t.right * (left ? -0.12f : 0.12f);
        if (printMat == null) printMat = gm.FootprintMaterial();
        gm.SpawnDynamicStain(pos, Quaternion.Euler(90f, t.eulerAngles.y, 0f), footprintSize, printMat, "Huella de barro", new Vector3(0.55f, 1f, 1f));
        if (!hinted)
        {
            hinted = true;
            gm.Toast("Estás dejando huellas de barro: límpiate en el felpudo de la entrada");
        }
    }

    void OnDisable() { if (I == this) I = null; }
}
