using UnityEngine;

// Hilos del trapeador que se mueven como tela: cada mechón se DOBLA (la punta se mueve más que
// la raíz), se queda atrás cuando giras o caminas, rebota cuando frenas y se sacude al trapear.
// Deforma los vértices de cada mechón (el FBX tiene que estar con Read/Write activado;
// el constructor de niveles lo activa solo).
public class MopStrands : MonoBehaviour
{
    [Header("Respuesta al movimiento")]
    public float stiffness = 38f;     // qué tan rápido vuelven a colgar
    public float damping = 4.5f;      // menos = rebotan más
    public float inertia = 70f;       // cuánto los empuja un cambio de velocidad
    public float drag = 9f;           // grados por m/s que se quedan atrás al moverse
    public float maxAngle = 55f;

    [Header("Movimiento propio")]
    public float idleSway = 5f;       // balanceo suave quieto (grados)
    public float waveSpeed = 7f;      // ondas que bajan por los hilos
    public float waveAmount = 6f;

    class Bundle
    {
        public Transform t;
        public Mesh mesh;
        public Vector3[] baseV, baseN, v, n;
        public float[] w;              // 0 en la raíz, 1 en la punta
        public Vector3 lastPos, lastVel;
        public Vector2 ang, vel;
        public float phase;
    }

    Bundle[] bundles;

    void Start()
    {
        var list = new System.Collections.Generic.List<Bundle>();
        int k = 0;
        foreach (Transform t in GetComponentsInChildren<Transform>(true))
        {
            if (t == transform || !t.name.StartsWith("Hebra")) continue;
            MeshFilter mf = t.GetComponent<MeshFilter>();
            if (mf == null || mf.sharedMesh == null || !mf.sharedMesh.isReadable) continue;
            var b = new Bundle { t = t, phase = k++ * 1.37f };
            b.mesh = Instantiate(mf.sharedMesh);
            b.mesh.MarkDynamic();
            mf.sharedMesh = b.mesh;
            b.baseV = b.mesh.vertices;
            b.baseN = b.mesh.normals;
            b.v = new Vector3[b.baseV.Length];
            b.n = new Vector3[b.baseN.Length];
            float len = 0.01f;
            foreach (Vector3 p in b.baseV) len = Mathf.Max(len, -p.y);
            b.w = new float[b.baseV.Length];
            for (int i = 0; i < b.w.Length; i++) b.w[i] = Mathf.Clamp01(-b.baseV[i].y / len);
            b.lastPos = t.position;
            list.Add(b);
        }
        bundles = list.ToArray();
    }

    void LateUpdate()
    {
        if (bundles == null) return;
        float dt = Mathf.Clamp(Time.deltaTime, 0.001f, 0.05f);
        float time = Time.time;
        foreach (Bundle b in bundles)
        {
            // Movimiento de la raíz del mechón, en su propio espacio (cuelga hacia -Y)
            Vector3 pos = b.t.position;
            Vector3 vel = (pos - b.lastPos) / dt;
            Vector3 acc = (vel - b.lastVel) / dt;
            b.lastPos = pos;
            b.lastVel = Vector3.Lerp(b.lastVel, vel, 0.6f);
            Vector3 lv = b.t.InverseTransformDirection(vel);
            Vector3 la = Vector3.ClampMagnitude(b.t.InverseTransformDirection(acc), 60f);

            // Se quedan atrás (arrastre) y reaccionan a los tirones (inercia)
            Vector2 target = new Vector2(lv.z, -lv.x) * drag;
            Vector2 force = new Vector2(la.z, -la.x) * inertia * 0.1f;
            float speed = lv.magnitude;
            target += new Vector2(Mathf.Sin(time * 1.9f + b.phase), Mathf.Cos(time * 1.4f + b.phase * 0.7f)) * (idleSway + speed * 6f);

            b.vel += ((target - b.ang) * stiffness + force * stiffness * 0.05f - b.vel * damping) * dt;
            b.ang += b.vel * dt;
            b.ang = Vector2.ClampMagnitude(b.ang, maxAngle);

            // Doblar los vértices: más ángulo hacia la punta, con una onda que baja por el hilo
            float wave = waveAmount * (0.3f + Mathf.Min(1f, speed));
            for (int i = 0; i < b.baseV.Length; i++)
            {
                float w = b.w[i];
                float bend = w * w;
                float ripple = Mathf.Sin(time * waveSpeed - w * 5f + b.phase) * wave * w;
                Quaternion q = Quaternion.Euler(b.ang.x * bend + ripple, 0f, b.ang.y * bend + ripple * 0.6f);
                b.v[i] = q * b.baseV[i];
                b.n[i] = q * b.baseN[i];
            }
            b.mesh.vertices = b.v;
            b.mesh.normals = b.n;
            b.mesh.RecalculateBounds();
        }
    }
}
