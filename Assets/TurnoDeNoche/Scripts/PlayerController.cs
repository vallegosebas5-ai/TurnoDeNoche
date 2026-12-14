using UnityEngine;

// Movimiento en primera persona, mirada con el mouse, herramientas, agua, orden, cuerpos e interacción.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController I;

    public const int Mop = 1, Sponge = 2, Bag = 3;

    [Header("Referencias")]
    public Transform cam;
    public GameObject mopModel;
    public GameObject spongeModel;
    public GameObject bagModel;

    [Header("Ajustes (sin mejoras)")]
    public float walkSpeed = 2.2f;
    public float runSpeed = 3.6f;
    public float mouseSensitivity = 2f;
    public float reach = 2.7f;
    public float cleanRate = 0.55f;
    [Tooltip("Cuánto se ensucia la herramienta por cada mancha limpiada (1 = sucia del todo).")]
    public float dirtPerStain = 0.34f;

    [HideInInspector] public int tool = Mop;
    [HideInInspector] public Body carried;          // cuerpo que se está cargando
    [HideInInspector] public float mopDirt;         // 0 = limpio, 1 = no limpia más
    [HideInInspector] public float spongeDirt;

    CharacterController cc;
    float pitch, verticalSpeed, bob;
    float baseWalk, baseRun, baseClean;
    Vector3 startPos, camBase, mopBase, spongeBase, bagBase;
    Quaternion startRot, mopRotBase = Quaternion.identity, spongeRotBase = Quaternion.identity, bagRotBase = Quaternion.identity;

    // Animación de las herramientas en la mano
    bool cleaningNow, movingNow;
    float cleanBlend, switchT = 1f, actionT = 1f;
    Light uvLight;
    Messy lastMessy;
    Renderer[] mopHeads = new Renderer[0];
    Color[] mopHeadColors = new Color[0];
    Renderer spongeBody;
    Color spongeColor;

    void Awake()
    {
        I = this;
        cc = GetComponent<CharacterController>();
        startPos = transform.position;
        startRot = transform.rotation;
        baseWalk = walkSpeed;
        baseRun = runSpeed;
        baseClean = cleanRate;
        if (cam) camBase = cam.localPosition;
        if (mopModel)
        {
            mopBase = mopModel.transform.localPosition;
            mopRotBase = mopModel.transform.localRotation;
            // La mopa y sus hebras se ensucian juntas
            var heads = new System.Collections.Generic.List<Renderer>();
            foreach (Renderer r in mopModel.GetComponentsInChildren<Renderer>(true))
                if (r.name == "Mopa" || r.name.StartsWith("Hebra")) heads.Add(r);
            mopHeads = heads.ToArray();
            mopHeadColors = new Color[mopHeads.Length];
            for (int i = 0; i < mopHeads.Length; i++) mopHeadColors[i] = Evidence.GetColor(mopHeads[i].material);
        }
        if (spongeModel)
        {
            spongeBase = spongeModel.transform.localPosition;
            spongeRotBase = spongeModel.transform.localRotation;
            spongeBody = spongeModel.GetComponent<Renderer>();
            if (spongeBody == null)   // esponja modelada: el cuerpo amarillo es un hijo
                foreach (Renderer r in spongeModel.GetComponentsInChildren<Renderer>(true))
                    if (r.name == "Esponja") spongeBody = r;
            if (spongeBody) spongeColor = Evidence.GetColor(spongeBody.material);
        }

        // Linterna UV (se enciende con F si se compró en la tienda)
        if (cam)
        {
            GameObject go = new GameObject("Linterna UV");
            go.transform.SetParent(cam, false);
            uvLight = go.AddComponent<Light>();
            uvLight.type = LightType.Spot;
            uvLight.color = new Color(0.55f, 0.3f, 1f);
            uvLight.intensity = 3f;
            uvLight.range = 9f;
            uvLight.spotAngle = 50f;
            uvLight.enabled = false;
        }

        if (bagModel)
        {
            bagBase = bagModel.transform.localPosition;
            bagRotBase = bagModel.transform.localRotation;
        }

        SetTool(Mop);
        ApplyUpgrades();
    }

    // Aplica las herramientas de la tienda y las habilidades del árbol.
    public void ApplyUpgrades()
    {
        SaveState s = SaveData.S;
        float speed = 1f + 0.12f * s.shoeLevel + Skills.SpeedBonus;
        walkSpeed = baseWalk * speed;
        runSpeed = baseRun * speed;
        cleanRate = baseClean * (1f + 0.3f * s.mopLevel);
    }

    public void SetUVLight(bool on)
    {
        if (uvLight) uvLight.enabled = on;
    }

    public void ResetPose()
    {
        carried = null;
        mopDirt = 0f;
        spongeDirt = 0f;
        PaintTools();
        cc.enabled = false;
        transform.SetPositionAndRotation(startPos, startRot);
        cc.enabled = true;
        pitch = 0f;
        if (cam) { cam.localRotation = Quaternion.identity; cam.localPosition = camBase; }
        SetTool(Mop);
    }

    public void SetTool(int n)
    {
        if (n != tool) switchT = 0f;   // animación de sacar la herramienta
        tool = n;
        bool free = carried == null;
        if (mopModel) mopModel.SetActive(free && n == Mop);
        if (spongeModel) spongeModel.SetActive(free && n == Sponge);
        if (bagModel) bagModel.SetActive(free && n == Bag);
    }

    public float ToolDirt(int t) { return t == Mop ? mopDirt : t == Sponge ? spongeDirt : 0f; }

    // La herramienta sucia limpia menos; al 100 % ya no limpia.
    float Efficiency(float dirt) { return dirt >= 1f ? 0f : 1f - 0.6f * dirt; }

    void PaintTools()
    {
        Color grime = new Color(0.30f, 0.20f, 0.12f);
        for (int i = 0; i < mopHeads.Length; i++)
            if (mopHeads[i]) Evidence.SetColor(mopHeads[i].material, Color.Lerp(mopHeadColors[i], grime, mopDirt));
        if (spongeBody) Evidence.SetColor(spongeBody.material, Color.Lerp(spongeColor, grime, spongeDirt));
    }

    void Update()
    {
        GameManager gm = GameManager.I;
        if (gm == null || gm.phase != GameManager.Phase.Play)
        {
            if (gm != null) gm.SetCleaning(false);
            return;
        }

        Look();
        Move();
        Tools();
        Interact(gm);
        AnimateTools();
    }

    // Movimiento de la herramienta en la mano: fregar, balanceo al caminar, sacarla, enjuagar y recoger.
    void AnimateTools()
    {
        float dt = Time.deltaTime, t = Time.time;
        cleanBlend = Mathf.MoveTowards(cleanBlend, cleaningNow ? 1f : 0f, dt * 6f);
        switchT = Mathf.Min(1f, switchT + dt * 4f);
        actionT = Mathf.Min(1f, actionT + dt * 2.2f);
        float raise = 1f - Mathf.SmoothStep(0f, 1f, switchT);   // 1 justo al cambiar de herramienta
        float dip = Mathf.Sin(actionT * Mathf.PI);               // 0 -> 1 -> 0 al enjuagar o recoger

        float sway = movingNow ? 1f : 0.25f;
        Vector3 walk = new Vector3(Mathf.Sin(bob * 0.5f) * 0.014f * sway,
                                   -Mathf.Abs(Mathf.Sin(bob * 0.5f)) * 0.014f * sway + Mathf.Sin(t * 1.6f) * 0.004f, 0f);
        Vector3 common = walk + new Vector3(0f, -0.35f * raise - 0.12f * dip, 0f);
        float shake = dip * Mathf.Sin(t * 30f);

        if (mopModel)
        {
            float s = Mathf.Sin(t * 7.5f), c = Mathf.Cos(t * 7.5f);
            Vector3 scrub = new Vector3(s * 0.16f, -0.05f, 0.06f + c * 0.07f) * cleanBlend;
            mopModel.transform.localPosition = mopBase + common + scrub;
            mopModel.transform.localRotation = mopRotBase *
                Quaternion.Euler(cleanBlend * (12f + c * 6f) + dip * 25f, s * 22f * cleanBlend, -s * 10f * cleanBlend + shake * 8f);
        }
        if (spongeModel)
        {
            float s = Mathf.Sin(t * 14f), c = Mathf.Cos(t * 14f);
            Vector3 scrub = new Vector3(s * 0.05f, c * 0.035f, 0.07f) * cleanBlend;
            spongeModel.transform.localPosition = spongeBase + common + scrub;
            spongeModel.transform.localRotation = spongeRotBase *
                Quaternion.Euler(c * 10f * cleanBlend + dip * 20f, 0f, s * 15f * cleanBlend + shake * 12f);
        }
        if (bagModel)
        {
            bagModel.transform.localPosition = bagBase + common;
            bagModel.transform.localRotation = bagRotBase * Quaternion.Euler(dip * 30f, 0f, Mathf.Sin(t * 2f) * 3f * sway);
        }
    }

    void Look()
    {
        Vector2 d = GameInput.MouseDelta() * mouseSensitivity * Settings.MouseSensitivity;
        transform.Rotate(0f, d.x, 0f);
        pitch = Mathf.Clamp(pitch - d.y, -80f, 80f);
        cam.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }

    void Move()
    {
        Vector3 dir = transform.right * GameInput.Horizontal() + transform.forward * GameInput.Vertical();
        if (dir.sqrMagnitude > 1f) dir.Normalize();

        bool running = GameInput.Running() && (carried == null || Skills.RunWhileCarrying);
        float speed = running ? runSpeed : walkSpeed;
        if (carried != null) speed *= Skills.CarrySpeed;

        if (cc.isGrounded) verticalSpeed = -1f;
        else verticalSpeed -= 9.8f * Time.deltaTime;

        cc.Move((dir * speed + Vector3.up * verticalSpeed) * Time.deltaTime);

        movingNow = dir.sqrMagnitude > 0.01f;
        if (movingNow)
        {
            float before = bob;
            bob += Time.deltaTime * (carried != null ? 6f : running ? 13f : 9f);
            // Un paso cada medio ciclo del balanceo de la cámara
            if (Mathf.FloorToInt(before / Mathf.PI) != Mathf.FloorToInt(bob / Mathf.PI) && GameManager.I) GameManager.I.PlayStep();
        }
        float amp = carried != null ? 0.05f : 0.03f;
        cam.localPosition = camBase + Vector3.up * Mathf.Sin(bob) * amp;
    }

    void Tools()
    {
        if (carried != null) return;
        if (GameInput.Down(KeyCode.Alpha1)) SetTool(Mop);
        if (GameInput.Down(KeyCode.Alpha2)) SetTool(Sponge);
        if (GameInput.Down(KeyCode.Alpha3)) SetTool(Bag);
        float scroll = GameInput.Scroll();
        if (scroll < -0.01f) SetTool(tool % 3 + 1);
        else if (scroll > 0.01f) SetTool((tool + 1) % 3 + 1);
    }

    void DropCarried()
    {
        if (carried == null) return;
        Vector3 fwd = transform.forward; fwd.y = 0f;
        carried.Drop(transform.position + fwd.normalized * 1.1f, Quaternion.Euler(0f, transform.eulerAngles.y + 90f, 0f));
        carried = null;
        SetTool(tool);
    }

    // Escena de arresto: el golpe le saca todo de las manos (el cuerpo cae hacia "away")
    public void Knocked(Vector3 away)
    {
        if (carried != null)
        {
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f) away = transform.right;
            carried.Drop(transform.position + away.normalized * 0.9f, Quaternion.Euler(0f, transform.eulerAngles.y + 90f, 0f));
            carried = null;
        }
        if (mopModel) mopModel.SetActive(false);
        if (spongeModel) spongeModel.SetActive(false);
        if (bagModel) bagModel.SetActive(false);
        if (uvLight) uvLight.enabled = false;
    }

    void ShowMessyGhost(Messy m)
    {
        if (lastMessy == m) return;
        if (lastMessy) lastMessy.ShowGhost(false);
        if (m) m.ShowGhost(true);
        lastMessy = m;
    }

    Body wrapTarget;
    float wrapT;
    const float WrapTime = 6f;

    void Interact(GameManager gm)
    {
        gm.hint = "";
        gm.targetDirt = -1f;
        gm.actionProgress = -1f;
        if (!GameInput.Held(KeyCode.R)) wrapTarget = null;

        Stain stain = null;
        Evidence evidence = null;
        LoreDocument doc = null;
        ExitDoor door = null;
        Body body = null;
        Messy messy = null;
        Water water = null;
        Door swing = null;
        Abrible furniture = null;
        IUsable usable = null;

        float maxDist = reach + Skills.ReachBonus;
        if (Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, maxDist, ~0, QueryTriggerInteraction.Collide))
        {
            stain = hit.collider.GetComponentInParent<Stain>();
            evidence = hit.collider.GetComponentInParent<Evidence>();
            doc = hit.collider.GetComponentInParent<LoreDocument>();
            door = hit.collider.GetComponentInParent<ExitDoor>();
            body = hit.collider.GetComponentInParent<Body>();
            messy = hit.collider.GetComponentInParent<Messy>();
            water = hit.collider.GetComponentInParent<Water>();
            swing = hit.collider.GetComponentInParent<Door>();
            furniture = hit.collider.GetComponentInParent<Abrible>();
            usable = hit.collider.GetComponentInParent<IUsable>();
            if (messy && messy.Fixed) messy = null;
        }

        // Brillo de pruebas: la que se mira, y con «Olfato» las cercanas
        Evidence[] all = gm.AllEvidence;
        if (all != null)
        {
            foreach (Evidence e in all)
            {
                if (e == null || !e.gameObject.activeSelf) continue;
                bool near = Skills.GlowEvidence && (e.transform.position - transform.position).sqrMagnitude < 25f;
                e.SetHighlight(e == evidence || near);
            }
        }

        bool ePressed = GameInput.Down(KeyCode.E);

        // Cargando un cuerpo: solo se puede soltar o subir a la camioneta
        if (carried != null)
        {
            ShowMessyGhost(null);
            cleaningNow = false;
            gm.SetCleaning(false);
            gm.hint = door ? "E · Cargar en la camioneta" : swing ? (swing.isOpen ? "E · Cerrar la puerta" : "E · Abrir la puerta") : "E · Soltar";
            if (ePressed)
            {
                if (swing) swing.Toggle(transform.position);
                else if (door)
                {
                    Body b = carried;
                    carried = null;
                    b.Deliver();
                    gm.DeliverBody(b);
                    SetTool(tool);
                }
                else DropCarried();
            }
            return;
        }

        ShowMessyGhost(messy);

        bool usePressed = ePressed || (tool == Bag && GameInput.MouseDown());
        bool cleaning = false;

        if (body)
        {
            bool canWrap = gm.bodiesDrip && !body.wrapped && !SaveData.S.bodyBag;
            gm.hint = "E · Cargar " + body.displayName.ToLower() + (canWrap ? "  ·  Mantén R · Envolver en sábana" : "");
            if (canWrap && GameInput.Held(KeyCode.R))
            {
                if (wrapTarget != body) { wrapTarget = body; wrapT = 0f; }
                wrapT += Time.deltaTime;
                gm.actionLabel = "ENVOLVIENDO EN LA SÁBANA";
                gm.actionProgress = Mathf.Clamp01(wrapT / WrapTime);
                if (wrapT >= WrapTime)
                {
                    body.Wrap(gm.wrapMaterial);
                    wrapTarget = null;
                    gm.actionProgress = -1f;
                    gm.PlayFurniture(false, true);
                    gm.Toast("Cuerpo envuelto: ya no gotea");
                }
            }
            else if (ePressed)
            {
                carried = body;
                body.PickUp(transform);
                SetTool(tool);
                gm.OnBodyPicked(body);
            }
        }
        else if (usable != null)
        {
            gm.hint = usable.Hint();
            if (ePressed) usable.Use();
        }
        else if (furniture)
        {
            gm.hint = (furniture.isOpen ? "E · Cerrar " : "E · Abrir ") + furniture.label;
            if (ePressed) furniture.Toggle();
        }
        else if (swing)
        {
            gm.hint = swing.isOpen ? "E · Cerrar la puerta" : "E · Abrir la puerta";
            if (ePressed) swing.Toggle(transform.position);
        }
        else if (messy)
        {
            gm.hint = "E · Acomodar " + messy.displayName.ToLower();
            if (ePressed)
            {
                messy.Fix();
                actionT = 0f;
                lastMessy = null;
                gm.OnMessyFixed(messy);
            }
        }
        else if (water)
        {
            if (tool == Bag) gm.hint = "Saca el trapeador (1) o la esponja (2) para enjuagar";
            else if (!water.CanRinse) gm.hint = "Agua sucia: usa otro balde o un fregadero";
            else
            {
                string what = tool == Mop ? "el trapeador" : "la esponja";
                gm.hint = "E · Enjuagar " + what + " en el " + water.Label + (water.infinite ? "" : " (quedan " + water.UsesLeft + ")");
                if (ePressed && water.Rinse())
                {
                    if (tool == Mop) mopDirt = 0f; else spongeDirt = 0f;
                    actionT = 0f;
                    PaintTools();
                    gm.OnRinse(water);
                }
            }
        }
        else if (stain)
        {
            gm.targetDirt = stain.dirt;
            int needed = stain.needsSponge ? Sponge : Mop;
            float dirt = ToolDirt(tool);
            if (tool != needed)
                gm.hint = stain.needsSponge ? "Esta mancha se limpia con la esponja (2)" : "Esta mancha se limpia con el trapeador (1)";
            else if (dirt >= 1f)
                gm.hint = (tool == Mop ? "El trapeador" : "La esponja") + " está sucio: enjuágalo en un balde o fregadero";
            else
            {
                gm.hint = "Mantén clic para limpiar";
                if (GameInput.MouseHeld())
                {
                    cleaning = true;
                    float before = stain.dirt;
                    float amount = Time.deltaTime * cleanRate * Skills.CleanMultiplier(gm.timeLeft) * Efficiency(dirt);
                    bool done = stain.Clean(amount, Skills.StainFinishThreshold);

                    // La herramienta se ensucia según cuánto limpió
                    float removed = (before - stain.dirt) * stain.size;
                    float rate = dirtPerStain * (SaveData.S.microfiber ? 0.6f : 1f);
                    if (tool == Mop) mopDirt = Mathf.Min(1f, mopDirt + removed * rate);
                    else spongeDirt = Mathf.Min(1f, spongeDirt + removed * rate);
                    PaintTools();

                    if (done)
                    {
                        gm.Toast(stain.hidden ? "Mancha oculta eliminada" : "Mancha eliminada");
                        gm.OnStainCleaned();
                    }
                }
            }
        }
        else if (evidence)
        {
            gm.hint = "E · Guardar " + evidence.displayName.ToLower();
            if (usePressed)
            {
                evidence.SetHighlight(false);
                actionT = 0f;
                gm.PickEvidence(evidence);
            }
        }
        else if (doc)
        {
            gm.hint = "E · Examinar";
            if (usePressed) gm.OpenDocument(doc);
        }
        else if (door)
        {
            gm.hint = "E · Salir a la camioneta";
            if (usePressed) gm.AskExit();
        }

        gm.SetCleaning(cleaning, tool == Sponge);
        cleaningNow = cleaning;
    }
}
