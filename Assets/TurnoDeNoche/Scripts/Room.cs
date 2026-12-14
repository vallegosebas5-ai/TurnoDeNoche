using System.Collections.Generic;
using UnityEngine;

// Un cuarto del nivel. Cada cuarto tiene su propio procedimiento de limpieza:
//   1. Retirar los cuerpos   2. Embolsar las pruebas   3. Ordenar los objetos
//   4. Trapear el piso       5. Fregar paredes y muebles (esponja)
// Cuando todo eso llega al 100 %, el cuarto queda terminado.
// Las manchas ocultas (linterna UV) son un extra y no cuentan para terminar el cuarto.
public class Room : MonoBehaviour
{
    public string roomName = "Cuarto";
    public string article = "el";   // "el" o "la" (para "en la cocina", "en el baño")
    public string InName { get { return article + " " + roomName.ToLower(); } }
    public Vector2 min;   // esquina (x, z)
    public Vector2 max;
    public float yMin = -100f, yMax = 100f;   // para casas de dos pisos

    [HideInInspector] public bool done;
    public readonly List<Stain> stains = new List<Stain>();
    public readonly List<Evidence> evidence = new List<Evidence>();
    public readonly List<Body> bodies = new List<Body>();
    public readonly List<Messy> messies = new List<Messy>();

    public struct Step
    {
        public string label;
        public int done, total;
        public bool Complete { get { return done >= total; } }
    }

    public bool Contains(Vector3 p)
    {
        return p.x >= min.x && p.x < max.x && p.z >= min.y && p.z < max.y && p.y >= yMin && p.y < yMax;
    }

    public float DistanceTo(Vector3 p)
    {
        float dx = Mathf.Max(min.x - p.x, 0f, p.x - max.x);
        float dz = Mathf.Max(min.y - p.z, 0f, p.z - max.y);
        float dy = Mathf.Max(yMin - p.y, 0f, p.y - yMax) * 3f;
        return Mathf.Sqrt(dx * dx + dz * dz + dy * dy);
    }

    public void Clear()
    {
        stains.Clear(); evidence.Clear(); bodies.Clear(); messies.Clear();
        done = false;
    }

    public bool HasTasks { get { return stains.Count + evidence.Count + bodies.Count + messies.Count > 0; } }

    static bool StainDone(Stain s) { return s.dirt <= 0.001f; }
    static bool BodyDone(Body b) { return b == null || !b.gameObject.activeSelf; }
    static bool EvidenceDone(Evidence e) { return e == null || !e.gameObject.activeSelf; }

    // 0..1: los cuerpos pesan el doble; las manchas cuentan por cuánto se limpiaron
    public float Progress()
    {
        float total = 0f, got = 0f;
        foreach (Body b in bodies) { total += 2f; if (BodyDone(b)) got += 2f; }
        foreach (Evidence e in evidence) { total += 1f; if (EvidenceDone(e)) got += 1f; }
        foreach (Messy m in messies) { total += 1f; if (m.Fixed) got += 1f; }
        foreach (Stain s in stains) { total += 1f; got += StainDone(s) ? 1f : Mathf.Clamp01(1f - s.dirt) * 0.95f; }
        return total <= 0f ? 1f : got / total;
    }

    public bool AllDone()
    {
        foreach (Body b in bodies) if (!BodyDone(b)) return false;
        foreach (Evidence e in evidence) if (!EvidenceDone(e)) return false;
        foreach (Messy m in messies) if (!m.Fixed) return false;
        foreach (Stain s in stains) if (!StainDone(s)) return false;
        return true;
    }

    public List<Step> Procedure()
    {
        var steps = new List<Step>();
        if (bodies.Count > 0)
        {
            int d = 0; foreach (Body b in bodies) if (BodyDone(b)) d++;
            steps.Add(new Step { label = bodies.Count == 1 ? "Sacar el cuerpo" : "Sacar los cuerpos", done = d, total = bodies.Count });
        }
        if (evidence.Count > 0)
        {
            int d = 0; foreach (Evidence e in evidence) if (EvidenceDone(e)) d++;
            steps.Add(new Step { label = "Embolsar pruebas (3)", done = d, total = evidence.Count });
        }
        if (messies.Count > 0)
        {
            int d = 0; foreach (Messy m in messies) if (m.Fixed) d++;
            steps.Add(new Step { label = "Ordenar objetos (E)", done = d, total = messies.Count });
        }
        int floor = 0, floorDone = 0, scrub = 0, scrubDone = 0;
        foreach (Stain s in stains)
        {
            if (s.needsSponge) { scrub++; if (StainDone(s)) scrubDone++; }
            else { floor++; if (StainDone(s)) floorDone++; }
        }
        if (floor > 0) steps.Add(new Step { label = "Trapear el piso (1)", done = floorDone, total = floor });
        if (scrub > 0) steps.Add(new Step { label = "Fregar con esponja (2)", done = scrubDone, total = scrub });
        return steps;
    }

    public int BodiesLeft()
    {
        int n = 0;
        foreach (Body b in bodies) if (!BodyDone(b)) n++;
        return n;
    }
}
