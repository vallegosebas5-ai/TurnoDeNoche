using UnityEngine;

// Árbol de habilidades: 3 ramas de 4 habilidades. Cada una pide la anterior de su rama.
// Los puntos se ganan con estrellas, niveles terminados y documentos secretos.
public static class Skills
{
    public struct Node
    {
        public string name, tag, desc;
        public int cost;
        public Node(string name, string tag, int cost, string desc)
        {
            this.name = name; this.tag = tag; this.cost = cost; this.desc = desc;
        }
    }

    public static readonly string[] Branches = { "LIMPIEZA", "FUERZA", "INSTINTO" };
    public const int PerBranch = 4;

    public static readonly Node[] Nodes =
    {
        // Limpieza
        new Node("Muñeca firme", "+15%", 1, "Limpias un 15 % más rápido."),
        new Node("Movimientos largos", "+15%", 1, "Otro 15 % más de velocidad de limpieza."),
        new Node("Remate", "15%", 2, "Cuando a una mancha le queda 15 % o menos, desaparece sola."),
        new Node("Perfeccionista", "+3 s", 3, "Cada mancha eliminada suma 3 segundos al reloj."),
        // Fuerza
        new Node("Espalda fuerte", "65%", 1, "Cargar un cuerpo te frena menos: vas al 65 % de tu velocidad en lugar del 50 %."),
        new Node("Buen estado físico", "+10%", 1, "Te mueves un 10 % más rápido."),
        new Node("Agarre seguro", "Shift", 2, "Puedes correr mientras cargas un cuerpo."),
        new Node("Viaje rápido", "+15 s", 3, "Cada cuerpo que cargas en la camioneta suma 15 segundos al reloj."),
        // Instinto
        new Node("Brazo largo", "+0,8 m", 1, "Alcanzas manchas, pruebas y cuerpos desde 0,8 m más lejos."),
        new Node("Sangre fría", "+30 s", 1, "Empiezas cada nivel con 30 segundos más."),
        new Node("Olfato", "5 m", 2, "Las pruebas a menos de 5 metros brillan aunque no las mires."),
        new Node("Bajo presión", "x1,3", 3, "En el último minuto limpias un 30 % más rápido."),
    };

    public static int Branch(int id) { return id / PerBranch; }
    public static int Tier(int id) { return id % PerBranch; }

    public static bool Has(int id) { return (SaveData.S.skillMask & (1 << id)) != 0; }
    public static bool PrereqMet(int id) { return Tier(id) == 0 || Has(id - 1); }

    public static int Spent()
    {
        int n = 0;
        for (int i = 0; i < Nodes.Length; i++) if (Has(i)) n += Nodes[i].cost;
        return n;
    }

    public static int Available() { return SaveData.S.skillPoints - Spent(); }

    public static bool CanUnlock(int id)
    {
        return !Has(id) && PrereqMet(id) && Available() >= Nodes[id].cost;
    }

    public static bool Unlock(int id)
    {
        if (!CanUnlock(id)) return false;
        SaveData.S.skillMask |= 1 << id;
        SaveData.Save();
        return true;
    }

    // Devuelve todos los puntos para repartirlos de nuevo.
    public static void ResetTree()
    {
        SaveData.S.skillMask = 0;
        SaveData.Save();
    }

    // ---------- Efectos ----------

    public static float CleanMultiplier(float timeLeft)
    {
        float m = 1f;
        if (Has(0)) m += 0.15f;
        if (Has(1)) m += 0.15f;
        if (Has(11) && timeLeft <= 60f) m *= 1.3f;
        return m;
    }

    public static float StainFinishThreshold { get { return Has(2) ? 0.15f : 0f; } }
    public static float TimePerStain { get { return Has(3) ? 3f : 0f; } }

    public static float CarrySpeed
    {
        get
        {
            float s = 0.5f;
            if (Has(4)) s += 0.15f;
            if (SaveData.S.cart) s += 0.2f;
            return Mathf.Min(s, 0.95f);
        }
    }

    public static float SpeedBonus { get { return Has(5) ? 0.1f : 0f; } }
    public static bool RunWhileCarrying { get { return Has(6); } }
    public static float TimePerBody { get { return Has(7) ? 15f : 0f; } }
    public static float ReachBonus { get { return Has(8) ? 0.8f : 0f; } }
    public static float ExtraTime { get { return Has(9) ? 30f : 0f; } }
    public static bool GlowEvidence { get { return Has(10); } }
}
