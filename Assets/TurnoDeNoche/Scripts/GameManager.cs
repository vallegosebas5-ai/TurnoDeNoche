using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Controla el estado del nivel: tiempo, limpieza, pruebas, cuerpos, pantallas, tablet, guardado, sonido y final.
public class GameManager : MonoBehaviour
{
    public static GameManager I;

    public enum Phase { Menu, Play, Paused, Doc, ExitAsk, End, Tablet, Arrest, Intro, Keypad }

    [Header("Nivel (los valores por defecto son los del nivel 1)")]
    public int levelNumber = 1;
    public string levelTitle = "El contador";
    [Tooltip("Hora de la llamada en minutos después de medianoche (180 = 3:00).")]
    public int startMinutes = 180;

    [TextArea(4, 10)]
    public string callText =
        "—¿Señor Arce? Calle Marina 14, departamento 3B. El dueño, un contador, ya no va a necesitar su departamento.\n\n" +
        "Quiero el piso brillando, sus cosas fuera de la vista y a él en su camioneta. La policía llega a las 3:10. No llegue tarde.";

    [TextArea(3, 8)]
    public string winStory =
        "En el asiento hay un sobre sellado con un reloj dibujado. Dentro, el pago y una nota escrita a máquina: «Puntual. Lo volveré a llamar».\n\n" +
        "En la radio, el comisario A. Ferrán habla del contador: «un robo que salió mal, nada más». Lo dice antes de que nadie haya encontrado nada.";

    [TextArea(2, 4)] public string docFoundLine = "Tomás toca la hoja del libro de cuentas en su bolsillo. ¿Quién es «R.»? ¿Y quién es «A. F.», el del favor en la comisaría?";
    [TextArea(2, 4)] public string docMissedLine = "Algo en ese departamento no cuadraba. Tal vez se le pasó algo.";

    public int basePay = 500;
    [Tooltip("Nombre de la escena del siguiente nivel. Vacío si es el último.")]
    public string nextScene = "Nivel2_LaGaviota";
    [Tooltip("Escena del menú principal.")]
    public string menuScene = "MenuPrincipal";

    [Header("Reglas del nivel")]
    public float totalTime = 600f;
    [Tooltip("Si sales con menos limpieza que esto, la policía te captura.")]
    [Range(0f, 1f)] public float requiredClean = 0.9f;

    [Header("Reglas especiales del nivel")]
    [Tooltip("Las manchas ocultas (UV) también cuentan para el porcentaje de limpieza.")]
    public bool hiddenCounts;
    [Tooltip("Los cuerpos gotean sangre si se cargan sin envolver (R).")]
    public bool bodiesDrip;
    public Material wrapMaterial;      // sábana para envolver los cuerpos
    public Material bagMaterial;       // bolsa negra (si se compraron las bolsas)
    public string deliverHint = "Llévalo a la puerta de salida";
    public string vanPlace = "la puerta de salida";
    public string allCleanHint = "Todos los cuartos están limpios: sal por la puerta del cartel verde";
    public string exitGoal = "Sal por la puerta del cartel verde antes de que llegue la policía";
    [Tooltip("Lo que recomienda el Relojero: \"S:2|motivo\" (tienda) o \"K:4|motivo\" (habilidad).")]
    public string[] recommendations;
    public static event System.Action Restarted;
    readonly List<Stain> dynamicStains = new List<Stain>();
    Material dripMat, footMat;
    CajaFuerte keypadSafe;
    string keypadEntry = "";
    float keypadShakeT, keypadOkT;
    [HideInInspector] public string actionLabel;
    [HideInInspector] public float actionProgress = -1f;
    bool dripHinted;

    [Tooltip("Lugar que aparece en la ficha de detención.")]
    public string arrestPlace = "Calle Marina 14, depto. 3B";

    [Header("Escena")]
    public Light sirenLight;
    public Light flickerLight;

    [HideInInspector] public Phase phase = Phase.Menu;
    [HideInInspector] public float timeLeft;
    [HideInInspector] public int bagged;
    [HideInInspector] public int delivered;
    [HideInInspector] public int ordered;
    [HideInInspector] public bool docFound;
    [HideInInspector] public bool uvOn;
    [HideInInspector] public string hint = "";
    [HideInInspector] public float targetDirt = -1f;

    public Evidence[] AllEvidence { get { return evidence; } }

    Stain[] stains;
    Evidence[] evidence;
    Body[] bodies;
    Messy[] messies;
    Water[] waters;
    Door[] doors;
    Abrible[] openables;
    LoreDocument[] documents;
    Room[] rooms;
    Room currentRoom;
    float roomCheckT;
    string bannerText = "";
    float bannerUntil;

    // Arresto
    bool arrested;
    float arrestT;
    string arrestReasons = "";
    LoreDocument openDoc;
    int hiddenCount;
    float levelTime;              // tiempo total de esta partida (con habilidades)
    Phase tabletReturn = Phase.Menu;

    string toastMsg = "";
    float toastUntil;

    bool won;
    int stars, pay, pointsGained;
    string endTitle = "", endStory = "", endStamp = "";

    AudioSource rain, siren, swish, scrub, music, sfx;
    AudioClip drawerClip;
    AudioClip blip, creak, doorClose, bagClip, rinseClip, bodyClip, roomClip, arrestClip;
    readonly List<AudioClip> stepClips = new List<AudioClip>();
    int lastStep = -1;
    float swishVol = 0.35f, scrubVol = 0.3f, sirenK = 1f;
    bool muted;

    // ---------- Ciclo de vida ----------

    void Awake() { I = this; }

    void Start()
    {
#if UNITY_2023_1_OR_NEWER
        stains = FindObjectsByType<Stain>(FindObjectsSortMode.None);
        evidence = FindObjectsByType<Evidence>(FindObjectsSortMode.None);
        bodies = FindObjectsByType<Body>(FindObjectsSortMode.None);
        messies = FindObjectsByType<Messy>(FindObjectsSortMode.None);
        waters = FindObjectsByType<Water>(FindObjectsSortMode.None);
        doors = FindObjectsByType<Door>(FindObjectsSortMode.None);
        openables = FindObjectsByType<Abrible>(FindObjectsSortMode.None);
        documents = FindObjectsByType<LoreDocument>(FindObjectsSortMode.None);
#else
        stains = FindObjectsOfType<Stain>();
        evidence = FindObjectsOfType<Evidence>();
        bodies = FindObjectsOfType<Body>();
        messies = FindObjectsOfType<Messy>();
        waters = FindObjectsOfType<Water>();
        doors = FindObjectsOfType<Door>();
        openables = FindObjectsOfType<Abrible>();
        documents = FindObjectsOfType<LoreDocument>();
#endif
        hiddenCount = 0;
        foreach (Stain s in stains) if (s.hidden) hiddenCount++;
#if UNITY_2023_1_OR_NEWER
        rooms = FindObjectsByType<Room>(FindObjectsSortMode.None);
#else
        rooms = FindObjectsOfType<Room>();
#endif
        System.Array.Sort(rooms, (a, b) => a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex()));
        AssignRooms();

        ResetClock();
        Settings.Apply();
        SetupAudio();
        SetCursor(false);
        if (sirenLight) sirenLight.intensity = 0f;
        ApplyUV(false);

        // El Relojero llama al empezar (solo la primera vez que entras a este nivel en la sesión)
        if (introLines != null && introLines.Length > 0 && !callHeard.Contains(levelNumber)) BeginCall();
    }

    void ResetClock()
    {
        levelTime = totalTime + Skills.ExtraTime;
        timeLeft = levelTime;
    }

    void Update()
    {
        if (flickerLight)
            flickerLight.intensity = 1.2f + Mathf.Sin(Time.time * 2f) * 0.05f - (Mathf.Sin(Time.time * 13f) > 0.97f ? 0.8f : 0f);

        if (GameInput.Down(KeyCode.M)) ToggleMute();

        if (phase == Phase.Intro) { UpdateCall(); return; }
        if (phase == Phase.Keypad && GameInput.Down(KeyCode.Escape)) { Resume(); return; }
        if (phase == Phase.Menu && GameInput.Down(KeyCode.R)) { BeginCall(); return; }
        if (phase == Phase.Arrest) { UpdateArrest(); return; }
        if (phase == Phase.Tablet && (GameInput.Down(KeyCode.Tab) || GameInput.Down(KeyCode.Escape))) { CloseTablet(); return; }
        if (phase == Phase.Paused && GameInput.Down(KeyCode.Escape)) { Resume(); return; }
        if (phase != Phase.Play) return;

        if (GameInput.Down(KeyCode.Escape)) { Pause(); return; }
        if (GameInput.Down(KeyCode.Tab)) { OpenTablet(Phase.Play); return; }
        if (GameInput.Down(KeyCode.F)) ToggleUV();

        if (GameInput.Down(KeyCode.H)) helpUntil = Time.time < helpUntil ? -1f : Time.time + 30f;   // ayuda de controles
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) { timeLeft = 0f; Finish(false); return; }

        UpdateSiren();
        UpdateRooms();
    }

    // ---------- Cuartos: cada uno con su procedimiento ----------

    void AssignRooms()
    {
        if (rooms == null || rooms.Length == 0) return;
        foreach (Room r in rooms) r.Clear();
        foreach (Stain s in stains) if (!s.hidden) RoomAt(s.transform.position).stains.Add(s);
        foreach (Evidence e in evidence) RoomAt(e.transform.position).evidence.Add(e);
        foreach (Body b in bodies) RoomAt(b.transform.position).bodies.Add(b);
        foreach (Messy m in messies) RoomAt(m.targetPos).messies.Add(m);   // el cuarto donde va el objeto
    }

    Room RoomAt(Vector3 p)
    {
        Room best = rooms[0];
        float bestD = float.MaxValue;
        foreach (Room r in rooms)
        {
            if (r.Contains(p)) return r;
            float d = r.DistanceTo(p);
            if (d < bestD) { bestD = d; best = r; }
        }
        return best;
    }

    void UpdateRooms()
    {
        if (rooms == null || rooms.Length == 0) return;
        Vector3 pp = PlayerController.I ? PlayerController.I.transform.position : Vector3.zero;
        Room now = null;
        foreach (Room r in rooms) if (r.Contains(pp)) now = r;
        if (now != currentRoom)
        {
            currentRoom = now;
            if (now != null && !now.done && now.HasTasks) Banner(now.roomName.ToUpper(), 1.4f);
        }

        roomCheckT -= Time.deltaTime;
        if (roomCheckT > 0f) return;
        roomCheckT = 0.2f;
        bool all = true;
        foreach (Room r in rooms)
        {
            if (!r.HasTasks) continue;
            if (!r.done && r.AllDone())
            {
                r.done = true;
                Banner("✔  " + r.roomName.ToUpper() + " AL 100 %", 2.6f);
                Play(roomClip, Sfx.Vol("cuarto_listo", 0.8f));
            }
            if (!r.done) all = false;
        }
        if (all && !allRoomsAnnounced)
        {
            allRoomsAnnounced = true;
            Toast(allCleanHint);
        }
    }
    bool allRoomsAnnounced;

    void Banner(string text, float seconds)
    {
        bannerText = text;
        bannerUntil = Time.time + seconds;
    }

    // Pasos: alterna entre las variantes para que no suene repetido
    public void PlayStep()
    {
        if (stepClips.Count == 0) return;
        int i = Random.Range(0, stepClips.Count);
        if (stepClips.Count > 1 && i == lastStep) i = (i + 1) % stepClips.Count;
        lastStep = i;
        Play(stepClips[i], Sfx.Vol("pasos", 0.35f) * Random.Range(0.85f, 1f));
        if (Huellas.I && PlayerController.I) Huellas.I.OnStep(PlayerController.I.transform.position);
    }

    void Play(AudioClip c, float volume = 1f) { if (sfx && c) sfx.PlayOneShot(c, volume); }

    // ---------- Acciones llamadas por el jugador ----------

    public void PickEvidence(Evidence e)
    {
        e.gameObject.SetActive(false);
        bagged++;
        Toast("Prueba guardada: " + e.displayName + " (" + bagged + "/" + evidence.Length + ")");
        Play(bagClip, Sfx.Vol("bolsa", 0.8f));
    }

    public void DeliverBody(Body b)
    {
        delivered++;
        Play(bodyClip, Sfx.Vol("cuerpo", 0.9f));
        string msg = "Cuerpo cargado en la camioneta (" + delivered + "/" + bodies.Length + ")";
        if (Skills.TimePerBody > 0f) { timeLeft += Skills.TimePerBody; msg += " · +" + Mathf.RoundToInt(Skills.TimePerBody) + " s"; }
        Toast(msg);
    }

    public void OnMessyFixed(Messy m)
    {
        ordered++;
        PlayBlip();
        Toast(m.displayName + " en su lugar (" + ordered + "/" + MessyCount() + ")");
    }

    public void OnRinse(Water w)
    {
        Play(rinseClip, Sfx.Vol("enjuagar", 0.8f));
        Toast(w.infinite ? "Herramienta enjuagada en el " + w.Label : "Herramienta enjuagada · al balde le quedan " + w.UsesLeft + " usos");
    }

    public void OnStainCleaned()
    {
        if (Skills.TimePerStain > 0f)
        {
            timeLeft += Skills.TimePerStain;
            Toast("Mancha eliminada · +" + Mathf.RoundToInt(Skills.TimePerStain) + " s");
        }
    }

    public void OpenDocument(LoreDocument d)
    {
        d.gameObject.SetActive(false);
        docFound = true;
        openDoc = d;
        PlayBlip();
        Open(Phase.Doc);
    }

    public void AskExit() { Open(Phase.ExitAsk); }

    public void SetCleaning(bool on, bool sponge = false)
    {
        if (swish) swish.volume = on && !sponge ? swishVol : 0f;
        if (scrub) scrub.volume = on && sponge ? scrubVol : 0f;
    }

    public void Toast(string msg)
    {
        toastMsg = msg;
        toastUntil = Time.time + 2.4f;
    }

    // ---------- Flujo del nivel ----------

    public float CleanPercent()
    {
        // Solo las manchas visibles: las ocultas (UV) son un extra para las 3 estrellas
        if (stains == null || stains.Length == 0) return 1f;
        float sum = 0f;
        int n = 0;
        foreach (Stain s in stains)
        {
            if (s.hidden && !hiddenCounts) continue;
            sum += 1f - s.dirt;
            n++;
        }
        return n == 0 ? 1f : sum / n;
    }

    bool HiddenAllClean()
    {
        if (stains == null) return true;
        foreach (Stain s in stains) if (s.hidden && s.dirt > 0.001f) return false;
        return true;
    }

    int BodyCount() { return bodies != null ? bodies.Length : 0; }
    int MessyCount() { return messies != null ? messies.Length : 0; }

    void StartGame()
    {
        if (PlayerController.I) PlayerController.I.ApplyUpgrades();
        phase = Phase.Play;
        SetCursor(true);
    }

    void Pause() { Open(Phase.Paused); }

    void Resume() { phase = Phase.Play; SetCursor(true); }

    void Open(Phase p)
    {
        phase = p;
        SetCleaning(false);
        SetCursor(false);
    }

    void OpenTablet(Phase from)
    {
        tabletReturn = from;
        Open(Phase.Tablet);
    }

    void CloseTablet()
    {
        if (PlayerController.I) PlayerController.I.ApplyUpgrades();
        if (tabletReturn == Phase.Play) Resume();
        else phase = tabletReturn;
    }

    void ToggleUV()
    {
        if (!SaveData.S.uvLamp)
        {
            Toast("Necesitas la linterna UV: cómprala en la tienda de la tablet (Tab)");
            return;
        }
        ApplyUV(!uvOn);
    }

    void ApplyUV(bool on)
    {
        uvOn = on;
        if (stains != null) foreach (Stain s in stains) s.SetUV(on);
        if (PlayerController.I) PlayerController.I.SetUVLight(on);
    }

    void Finish(bool exited)
    {
        float p = CleanPercent();
        // La policía te captura si se acaba el tiempo, si sales con menos del mínimo o si dejas un cuerpo
        arrested = !exited || p < requiredClean || delivered < BodyCount();
        won = !arrested && bagged == evidence.Length && ordered == MessyCount();
        stars = !won ? 0 : (p >= 0.995f && HiddenAllClean()) ? 3 : p >= 0.95f ? 2 : 1;
        pay = !won ? 0 : Mathf.RoundToInt(basePay * (stars == 3 ? 1.3f : stars == 2 ? 1f : 0.7f));
        pointsGained = 0;

        if (won)
        {
            SaveState s = SaveData.S;
            int i = Mathf.Clamp(levelNumber - 1, 0, s.bestStars.Length - 1);
            pointsGained = SaveData.AwardLevel(i, stars, docFound);
            s.money += pay;
            s.bestStars[i] = Mathf.Max(s.bestStars[i], stars);
            if (docFound) s.docs[i] = true;
            if (s.unlockedLevel < levelNumber + 1) s.unlockedLevel = levelNumber + 1;
            SaveData.Save();

            endTitle = "TRABAJO LIMPIO";
            endStamp = "EN LA CAMIONETA · " + ClockText() + " A.M.";
            endStory = winStory + "\n\n" + (docFound ? docFoundLine : docMissedLine);
        }
        else if (arrested)
        {
            endTitle = "CAPTURADO";
            endStamp = "COMISARÍA DE PUERTO ALCÁZAR · " + (exited ? ClockText() : ArrivalText()) + " A.M.";
            var why = new System.Text.StringBuilder();
            if (!exited) why.Append("•  Se acabó el tiempo: la policía llegó y te encontró adentro.\n");
            if (p < requiredClean) why.Append("•  Limpieza " + Mathf.FloorToInt(p * 100f) + " % (mínimo " + Mathf.RoundToInt(requiredClean * 100f) + " %): había sangre a la vista.\n");
            foreach (Room r in rooms ?? new Room[0])
                if (r.BodiesLeft() > 0) why.Append("•  Dejaste " + (r.BodiesLeft() == 1 ? "un cuerpo" : r.BodiesLeft() + " cuerpos") + " en " + r.InName + ".\n");
            if ((rooms == null || rooms.Length == 0) && delivered < BodyCount()) why.Append("•  Dejaste un cuerpo en la escena.\n");
            if (bagged < evidence.Length) why.Append("•  Quedaron " + (evidence.Length - bagged) + " pruebas sin embolsar.\n");
            arrestReasons = why.ToString().TrimEnd();
            endStory = exited
                ? "Tomás no alcanza a salir. Una linterna le da en la cara, «¡Policía!», y una patada lo tira al piso. Se despierta esposado en la comisaría. Nadie conoce al Relojero. Tomás tampoco."
                : "Se acabó el tiempo. Luces rojas y azules en la ventana, pasos en la escalera, una linterna y un golpe seco. Tomás se despierta esposado. El Relojero no vuelve a llamar.";
        }
        else
        {
            endTitle = "TRABAJO A MEDIAS";
            endStamp = "TELÉFONO PÚBLICO · MINUTOS DESPUÉS";
            endStory = delivered < BodyCount()
                ? "—Dejó a alguien atrás, señor Arce. Eso no se olvida. Ni se paga."
                : ordered < MessyCount()
                    ? "—La policía notó que alguien había movido los muebles, señor Arce. Un lugar desordenado habla. No pago trabajos a medias."
                    : "—Le pedí que no quedara nada a la vista, señor Arce. No pago trabajos a medias.";
        }

        ApplyUV(false);
        if (arrested)
        {
            StartArrest();
            return;
        }
        if (sirenLight) sirenLight.intensity = 0f;
        if (siren) siren.volume = 0f;
        Open(Phase.End);
    }

    void Restart()
    {
        if (PlayerController.I) PlayerController.I.ResetPose();
        foreach (Stain s in stains) s.ResetStain();
        foreach (Evidence e in evidence) { e.gameObject.SetActive(true); e.SetHighlight(false); }
        foreach (Body b in bodies) b.ResetBody();
        foreach (Messy m in messies) m.ResetMess();
        foreach (Water w in waters) w.ResetWater();
        foreach (Door d in doors) d.ResetDoor();
        if (openables != null) foreach (Abrible a in openables) a.ResetState();
        if (rooms != null) foreach (Room r in rooms) r.done = false;
        currentRoom = null;
        allRoomsAnnounced = false;
        arrested = false;
        bannerUntil = 0f;
        ordered = 0;
        foreach (LoreDocument d in documents) d.gameObject.SetActive(true);
        bagged = 0;
        delivered = 0;
        docFound = false;
        ResetClock();
        ApplyUV(false);
        if (sirenLight) sirenLight.intensity = 0f;
        if (siren) siren.volume = 0f;
        HidePolice();
        if (rain && arrestRain >= 0f) { rain.volume = arrestRain; arrestRain = -1f; }
#if UNITY_2023_1_OR_NEWER
        foreach (ExitDoor e in FindObjectsByType<ExitDoor>(FindObjectsSortMode.None)) e.ResetExit();
#else
        foreach (ExitDoor e in FindObjectsOfType<ExitDoor>()) e.ResetExit();
#endif
        ClearDynamicStains();
        dripHinted = false;
        if (Restarted != null) Restarted();
        StartGame();
    }

    void GoToScene(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Toast("Primero construye ese nivel desde el menú Turno de Noche");
            return;
        }
        SetCursor(false);
        SceneManager.LoadScene(sceneName);
    }

    bool HasNext() { return !string.IsNullOrEmpty(nextScene); }

    void SetCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    void UpdateSiren()
    {
        if (timeLeft > 60f)
        {
            if (sirenLight) sirenLight.intensity = 0f;
            if (siren) siren.volume = 0f;
            return;
        }
        float f = 1f - timeLeft / 60f;
        bool red = Mathf.Sin(Time.time * 8f) > 0f;
        if (sirenLight)
        {
            sirenLight.color = red ? new Color(1f, 0.2f, 0.2f) : new Color(0.2f, 0.4f, 1f);
            sirenLight.intensity = (1f + f * 2f) * (red ? 1f : 0.3f);
        }
        if (siren) siren.volume = (0.05f + f * 0.15f) * sirenK;
    }

    // ---------- Texto auxiliar ----------

    string TimeText(float t)
    {
        int s = Mathf.Max(0, Mathf.CeilToInt(t));
        return (s / 60) + ":" + (s % 60).ToString("00");
    }

    static string FormatClock(int minutes)
    {
        int h = (minutes / 60) % 12;
        if (h == 0) h = 12;
        return h + ":" + (minutes % 60).ToString("00");
    }

    string ClockText()
    {
        int total = Mathf.RoundToInt(totalTime / 60f);
        int elapsed = Mathf.Min(total, Mathf.FloorToInt(Mathf.Max(0f, levelTime - timeLeft) / 60f));
        return FormatClock(startMinutes + elapsed);
    }

    string ArrivalText()
    {
        return FormatClock(startMinutes + Mathf.RoundToInt(totalTime / 60f));
    }

    static string Direction(float angle)
    {
        float a = Mathf.Abs(angle);
        string side = angle > 0f ? "a la derecha" : "a la izquierda";
        if (a < 25f) return "adelante";
        if (a < 70f) return "adelante " + side;
        if (a < 115f) return side;
        if (a < 155f) return "atrás " + side;
        return "atrás";
    }

    // ---------- Sonido generado por código (no hace falta importar audios) ----------

    void SetupAudio()
    {
        // Si pusiste un archivo en Resources/Sonidos con ese nombre, se usa ese; si no, el generado
        rain = MakeLoop(Sfx.Get("lluvia", () => NoiseClip("Lluvia", 0.12f)), Sfx.Vol("lluvia", 0.25f));
        swish = MakeLoop(Sfx.Get("trapeador", () => NoiseClip("Trapeador", 0.45f)), 0f);
        scrub = MakeLoop(Sfx.Get("esponja", () => NoiseClip("Esponja", 0.8f)), 0f);
        siren = MakeLoop(Sfx.Get("sirena", SirenClip), 0f);
        swishVol = Sfx.Vol("trapeador", 0.35f);
        scrubVol = Sfx.Vol("esponja", 0.3f);
        sirenK = Sfx.Vol("sirena", 1f);
        AudioClip amb = Sfx.Get("ambiente");                  // música o ambiente opcional (sin respaldo)
        if (amb) music = MakeLoop(amb, Sfx.Vol("ambiente", 0.18f));
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        blip = Sfx.Get("recoger", BlipClip);
        creak = Sfx.Get("puerta_abrir", () => Sfx.Get("puerta", CreakClip));
        doorClose = Sfx.Get("puerta_cerrar", () => creak);
        drawerClip = Sfx.Get("cajon", () => Sfx.Burst("Cajon", 0.28f, 0.35f, 0.3f, 0.5f));
        bagClip = Sfx.Get("bolsa", () => Sfx.Burst("Bolsa", 0.35f, 0.5f, 0.1f, 0.6f));
        rinseClip = Sfx.Get("enjuagar", () => Sfx.Burst("Agua", 0.9f, 0.25f, 0.15f, 0.5f));
        bodyClip = Sfx.Get("cuerpo", () => Sfx.Burst("Golpe", 0.5f, 0.03f, 0.02f, 3f));
        stepClips.Clear();
        stepClips.Add(Sfx.Get("pasos", () => Sfx.Burst("Paso", 0.12f, 0.08f, 0.05f, 1.6f)));
        foreach (string k in new[] { "pasos2", "pasos3" })
        {
            AudioClip c = Sfx.Get(k);
            if (c) stepClips.Add(c);
        }
        roomClip = Sfx.Get("cuarto_listo", () => Sfx.Chime("CuartoListo", new[] { 659f, 784f, 1047f }, 0.12f, 0.25f));
        arrestClip = Sfx.Get("arresto", () => Sfx.Whoop("Arresto", 3f, 0.35f));
        shoutClip = Sfx.Get("policia_alto");
        radioClip = Sfx.Get("policia_radio");
        hitClip = Sfx.Get("golpe", () => Sfx.Burst("Golpe2", 0.5f, 0.02f, 0.01f, 3f));
        fallClip = Sfx.Get("caida", () => Sfx.Burst("Caida", 0.4f, 0.04f, 0.02f, 2f));
        ringingClip = Sfx.Get("zumbido");
        voice = gameObject.AddComponent<AudioSource>();
        voice.playOnAwake = false;
        voice.spatialBlend = 0f;
        ringClip = Sfx.Get("telefono_timbre", () => Sfx.Chime("Timbre", new[] { 1180f, 1745f, 1180f, 1745f, 1180f, 1745f }, 0.12f, 0.3f));
        pickupClip = Sfx.Get("telefono_descolgar", () => Sfx.Burst("Descolgar", 0.2f, 0.4f, 0.01f, 0.8f));
        hangupClip = Sfx.Get("telefono_colgar", () => Sfx.Chime("Colgar", new[] { 425f, 0f, 425f, 0f, 425f }, 0.25f, 0.25f));
    }

    AudioSource MakeLoop(AudioClip clip, float volume)
    {
        AudioSource a = gameObject.AddComponent<AudioSource>();
        a.clip = clip;
        a.loop = true;
        a.volume = volume;
        a.spatialBlend = 0f;
        a.playOnAwake = false;
        a.Play();
        return a;
    }

    AudioClip NoiseClip(string clipName, float smooth)
    {
        int rate = 44100, len = rate * 2;
        float[] data = new float[len];
        System.Random rng = new System.Random(clipName.GetHashCode());
        float prev = 0f;
        for (int i = 0; i < len; i++)
        {
            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            prev += (white - prev) * smooth;
            data[i] = prev;
        }
        AudioClip c = AudioClip.Create(clipName, len, 1, rate, false);
        c.SetData(data, 0);
        return c;
    }

    AudioClip SirenClip()
    {
        int rate = 44100, len = rate * 2;
        float[] data = new float[len];
        double phaseAcc = 0;
        for (int i = 0; i < len; i++)
        {
            double t = (double)i / rate;
            double freq = 700 + 160 * System.Math.Sin(2 * System.Math.PI * 0.5 * t);
            phaseAcc += 2 * System.Math.PI * freq / rate;
            data[i] = 0.5f * (float)System.Math.Sin(phaseAcc);
        }
        AudioClip c = AudioClip.Create("Sirena", len, 1, rate, false);
        c.SetData(data, 0);
        return c;
    }

    AudioClip BlipClip()
    {
        int rate = 44100, len = rate / 5;
        float[] data = new float[len];
        double phaseAcc = 0;
        for (int i = 0; i < len; i++)
        {
            float k = (float)i / len;
            double freq = 520 + 360 * k;
            phaseAcc += 2 * System.Math.PI * freq / rate;
            data[i] = 0.4f * (1f - k) * (float)System.Math.Sin(phaseAcc);
        }
        AudioClip c = AudioClip.Create("Blip", len, 1, rate, false);
        c.SetData(data, 0);
        return c;
    }

    void PlayBlip() { Play(blip, Sfx.Vol("recoger", 1f)); }

    // Puertas de muebles y cajones
    public void PlayFurniture(bool opening, bool drawer)
    {
        if (drawer) Play(drawerClip, 0.7f);
        else if (opening) Play(creak, Sfx.Vol("puerta_abrir", 0.6f) * 0.55f);
        else Play(doorClose, Sfx.Vol("puerta_cerrar", 0.6f) * 0.6f);
    }

    public void PlayDoor(bool opening = true)
    {
        if (opening) Play(creak, Sfx.Vol("puerta_abrir", 0.6f));
        else Play(doorClose, Sfx.Vol("puerta_cerrar", 0.6f));
    }

    // Chirrido de bisagra generado por código
    AudioClip CreakClip()
    {
        int rate = 44100, len = (int)(rate * 0.45f);
        float[] data = new float[len];
        double phaseAcc = 0;
        System.Random rng = new System.Random(5);
        for (int i = 0; i < len; i++)
        {
            float k = (float)i / len;
            double freq = 180 + 140 * System.Math.Sin(k * 9.0) + rng.NextDouble() * 25;
            phaseAcc += 2 * System.Math.PI * freq / rate;
            float saw = (float)((phaseAcc / System.Math.PI) % 2.0) - 1f;
            float env = Mathf.Sin(k * Mathf.PI) * (0.6f + 0.4f * Mathf.Sin(k * 60f));
            data[i] = 0.25f * saw * env;
        }
        AudioClip c = AudioClip.Create("Bisagra", len, 1, rate, false);
        c.SetData(data, 0);
        return c;
    }

    void ToggleMute()
    {
        muted = !muted;
        AudioListener.volume = muted ? 0f : Settings.Volume;
        Toast(muted ? "Sonido apagado" : "Sonido encendido");
    }

    // ---------- Interfaz (IMGUI: no necesita Canvas ni configuración) ----------

    GUIStyle sPanel, sPaper, sTitle, sBig, sSmall, sSmallRight, sLabel, sHint, sButton, sGhost, sStars, sRoom, sRoomRight, sStamp;
    Texture2D texPanel, texPaper, texBar, texBarFill, texBarLow, texDot, texShade, texCircle;

    static Texture2D CircleTex()
    {
        const int N = 128;
        Texture2D t = new Texture2D(N, N) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01((1f - d) * N * 0.5f)));
            }
        t.Apply();
        return t;
    }
    readonly Color cFg = new Color(0.87f, 0.9f, 0.94f);
    readonly Color cPaper = new Color(0.91f, 0.886f, 0.816f);
    readonly Color cInk = new Color(0.14f, 0.125f, 0.105f);
    readonly Color cMuted = new Color(0.54f, 0.59f, 0.66f);
    readonly Color cOk = new Color(0.435f, 0.75f, 0.557f);
    readonly Color cAlert = new Color(0.88f, 0.27f, 0.23f);

    static Texture2D Tex(Color c)
    {
        Texture2D t = new Texture2D(1, 1);
        t.SetPixel(0, 0, c);
        t.Apply();
        return t;
    }

    void InitStyles()
    {
        if (sPanel != null) return;
        texPanel = Tex(new Color(0.047f, 0.067f, 0.10f, 0.92f));
        texPaper = Tex(cPaper);
        texBar = Tex(new Color(1f, 1f, 1f, 0.12f));
        texBarFill = Tex(cOk);
        texBarLow = Tex(new Color(0.84f, 0.63f, 0.23f));
        texDot = Tex(new Color(1f, 1f, 1f, 0.9f));
        texShade = Tex(new Color(0.02f, 0.03f, 0.05f, 0.82f));

        sPanel = new GUIStyle { normal = { background = texPanel }, padding = new RectOffset(14, 14, 10, 10) };
        sPaper = new GUIStyle { normal = { background = texPaper, textColor = cInk }, padding = new RectOffset(22, 22, 18, 18), fontSize = 17, wordWrap = true, richText = true };
        sTitle = new GUIStyle { fontSize = 64, fontStyle = FontStyle.Bold, normal = { textColor = cFg }, richText = true };
        sBig = new GUIStyle { fontSize = 28, fontStyle = FontStyle.Bold, normal = { textColor = cFg } };
        sSmall = new GUIStyle { fontSize = 13, normal = { textColor = cMuted }, wordWrap = true };
        sSmallRight = new GUIStyle(sSmall) { alignment = TextAnchor.UpperRight };
        sLabel = new GUIStyle { fontSize = 17, normal = { textColor = cFg }, wordWrap = true, richText = true };
        sHint = new GUIStyle { fontSize = 18, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
        sButton = new GUIStyle
        {
            fontSize = 19, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
            normal = { background = texPaper, textColor = cInk },
            hover = { background = Tex(Color.white), textColor = cInk },
            active = { background = texPaper, textColor = cInk }
        };
        sGhost = new GUIStyle(sButton)
        {
            normal = { background = texPanel, textColor = Color.white },
            hover = { background = Tex(new Color(1f, 1f, 1f, 0.15f)), textColor = Color.white },
            active = { background = texPanel, textColor = Color.white }
        };
        sStars = new GUIStyle { fontSize = 36, normal = { textColor = new Color(0.91f, 0.76f, 0.35f) }, richText = true };
        sRoom = new GUIStyle { fontSize = 14, normal = { textColor = cFg }, richText = true, clipping = TextClipping.Clip };
        sRoomRight = new GUIStyle(sRoom) { alignment = TextAnchor.UpperRight };
        sStamp = new GUIStyle { fontSize = 60, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.8f, 0.1f, 0.08f, 0.95f) } };
    }

    void OnGUI()
    {
        InitStyles();
        float scale = Screen.height / 720f;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
        float W = Screen.width / scale, H = 720f;

        bool inLevel = phase == Phase.Play || phase == Phase.Paused || phase == Phase.Doc || phase == Phase.ExitAsk
                       || (phase == Phase.Tablet && tabletReturn == Phase.Play);
        if (inLevel) DrawHud(W, H);

        switch (phase)
        {
            case Phase.Menu: DrawMenu(W, H); break;
            case Phase.Paused: DrawPause(W, H); break;
            case Phase.Doc: DrawDoc(W, H); break;
            case Phase.ExitAsk: DrawExitAsk(W, H); break;
            case Phase.End: if (arrested) DrawCaptured(W, H); else DrawEnd(W, H); break;
            case Phase.Arrest: DrawArrest(W, H); break;
            case Phase.Intro: DrawCall(W, H); break;
            case Phase.Keypad: DrawKeypad(W, H); break;
            case Phase.Tablet: if (TabletUI.Draw(W, H)) CloseTablet(); break;
        }

        // Aviso temporal (visible en cualquier pantalla menos la tablet, que tiene los suyos)
        if (Time.time < toastUntil && phase != Phase.Tablet)
        {
            HudInit();
            float tw = Mathf.Min(hCenter.CalcSize(new GUIContent(toastMsg)).x + 48f, W - 32f);
            Rect tr = new Rect(W / 2 - tw / 2, 104, tw, 36);
            GUI.Box(tr, GUIContent.none, hPill);
            GUI.color = cAccent; GUI.DrawTexture(new Rect(tr.x + 14, tr.y + 15, 6, 6), rBar); GUI.color = Color.white;
            GUI.Label(new Rect(tr.x + 18, tr.y, tw - 22, 36), toastMsg, hCenter);
        }
    }

    // =====================================================================================
    // HUD con estilo del juego: paneles oscuros redondeados, íconos, tipografías del menú,
    // barras con la marca del mínimo, ranuras de herramientas y teclas en las pistas.
    // =====================================================================================
    [Header("Tipografías del HUD (las pone el constructor)")]
    public Font hudTitleFont;
    public Font hudUiFont;
    public Font hudBodyFont;

    readonly Color cAccent = new Color(0.91f, 0.70f, 0.30f);
    Texture2D rPanel, rPanelHot, rPill, rKey, rBar, rRing;
    readonly Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>();
    GUIStyle hPanel, hPanelHot, hPill, hKey, hHead, hHeadRight, hLabel, hLabelRight, hValue, hTiny, hTinyRight, hCenter, hClock;
    float helpUntil = -1f;

    // Rectángulo redondeado con borde fino (se estira en 9 partes)
    static Texture2D Rounded(int size, int radius, Color fill, Color border)
    {
        var t = new Texture2D(size, size) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(radius - x - 0.5f, x + 0.5f - (size - radius), 0f);
                float dy = Mathf.Max(radius - y - 0.5f, y + 0.5f - (size - radius), 0f);
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(radius - d + 0.5f);
                bool edge = d > radius - 1.5f || x == 0 || y == 0 || x == size - 1 || y == size - 1;
                Color c = edge ? Color.Lerp(fill, border, border.a) : fill;
                c.a = edge ? Mathf.Max(fill.a, border.a) * a : fill.a * a;
                t.SetPixel(x, y, c);
            }
        t.Apply();
        return t;
    }

    Texture2D Icon(string n)
    {
        Texture2D t;
        if (!icons.TryGetValue(n, out t)) { t = Resources.Load<Texture2D>("HUD/" + n); icons[n] = t; }
        return t;
    }

    void DrawIcon(Rect r, string n, Color c)
    {
        Texture2D t = Icon(n);
        if (t == null) return;
        Color old = GUI.color;
        GUI.color = new Color(c.r, c.g, c.b, c.a * old.a);
        GUI.DrawTexture(r, t, ScaleMode.ScaleToFit);
        GUI.color = old;
    }

    void HudInit()
    {
        if (hPanel != null) return;
        rPanel = Rounded(32, 9, new Color(0.035f, 0.045f, 0.065f, 0.80f), new Color(1f, 1f, 1f, 0.10f));
        rPanelHot = Rounded(32, 9, new Color(0.06f, 0.07f, 0.09f, 0.90f), new Color(cAccent.r, cAccent.g, cAccent.b, 0.85f));
        rPill = Rounded(32, 15, new Color(0.03f, 0.04f, 0.06f, 0.82f), new Color(1f, 1f, 1f, 0.12f));
        rKey = Rounded(32, 6, new Color(0.92f, 0.90f, 0.84f, 1f), new Color(0f, 0f, 0f, 0.3f));
        rBar = Rounded(16, 3, Color.white, Color.white);
        rRing = Rounded(32, 15, new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.9f));
        RectOffset b = new RectOffset(10, 10, 10, 10);
        Font title = hudTitleFont, ui = hudUiFont ? hudUiFont : hudBodyFont, body = hudBodyFont;
        hPanel = new GUIStyle { normal = { background = rPanel }, border = b };
        hPanelHot = new GUIStyle { normal = { background = rPanelHot }, border = b };
        hPill = new GUIStyle { normal = { background = rPill }, border = new RectOffset(15, 15, 15, 15) };
        hKey = new GUIStyle { normal = { background = rKey, textColor = cInk }, border = new RectOffset(6, 6, 6, 6), font = ui, fontSize = 15, alignment = TextAnchor.MiddleCenter };
        hHead = new GUIStyle { font = title, fontSize = 19, normal = { textColor = cFg }, richText = true, clipping = TextClipping.Clip };
        hHeadRight = new GUIStyle(hHead) { alignment = TextAnchor.UpperRight };
        hLabel = new GUIStyle { font = body, fontSize = 14, normal = { textColor = cFg }, richText = true, clipping = TextClipping.Clip };
        hLabelRight = new GUIStyle(hLabel) { alignment = TextAnchor.UpperRight };
        hValue = new GUIStyle { font = ui, fontSize = 19, normal = { textColor = cFg }, alignment = TextAnchor.UpperRight, richText = true };
        hTiny = new GUIStyle { font = ui, fontSize = 11, normal = { textColor = cMuted }, richText = true, clipping = TextClipping.Clip };
        hTinyRight = new GUIStyle(hTiny) { alignment = TextAnchor.UpperRight };
        hCenter = new GUIStyle { font = body, fontSize = 16, normal = { textColor = Color.white }, alignment = TextAnchor.MiddleCenter, richText = true };
        hClock = new GUIStyle { font = title, fontSize = 30, normal = { textColor = cFg }, richText = true };
        helpUntil = Time.time + 25f;
    }

    void Bar(Rect r, float v, Color fill, float marker = -1f)
    {
        Color old = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, 0.10f * old.a);
        GUI.DrawTexture(r, rBar);
        if (v > 0.001f)
        {
            GUI.color = new Color(fill.r, fill.g, fill.b, old.a);
            GUI.DrawTexture(new Rect(r.x, r.y, Mathf.Max(r.height, r.width * Mathf.Clamp01(v)), r.height), rBar);
        }
        if (marker >= 0f)
        {
            GUI.color = new Color(1f, 1f, 1f, 0.85f * old.a);
            GUI.DrawTexture(new Rect(r.x + r.width * marker - 1f, r.y - 3f, 2f, r.height + 6f), Texture2D.whiteTexture);
        }
        GUI.color = old;
    }

    // Fila de objetivo: ícono, nombre, valor y barra
    void StatRow(Rect r, string icon, string label, string value, float v, bool done, float marker = -1f, Color? fillOverride = null)
    {
        Color ic = done ? cOk : cAccent;
        DrawIcon(new Rect(r.x, r.y + 3, 22, 22), done ? "check" : icon, ic);
        GUI.Label(new Rect(r.x + 32, r.y + 1, r.width - 100, 16), label, hTiny);
        hValue.normal.textColor = done ? cOk : cFg;
        GUI.Label(new Rect(r.x + 32, r.y - 4, r.width - 32, 24), value, hValue);
        hValue.normal.textColor = cFg;
        Bar(new Rect(r.x + 32, r.y + 22, r.width - 32, 4), v, fillOverride ?? (done ? cOk : cAccent), marker);
    }

    void KeyHint(float cx, float y, string text)
    {
        // "E · Abrir la heladera" -> tecla E en un recuadro + texto
        string key = null, msg = text;
        int dot = text.IndexOf(" · ");
        if (dot > 0 && dot <= 6) { key = text.Substring(0, dot); msg = text.Substring(dot + 3); }
        float tw = hCenter.CalcSize(new GUIContent(msg)).x;
        float kw = key != null ? Mathf.Max(26f, hKey.CalcSize(new GUIContent(key)).x + 12f) : 0f;
        float w = tw + kw + (key != null ? 30f : 24f);
        Rect r = new Rect(cx - w / 2f, y, w, 32);
        GUI.Box(r, GUIContent.none, hPill);
        float x = r.x + 12f;
        if (key != null) { GUI.Box(new Rect(x, r.y + 5, kw, 22), key, hKey); x += kw + 8f; }
        GUI.Label(new Rect(x, r.y, tw + 4, 32), msg, hCenter);
    }

    void ToolSlot(Rect r, int number, string icon, string name, bool on, float dirt)
    {
        if (on) r.y -= 6f;
        GUI.Box(r, GUIContent.none, on ? hPanelHot : hPanel);
        Color ic = on ? Color.white : new Color(cMuted.r, cMuted.g, cMuted.b, 0.9f);
        DrawIcon(new Rect(r.x + r.width / 2f - 15f, r.y + 8, 30, 30), icon, ic);
        GUI.Box(new Rect(r.x + 7, r.y + 7, 18, 18), number.ToString(), hKey);
        hTiny.alignment = TextAnchor.UpperCenter;
        hTiny.normal.textColor = on ? cFg : cMuted;
        GUI.Label(new Rect(r.x, r.y + 41, r.width, 14), name, hTiny);
        hTiny.alignment = TextAnchor.UpperLeft;
        hTiny.normal.textColor = cMuted;
        if (dirt >= 0f)
            Bar(new Rect(r.x + 12, r.yMax - 10, r.width - 24, 3), dirt, Color.Lerp(new Color(0.55f, 0.78f, 0.95f), new Color(0.62f, 0.36f, 0.18f), dirt));
    }

    void DrawHud(float W, float H)
    {
        HudInit();
        if (uvOn)
        {
            GUI.color = new Color(0.45f, 0.25f, 1f, 0.10f);
            GUI.DrawTexture(new Rect(0, 0, W, H), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        if (timeLeft <= 60f && phase == Phase.Play)
        {
            float f = 1f - timeLeft / 60f;
            bool red = Mathf.Sin(Time.time * 8f) > 0f;
            GUI.color = red ? new Color(0.9f, 0.25f, 0.2f, 0.05f + 0.09f * f) : new Color(0.25f, 0.45f, 0.9f, 0.05f + 0.09f * f);
            GUI.DrawTexture(new Rect(0, 0, W, H), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        // --- Reloj: hora de la escena y cuenta regresiva a la policía
        Rect ck = new Rect(16, 14, 262, 78);
        GUI.Box(ck, GUIContent.none, hPanel);
        bool hurry = timeLeft <= 60f;
        DrawIcon(new Rect(ck.x + 14, ck.y + 14, 28, 28), "reloj", hurry ? cAlert : cAccent);
        GUI.Label(new Rect(ck.x + 52, ck.y + 8, 140, 36), ClockText() + " <size=15>A.M.</size>", hClock);
        GUI.Label(new Rect(ck.x + 52, ck.y + 46, 200, 14), "POLICÍA EN", hTiny);
        hValue.normal.textColor = hurry ? cAlert : cFg;
        GUI.Label(new Rect(ck.x + 52, ck.y + 39, ck.width - 66, 24), TimeText(timeLeft), hValue);
        hValue.normal.textColor = cFg;
        Bar(new Rect(ck.x + 52, ck.y + 64, ck.width - 66, 4), levelTime > 0f ? timeLeft / levelTime : 0f, hurry ? cAlert : new Color(0.55f, 0.7f, 0.95f));
        GUI.Label(new Rect(ck.x + 194, ck.y + 12, 56, 14), "LLEGAN " + ArrivalText(), hTinyRight);

        // --- Objetivos (arriba a la derecha)
        float p = CleanPercent();
        int rows = 2 + (MessyCount() > 0 ? 1 : 0) + (BodyCount() > 0 ? 1 : 0);
        Rect ob = new Rect(W - 266, 14, 250, 24 + rows * 40);
        GUI.Box(ob, GUIContent.none, hPanel);
        GUI.Label(new Rect(ob.x + 14, ob.y + 8, 200, 14), "ORDEN DE TRABAJO · NIVEL " + levelNumber, hTiny);
        float y = ob.y + 28;
        int ev = evidence != null ? evidence.Length : 0;
        StatRow(new Rect(ob.x + 14, y, ob.width - 28, 30), "gota", "LIMPIEZA (MÍN. " + Mathf.RoundToInt(requiredClean * 100f) + " %)", Mathf.FloorToInt(p * 100f) + " %", p, p >= requiredClean, requiredClean,
            p >= requiredClean ? cOk : Color.Lerp(cAlert, cAccent, p / Mathf.Max(0.01f, requiredClean)));
        y += 40;
        StatRow(new Rect(ob.x + 14, y, ob.width - 28, 30), "bolsa", "PRUEBAS EMBOLSADAS", bagged + " / " + ev, ev > 0 ? (float)bagged / ev : 1f, bagged >= ev);
        y += 40;
        if (MessyCount() > 0)
        {
            StatRow(new Rect(ob.x + 14, y, ob.width - 28, 30), "silla", "OBJETOS ORDENADOS", ordered + " / " + MessyCount(), (float)ordered / MessyCount(), ordered >= MessyCount());
            y += 40;
        }
        if (BodyCount() > 0)
            StatRow(new Rect(ob.x + 14, y, ob.width - 28, 30), "camioneta", "CUERPOS CARGADOS", delivered + " / " + BodyCount(), (float)delivered / BodyCount(), delivered >= BodyCount());
        if (SaveData.S.uvLamp)
        {
            Rect uv = new Rect(ob.xMax - 150, ob.yMax + 8, 150, 30);
            GUI.Box(uv, GUIContent.none, hPill);
            DrawIcon(new Rect(uv.x + 12, uv.y + 6, 18, 18), "uv", uvOn ? new Color(0.7f, 0.5f, 1f) : cMuted);
            GUI.Label(new Rect(uv.x + 36, uv.y + 9, 110, 14), uvOn ? "UV ENCENDIDA · F" : "UV APAGADA · F", hTiny);
        }

        DrawRooms(W, H);

        // --- Cartel grande al entrar a un cuarto o terminarlo
        if (Time.time < bannerUntil)
        {
            float a = Mathf.Clamp01((bannerUntil - Time.time) * 2f);
            bool doneBanner = bannerText.StartsWith("✔");
            string txt = doneBanner ? bannerText.Substring(1).Trim() : bannerText;
            GUI.color = new Color(1f, 1f, 1f, a);
            float bw = Mathf.Max(300f, hHead.CalcSize(new GUIContent(txt)).x * 1.5f + 90f);
            Rect br = new Rect(W / 2 - bw / 2, 150, bw, 56);
            GUI.Box(br, GUIContent.none, doneBanner ? hPanelHot : hPanel);
            if (doneBanner) DrawIcon(new Rect(br.x + 18, br.y + 14, 28, 28), "check", cOk);
            int fs = hHead.fontSize;
            hHead.fontSize = 26; hHead.alignment = TextAnchor.MiddleCenter;
            hHead.normal.textColor = doneBanner ? cOk : cFg;
            GUI.Label(new Rect(br.x + (doneBanner ? 30 : 0), br.y, br.width - (doneBanner ? 30 : 0), br.height), txt, hHead);
            hHead.fontSize = fs; hHead.alignment = TextAnchor.UpperLeft; hHead.normal.textColor = cFg;
            GUI.color = Color.white;
        }

        // --- Mira, pista y progreso de la mancha
        bool aiming = !string.IsNullOrEmpty(hint) || targetDirt >= 0f;
        GUI.color = new Color(1f, 1f, 1f, aiming ? 0.95f : 0.6f);
        float cs = aiming ? 16f : 6f;
        GUI.DrawTexture(new Rect(W / 2 - cs / 2, H / 2 - cs / 2, cs, cs), aiming ? rRing : texDot);
        GUI.color = Color.white;
        if (!string.IsNullOrEmpty(hint)) KeyHint(W / 2, H / 2 + 22, hint);
        if (actionProgress >= 0f)
        {
            Rect ar = new Rect(W / 2 - 110, H / 2 + 60, 220, 20);
            GUI.Label(new Rect(ar.x, ar.y - 2, ar.width, 14), actionLabel, new GUIStyle(hTiny) { alignment = TextAnchor.UpperCenter, normal = { textColor = cFg } });
            Bar(new Rect(ar.x + 20, ar.y + 14, ar.width - 40, 4), actionProgress, cAccent);
        }
        if (targetDirt >= 0f)
        {
            Rect sr = new Rect(W / 2 - 90, H / 2 + (string.IsNullOrEmpty(hint) ? 24 : 60), 180, 20);
            GUI.Label(new Rect(sr.x, sr.y - 2, sr.width, 14), "MANCHA " + Mathf.FloorToInt((1f - targetDirt) * 100f) + " % LIMPIA", new GUIStyle(hTiny) { alignment = TextAnchor.UpperCenter, normal = { textColor = cFg } });
            Bar(new Rect(sr.x + 20, sr.y + 14, sr.width - 40, 4), 1f - targetDirt, Color.Lerp(cAccent, cOk, 1f - targetDirt));
        }

        // --- Herramientas (abajo al centro)
        bool carrying = PlayerController.I && PlayerController.I.carried != null;
        PlayerController pc = PlayerController.I;
        int tool = pc ? pc.tool : 1;
        if (carrying)
        {
            Rect r = new Rect(W / 2 - 200, H - 72, 400, 56);
            GUI.Box(r, GUIContent.none, hPanelHot);
            DrawIcon(new Rect(r.x + 16, r.y + 12, 32, 32), "cuerpo", cAccent);
            int fs = hHead.fontSize; hHead.fontSize = 17;
            GUI.Label(new Rect(r.x + 60, r.y + 8, r.width - 70, 22), "CUERPO AL HOMBRO", hHead);
            hHead.fontSize = fs;
            GUI.Label(new Rect(r.x + 60, r.y + 31, r.width - 70, 16), "Llévalo a la puerta del cartel verde · E para soltarlo", hTiny);
        }
        else
        {
            if (SaveData.S.scanner && PlayerController.I && evidence != null) DrawScanner(W, H);
            float sw = 112f, gap = 10f, x0 = W / 2 - (sw * 3 + gap * 2) / 2;
            ToolSlot(new Rect(x0, H - 78, sw, 64), 1, "trapeador", "TRAPEADOR", tool == PlayerController.Mop, pc ? pc.mopDirt : 0f);
            ToolSlot(new Rect(x0 + sw + gap, H - 78, sw, 64), 2, "esponja", "ESPONJA", tool == PlayerController.Sponge, pc ? pc.spongeDirt : 0f);
            ToolSlot(new Rect(x0 + 2 * (sw + gap), H - 78, sw, 64), 3, "bolsa", "BOLSA", tool == PlayerController.Bag, -1f);
        }

        // --- Controles: se ven al empezar y con H
        if (Time.time < helpUntil)
        {
            Rect hr = new Rect(16, H - 150, 300, 134);
            GUI.Box(hr, GUIContent.none, hPanel);
            string[] lines = { "WASD|mover   ·   Shift correr", "Clic|usar la herramienta", "E|recoger · acomodar · abrir · cargar", "1 2 3|cambiar herramienta", "F|linterna UV   ·   Tab tablet", "Esc|pausa   ·   H ocultar ayuda" };
            for (int i = 0; i < lines.Length; i++)
            {
                string[] kv = lines[i].Split('|');
                float kw = Mathf.Max(24f, hKey.CalcSize(new GUIContent(kv[0])).x + 10f);
                GUI.Box(new Rect(hr.x + 12, hr.y + 10 + i * 20, kw, 17), kv[0], new GUIStyle(hKey) { fontSize = 11 });
                GUI.Label(new Rect(hr.x + 20 + kw, hr.y + 12 + i * 20, hr.width - kw - 30, 16), kv[1], hTiny);
            }
        }
        else
        {
            Rect hp = new Rect(16, H - 42, 118, 26);
            GUI.Box(hp, GUIContent.none, hPill);
            GUI.Box(new Rect(hp.x + 8, hp.y + 5, 18, 16), "H", new GUIStyle(hKey) { fontSize = 11 });
            GUI.Label(new Rect(hp.x + 32, hp.y + 7, 90, 14), "CONTROLES", hTiny);
        }
    }

    // Procedimiento del cuarto actual y resumen de todos los cuartos (arriba a la izquierda)
    void DrawRooms(float W, float H)
    {
        if (rooms == null || rooms.Length == 0) return;
        float x = 16f, y = 100f, w = 262f;
        if (currentRoom != null && currentRoom.HasTasks)
        {
            List<Room.Step> steps = currentRoom.Procedure();
            float h = 64f + steps.Count * 24f;
            Rect pr = new Rect(x, y, w, h);
            GUI.Box(pr, GUIContent.none, currentRoom.done ? hPanelHot : hPanel);
            float prog = currentRoom.Progress();
            GUI.Label(new Rect(x + 14, y + 9, 150, 14), "PROCEDIMIENTO", hTiny);
            GUI.Label(new Rect(x + 14, y + 22, w - 90, 24), currentRoom.roomName, hHead);
            hValue.normal.textColor = currentRoom.done ? cOk : cFg;
            GUI.Label(new Rect(x + 14, y + 22, w - 28, 24), currentRoom.done ? "100 %" : Mathf.FloorToInt(prog * 100f) + " %", hValue);
            hValue.normal.textColor = cFg;
            Bar(new Rect(x + 14, y + 49, w - 28, 4), prog, currentRoom.done ? cOk : cAccent);
            float sy = y + 60;
            bool marked = false;
            for (int i = 0; i < steps.Count; i++)
            {
                Room.Step st = steps[i];
                bool now = !st.Complete && !marked;
                if (now) marked = true;
                if (now)
                {
                    GUI.color = new Color(cAccent.r, cAccent.g, cAccent.b, 0.14f);
                    GUI.DrawTexture(new Rect(x + 6, sy - 1, w - 12, 22), rBar);
                    GUI.color = Color.white;
                }
                Rect circ = new Rect(x + 14, sy + 2, 16, 16);
                if (st.Complete) DrawIcon(circ, "check", cOk);
                else
                {
                    GUI.color = now ? cAccent : new Color(1f, 1f, 1f, 0.35f);
                    GUI.DrawTexture(circ, rRing);
                    GUI.color = Color.white;
                }
                hLabel.normal.textColor = st.Complete ? cMuted : now ? Color.white : new Color(0.78f, 0.82f, 0.88f);
                GUI.Label(new Rect(x + 38, sy + 1, w - 96, 20), st.label, hLabel);
                hLabelRight.normal.textColor = hLabel.normal.textColor;
                GUI.Label(new Rect(x + 38, sy + 1, w - 52, 20), st.done + "/" + st.total, hLabelRight);
                sy += 24f;
            }
            hLabel.normal.textColor = cFg; hLabelRight.normal.textColor = cFg;
            y += h + 8f;
        }

        int shown = 0;
        foreach (Room r in rooms) if (r.HasTasks) shown++;
        Rect lr = new Rect(x, y, w, 30f + shown * 21f);
        GUI.Box(lr, GUIContent.none, hPanel);
        GUI.Label(new Rect(x + 14, y + 9, 200, 14), "CUARTOS", hTiny);
        float ly = y + 26f;
        foreach (Room r in rooms)
        {
            if (!r.HasTasks) continue;
            bool here = r == currentRoom;
            hLabel.normal.textColor = r.done ? cMuted : here ? Color.white : new Color(0.78f, 0.82f, 0.88f);
            string name = here ? "<b>" + r.roomName + "</b>" : r.roomName;
            GUI.Label(new Rect(x + 14, ly, 110, 20), name, hLabel);
            if (r.BodiesLeft() > 0) DrawIcon(new Rect(x + 116, ly + 2, 18, 16), "cuerpo", cAlert);
            if (r.done) DrawIcon(new Rect(x + w - 32, ly + 1, 18, 18), "check", cOk);
            else
            {
                float pr2 = r.Progress();
                Bar(new Rect(x + 140, ly + 8, w - 200, 4), pr2, here ? cAccent : new Color(0.6f, 0.65f, 0.72f));
                GUI.Label(new Rect(x + 14, ly, w - 28, 20), Mathf.FloorToInt(pr2 * 100f) + "%", hLabelRight);
            }
            ly += 21f;
        }
        hLabel.normal.textColor = cFg;
    }

    // Luces de patrulla mientras te arrestan
    void DrawScanner(float W, float H)
    {
        Transform pt = PlayerController.I.transform;
        Evidence best = null;
        float bestDist = float.MaxValue;
        foreach (Evidence e in evidence)
        {
            if (e == null || !e.gameObject.activeSelf) continue;
            Vector3 d = e.transform.position - pt.position;
            d.y = 0f;
            if (d.magnitude < bestDist) { bestDist = d.magnitude; best = e; }
        }

        string text;
        if (best == null) text = "ESCÁNER · No quedan pruebas";
        else
        {
            Vector3 to = best.transform.position - pt.position; to.y = 0f;
            Vector3 fwd = pt.forward; fwd.y = 0f;
            text = "ESCÁNER · " + best.displayName + " · " + bestDist.ToString("0.0") + " m · " + Direction(Vector3.SignedAngle(fwd, to, Vector3.up));
        }
        Rect r = new Rect(W / 2 - 300, H - 104, 600, 34);
        GUI.Box(r, GUIContent.none, sPanel);
        GUI.Label(r, text, sHint);
    }

    // dirt < 0: la herramienta no se ensucia (no se dibuja la barra)
    void DrawTool(Rect r, string text, bool on, float dirt)
    {
        GUI.Box(r, GUIContent.none, sPanel);
        sHint.normal.textColor = on ? Color.white : cMuted;
        GUI.Label(new Rect(r.x, r.y - (dirt >= 0f ? 4f : 0f), r.width, r.height), text, sHint);
        sHint.normal.textColor = Color.white;
        if (dirt >= 0f)
        {
            Rect bar = new Rect(r.x + 12, r.yMax - 11, r.width - 24, 4);
            GUI.DrawTexture(bar, texBar);
            GUI.color = Color.Lerp(new Color(0.5f, 0.75f, 0.95f), new Color(0.6f, 0.38f, 0.2f), dirt);
            GUI.DrawTexture(new Rect(bar.x, bar.y, bar.width * dirt, bar.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }
        if (on) GUI.DrawTexture(new Rect(r.x, r.yMax - 3, r.width, 3), texPaper);
    }

    Rect Card(float W, float H, float width, float height)
    {
        GUI.DrawTexture(new Rect(0, 0, W, H), texShade);
        width = Mathf.Min(width, W - 32f);
        return new Rect((W - width) / 2f, Mathf.Max(20f, (H - height) / 2f), width, height);
    }

    void DrawMenu(float W, float H)
    {
        Rect c = Card(W, H, 640, 660);
        bool rec = recommendations != null && recommendations.Length > 0 && W >= 1000f;
        if (rec) c.x = Mathf.Max(16f, (W - (640f + 24f + 320f)) / 2f);
        if (rec) DrawRecommendations(new Rect(c.xMax + 24f, c.y, 320f, 660f));
        float y = c.y;
        GUI.Label(new Rect(c.x, y, c.width - 260, 20), "NIVEL " + levelNumber + " · " + levelTitle.ToUpper(), sSmall);
        GUI.Label(new Rect(c.xMax - 260, y, 260, 20), "DINERO: $" + SaveData.S.money + " · PUNTOS: " + Skills.Available(), sSmallRight);
        y += 24;
        GUI.Label(new Rect(c.x, y, c.width, 76), "TURNO DE <color=#9e2b25>NOCHE</color>", sTitle);
        y += 84;

        string call = "<b><color=#9e2b25>LLAMADA ENTRANTE · TELÉFONO PÚBLICO · " + FormatClock(startMinutes) + " A.M.</color></b>\n\n" +
                      callText + "\n\n— El Relojero";
        float ch = sPaper.CalcHeight(new GUIContent(call), c.width);
        GUI.Box(new Rect(c.x, y, c.width, ch), call, sPaper);
        y += ch + 16;

        int nb = BodyCount();
        string goals =
            "□  Limpia al menos el " + Mathf.RoundToInt(requiredClean * 100f) + " % de las manchas (si no, la policía te captura)\n" +
            "□  Cada cuarto tiene su procedimiento: al llegar al 100 % queda terminado\n" +
            "□  Mete las " + evidence.Length + " pruebas en la bolsa\n" +
            (MessyCount() > 0 ? "□  Acomoda los " + MessyCount() + " objetos que están fuera de lugar\n" : "") +
            (nb > 0 ? "□  Carga " + (nb == 1 ? "el cuerpo" : "los " + nb + " cuerpos") + " en la camioneta (llévalos a " + vanPlace + ")\n" : "") +
            "□  " + exitGoal;
        if (hiddenCount > 0)
            goals += hiddenCounts
                ? "\n<color=#b79cff>Ojo: " + hiddenCount + " manchas solo se ven con la linterna UV y cuentan para el " + Mathf.RoundToInt(requiredClean * 100f) + " %</color>"
                : "\n<color=#b79cff>Extra: " + hiddenCount + " manchas solo se ven con la linterna UV</color>";
        float gh = sLabel.CalcHeight(new GUIContent(goals), c.width);
        GUI.Label(new Rect(c.x, y, c.width, gh), goals, sLabel);
        y += gh + 16;

        float x = c.x;
        if (GUI.Button(new Rect(x, y, 210, 48), "EMPEZAR TURNO", sButton)) StartGame();
        x += 222;
        if (GUI.Button(new Rect(x, y, 150, 48), "TABLET", sGhost)) OpenTablet(Phase.Menu);
        x += 162;
        if (GUI.Button(new Rect(x, y, 220, 48), "MENÚ PRINCIPAL", sGhost)) GoToScene(menuScene);
        y += 62;

        GUI.Label(new Rect(c.x, y, c.width - 214, 40), "Al empezar, el mouse controla la cámara. Tab abre la tablet, Esc pausa y H muestra los controles.", sSmall);
        if (introLines != null && introLines.Length > 0 && GUI.Button(new Rect(c.xMax - 200, y - 4, 200, 36), "↻ REPETIR LLAMADA", sGhost)) BeginCall();
    }

    void DrawPause(float W, float H)
    {
        Rect c = Card(W, H, 580, 200);
        GUI.Label(new Rect(c.x, c.y, c.width, 20), "PAUSA", sSmall);
        GUI.Label(new Rect(c.x, c.y + 24, c.width, 50), "El reloj se detuvo", sBig);
        if (GUI.Button(new Rect(c.x, c.y + 90, 170, 48), "CONTINUAR", sButton)) Resume();
        if (GUI.Button(new Rect(c.x + 182, c.y + 90, 180, 48), "REINICIAR", sGhost)) Restart();
        if (GUI.Button(new Rect(c.x + 374, c.y + 90, 200, 48), "MENÚ PRINCIPAL", sGhost)) GoToScene(menuScene);
    }

    void DrawDoc(float W, float H)
    {
        Rect c = Card(W, H, 580, 440);
        float y = c.y;
        GUI.Label(new Rect(c.x, y, c.width, 20), "DOCUMENTO SECRETO · NIVEL " + levelNumber, sSmall);
        y += 28;
        string text = openDoc ? "<b><color=#9e2b25>" + openDoc.title + "</color></b>\n\n" + openDoc.body : "";
        float th = sPaper.CalcHeight(new GUIContent(text), c.width);
        GUI.Box(new Rect(c.x, y, c.width, th), text, sPaper);
        y += th + 14;
        string note = openDoc ? openDoc.note : "";
        float nh = sSmall.CalcHeight(new GUIContent(note), c.width);
        GUI.Label(new Rect(c.x, y, c.width, nh), note, sSmall);
        y += nh + 16;
        if (GUI.Button(new Rect(c.x, y, 240, 48), "SEGUIR LIMPIANDO", sButton))
        {
            Resume();
            Toast("Documento guardado en el expediente de la tablet");
        }
    }

    void DrawExitAsk(float W, float H)
    {
        Rect c = Card(W, H, 560, 360);
        float p = CleanPercent();
        GUI.Label(new Rect(c.x, c.y, c.width, 20), "PUERTA DE SALIDA", sSmall);
        GUI.Label(new Rect(c.x, c.y + 24, c.width, 50), "¿Terminar el turno?", sBig);
        string stats =
            "Limpieza:  <b>" + Mathf.FloorToInt(p * 100f) + " %</b>" + (p >= requiredClean ? "" : "  <color=#e0443a>(mínimo " + Mathf.RoundToInt(requiredClean * 100f) + " %)</color>") + "\n" +
            "Pruebas en la bolsa:  <b>" + bagged + " / " + evidence.Length + "</b>" + (bagged == evidence.Length ? "" : "  <color=#e0443a>(faltan)</color>") + "\n" +
            (MessyCount() > 0 ? "Objetos en su lugar:  <b>" + ordered + " / " + MessyCount() + "</b>" + (ordered == MessyCount() ? "" : "  <color=#e0443a>(faltan)</color>") + "\n" : "") +
            (BodyCount() > 0 ? "Cuerpos en la camioneta:  <b>" + delivered + " / " + BodyCount() + "</b>" + (delivered == BodyCount() ? "" : "  <color=#e0443a>(faltan)</color>") + "\n" : "") +
            "Tiempo restante:  <b>" + TimeText(timeLeft) + "</b>";
        GUI.Label(new Rect(c.x, c.y + 80, c.width, 150), stats, sLabel);
        bool risky = p < requiredClean || delivered < BodyCount();
        if (risky)
            GUI.Label(new Rect(c.x, c.y + 222, c.width, 22), "<color=#e0443a><b>Si sales así, la policía te va a capturar.</b></color>", sLabel);
        if (GUI.Button(new Rect(c.x, c.y + 250, 250, 48), "SALIR A LA CAMIONETA", risky ? sGhost : sButton)) Finish(true);
        if (GUI.Button(new Rect(c.x + 266, c.y + 250, 230, 48), "SEGUIR LIMPIANDO", sGhost)) Resume();
    }

    void DrawEnd(float W, float H)
    {
        Rect c = Card(W, H, 620, 680);
        float y = c.y;
        GUI.Label(new Rect(c.x, y, c.width - 260, 20), "FIN DEL TURNO · NIVEL " + levelNumber, sSmall);
        GUI.Label(new Rect(c.xMax - 260, y, 260, 20), "DINERO: $" + SaveData.S.money + " · PUNTOS: " + Skills.Available(), sSmallRight);
        y += 24;

        sBig.fontSize = 42;
        sBig.normal.textColor = won ? cOk : cAlert;
        GUI.Label(new Rect(c.x, y, c.width, 50), endTitle, sBig);
        sBig.fontSize = 28;
        sBig.normal.textColor = cFg;
        y += 54;

        string starText = "";
        for (int i = 1; i <= 3; i++) starText += i <= stars ? "★ " : "<color=#ffffff30>★</color> ";
        GUI.Label(new Rect(c.x, y, c.width, 44), starText, sStars);
        y += 48;

        string story = "<b><color=#9e2b25>" + endStamp + "</color></b>\n\n" + endStory;
        float sh = sPaper.CalcHeight(new GUIContent(story), c.width);
        GUI.Box(new Rect(c.x, y, c.width, sh), story, sPaper);
        y += sh + 14;

        float p = CleanPercent();
        string stats =
            "Limpieza:  <b>" + Mathf.FloorToInt(p * 100f) + " %</b>     Pruebas:  <b>" + bagged + " / " + evidence.Length + "</b>" +
            (MessyCount() > 0 ? "     Orden:  <b>" + ordered + " / " + MessyCount() + "</b>" : "") +
            (BodyCount() > 0 ? "     Cuerpos:  <b>" + delivered + " / " + BodyCount() + "</b>" : "") + "\n" +
            "Documento secreto:  <b>" + (docFound ? "encontrado" : "no encontrado") + "</b>     Tiempo:  <b>" + TimeText(levelTime - timeLeft) + "</b>\n" +
            "Pago de esta noche:  <b>$" + pay + "</b>" +
            (pointsGained > 0 ? "     <color=#2fd3c6>+" + pointsGained + (pointsGained == 1 ? " punto" : " puntos") + " de habilidad</color>" : "");
        float sth = sLabel.CalcHeight(new GUIContent(stats), c.width);
        GUI.Label(new Rect(c.x, y, c.width, sth), stats, sLabel);
        y += sth + 16;

        float x = c.x;
        if (won && HasNext())
        {
            if (GUI.Button(new Rect(x, y, 220, 48), "SIGUIENTE NIVEL", sButton)) GoToScene(nextScene);
            x += 232;
        }
        if (GUI.Button(new Rect(x, y, 150, 48), "TABLET", won && !HasNext() ? sButton : sGhost)) OpenTablet(Phase.End);
        x += 162;
        if (GUI.Button(new Rect(x, y, 190, 48), won ? "REPETIR NIVEL" : "REINTENTAR", won ? sGhost : sButton)) Restart();
        y += 58;
        if (GUI.Button(new Rect(c.x, y, 220, 44), "MENÚ PRINCIPAL", sGhost)) GoToScene(menuScene);
        y += 54;

        if (won && !HasNext())
            GUI.Label(new Rect(c.x, y, c.width, 40), "Fin de la versión alfa. Los niveles 3 y 4 llegan en la versión beta.", sSmall);
    }

    // =====================================================================================
    // LLAMADA DEL RELOJERO: al cargar el nivel suena el teléfono, el cliente explica el trabajo
    // y cómo se juega, con voz y subtítulos. Las voces van en Resources/Voces/nivel{N}_01, _02...
    // (si falta un audio, la línea se muestra igual solo con subtítulo).
    // =====================================================================================
    [Header("Llamada inicial")]
    public string callerName = "EL RELOJERO";
    [Tooltip("Una línea por audio. Lo que va entre [ ] se resalta como tecla.")]
    [TextArea(2, 4)]
    public string[] introLines =
    {
        "¿Señor Arce? No diga mi nombre. Me dicen el Relojero, y tengo un trabajo para usted.",
        "Calle Marina 14, departamento 3B. El dueño era contador. Ya no va a necesitar su departamento.",
        "La policía pasa a las 3:10. Tiene diez minutos. Ni uno más.",
        "El cuerpo está en el estudio. Cárgueselo al hombro con la [E] y llévelo a la puerta del cartel verde. Mi camioneta espera abajo.",
        "Casquillos, teléfonos, billeteras... Saque la bolsa con el [3] y guárdelo todo. No deje ni una prueba.",
        "La sangre del piso, con el trapeador [1]. Paredes y muebles, con la esponja [2]. Cuando se ensucien, enjuáguelos en un balde o en el fregadero.",
        "Lo que esté tirado o fuera de lugar, devuélvalo a su sitio. Tiene que parecer que aquí no pasó nada.",
        "Vaya cuarto por cuarto. Cuando uno esté al 100 %, pase al siguiente.",
        "Una cosa más. Si se va con menos del 90 % limpio, o deja el cuerpo, la policía lo va a estar esperando a usted.",
        "El pago, como siempre, en el sobre. Tic, tac.",
    };

    static readonly HashSet<int> callHeard = new HashSet<int>();
    enum CallStep { Ringing, Talking, Ended }
    CallStep callStep;
    AudioSource voice;
    AudioClip ringClip, pickupClip, hangupClip;
    float callT, callStart, callLength, nextRing, lineT, lineLen, rainBase = -1f, vuT;
    int rings, callLine;
    readonly List<string> subSegs = new List<string>();
    readonly List<string> subPlain = new List<string>();
    int subLen;
    readonly float[] vuBuf = new float[256];
    readonly float[] vuBars = new float[26];
    GUIStyle hSub, hCallName;

    void BeginCall()
    {
        Open(Phase.Intro);
        callStep = CallStep.Ringing;
        callT = 0f;
        rings = 0;
        nextRing = 0.6f;
        callLine = -1;
        subSegs.Clear(); subPlain.Clear(); subLen = 0;
        for (int i = 0; i < vuBars.Length; i++) vuBars[i] = 0f;
        if (rain)
        {
            if (rainBase < 0f) rainBase = rain.volume;
            rain.volume = rainBase * 0.45f;          // la lluvia baja para escuchar bien
        }
    }

    void UpdateCall()
    {
        float dt = Time.deltaTime;
        callT += dt;
        bool skipAll = GameInput.Down(KeyCode.Return) || GameInput.Down(KeyCode.KeypadEnter) || GameInput.Down(KeyCode.Escape);
        bool next = GameInput.Down(KeyCode.E) || GameInput.Down(KeyCode.Space) || GameInput.MouseDown();

        if (skipAll && callStep != CallStep.Ended) { EndCall(true); return; }

        switch (callStep)
        {
            case CallStep.Ringing:
                if (callT >= nextRing)
                {
                    if (rings >= 3) { AnswerCall(); break; }      // contesta solo después de 3 timbres
                    if (voice && ringClip) { voice.Stop(); voice.clip = ringClip; voice.volume = Sfx.Vol("telefono_timbre", 0.6f); voice.Play(); }
                    rings++;
                    nextRing += 3f;
                }
                if (next && callT > 0.25f) AnswerCall();
                break;

            case CallStep.Talking:
                lineT += dt;
                if (next) { NextLine(); break; }
                if (lineT >= lineLen + 0.45f) NextLine();
                UpdateVu(dt);
                break;

            case CallStep.Ended:
                for (int i = 0; i < vuBars.Length; i++) vuBars[i] = Mathf.MoveTowards(vuBars[i], 0f, dt * 2f);
                if (callT >= 1.9f) FinishCall();
                break;
        }
    }

    void AnswerCall()
    {
        if (voice) voice.Stop();
        Play(pickupClip, Sfx.Vol("telefono_descolgar", 0.8f));
        callStep = CallStep.Talking;
        callStart = Time.time;
        callLine = -1;
        lineT = 0f;
        lineLen = 0.15f;                            // pequeña pausa antes de la primera frase
    }

    void NextLine()
    {
        callLine++;
        if (callLine >= introLines.Length) { EndCall(false); return; }
        string text = introLines[callLine];
        BuildSubtitle(text);
        AudioClip c = Resources.Load<AudioClip>("Voces/nivel" + levelNumber + "_" + (callLine + 1).ToString("00"));
        if (voice)
        {
            voice.Stop();
            voice.clip = c;
            voice.volume = 1f;
            if (c) voice.Play();
        }
        lineLen = c ? c.length : subLen * 0.055f + 1.2f;   // sin audio: tiempo de lectura
        lineT = 0f;
    }

    void EndCall(bool skipped)
    {
        if (voice) voice.Stop();
        Play(hangupClip, Sfx.Vol("telefono_colgar", 0.7f));
        callLength = callStep == CallStep.Talking ? Time.time - callStart : 0f;
        callStep = CallStep.Ended;
        callT = skipped ? 0.9f : 0f;
        callHeard.Add(levelNumber);
    }

    void FinishCall()
    {
        if (rain && rainBase >= 0f) rain.volume = rainBase;
        phase = Phase.Menu;                          // pasa a la ficha del trabajo
    }

    // Medidor de voz: lee lo que está sonando y empuja una barra nueva cada 50 ms
    void UpdateVu(float dt)
    {
        vuT += dt;
        if (vuT < 0.05f) return;
        vuT = 0f;
        float rms = 0f;
        if (voice && voice.isPlaying)
        {
            voice.GetOutputData(vuBuf, 0);
            for (int i = 0; i < vuBuf.Length; i++) rms += vuBuf[i] * vuBuf[i];
            rms = Mathf.Sqrt(rms / vuBuf.Length);
        }
        for (int i = 0; i < vuBars.Length - 1; i++) vuBars[i] = vuBars[i + 1];
        vuBars[vuBars.Length - 1] = Mathf.Clamp01(rms * 6f);
    }

    // Separa el subtítulo en trozos: cada letra es uno, y cada [TECLA] es uno solo (resaltado)
    void BuildSubtitle(string s)
    {
        subSegs.Clear(); subPlain.Clear(); subLen = 0;
        int i = 0;
        while (i < s.Length)
        {
            if (s[i] == '[')
            {
                int j = s.IndexOf(']', i);
                if (j > i)
                {
                    string tok = s.Substring(i + 1, j - i - 1);
                    subSegs.Add("<color=#e8b34d><b>[" + tok + "]</b></color>");
                    subPlain.Add("[" + tok + "]");
                    subLen += tok.Length + 2;
                    i = j + 1;
                    continue;
                }
            }
            string ch = s[i].ToString();
            subSegs.Add(ch);
            subPlain.Add(ch);
            subLen++;
            i++;
        }
    }

    // Texto con efecto máquina de escribir; lo que falta se dibuja transparente para que no salte el renglón
    string SubtitleText(int visible)
    {
        var sb = new System.Text.StringBuilder();
        int count = 0, k = 0;
        for (; k < subSegs.Count && count < visible; k++) { sb.Append(subSegs[k]); count += subPlain[k].Length; }
        if (k < subSegs.Count)
        {
            sb.Append("<color=#00000000>");
            for (; k < subSegs.Count; k++) sb.Append(subPlain[k]);
            sb.Append("</color>");
        }
        return sb.ToString();
    }

    static string Mmss(float seconds)
    {
        int t = Mathf.Max(0, Mathf.FloorToInt(seconds));
        return (t / 60).ToString("00") + ":" + (t % 60).ToString("00");
    }

    void DrawCall(float W, float H)
    {
        HudInit();
        if (hSub == null)
        {
            hSub = new GUIStyle { font = hudBodyFont, fontSize = 22, normal = { textColor = Color.white }, wordWrap = true, richText = true };
            hCallName = new GUIStyle(hClock) { alignment = TextAnchor.UpperCenter, fontSize = 30 };
        }
        if (texCircle == null) texCircle = CircleTex();
        GUI.DrawTexture(new Rect(0, 0, W, H), texShade);

        float cx = W / 2f;
        bool ringing = callStep == CallStep.Ringing;
        Rect card = new Rect(cx - 200f, 96f, 400f, 250f);
        GUI.Box(card, GUIContent.none, ringing ? hPanelHot : hPanel);

        // Avatar con ondas mientras suena
        Vector2 av = new Vector2(cx, card.y + 66f);
        Color old = GUI.color;
        if (ringing)
            for (int k = 0; k < 3; k++)
            {
                float ph = (Time.time * 0.8f + k / 3f) % 1f;
                float sz = 68f + ph * 80f;
                GUI.color = new Color(cAccent.r, cAccent.g, cAccent.b, (1f - ph) * 0.55f);
                GUI.DrawTexture(new Rect(av.x - sz / 2f, av.y - sz / 2f, sz, sz), rRing);
            }
        float shake = ringing && (Time.time % 1f) < 0.55f ? Mathf.Sin(Time.time * 60f) * 2.5f : 0f;
        GUI.color = new Color(0.10f, 0.12f, 0.16f, 1f);
        GUI.DrawTexture(new Rect(av.x - 34f + shake, av.y - 34f, 68f, 68f), texCircle);
        GUI.color = callStep == CallStep.Ended ? cMuted : cAccent;
        GUI.DrawTexture(new Rect(av.x - 34f + shake, av.y - 34f, 68f, 68f), rRing);
        GUI.color = old;
        DrawIcon(new Rect(av.x - 18f + shake, av.y - 18f, 36f, 36f), "reloj", callStep == CallStep.Ended ? cMuted : cAccent);

        // Estado, nombre y número
        string status;
        Color sc;
        if (ringing) { status = "LLAMADA ENTRANTE"; sc = (Time.time % 1f) < 0.6f ? cAccent : cMuted; }
        else if (callStep == CallStep.Talking) { status = "EN LLAMADA · " + Mmss(Time.time - callStart); sc = cOk; }
        else { status = "LLAMADA FINALIZADA" + (callLength > 0f ? " · " + Mmss(callLength) : ""); sc = cAlert; }
        hTiny.alignment = TextAnchor.UpperCenter;
        hTiny.normal.textColor = sc;
        GUI.Label(new Rect(card.x, card.y + 112f, card.width, 16f), status, hTiny);
        GUI.Label(new Rect(card.x, card.y + 128f, card.width, 40f), callerName, hCallName);
        hTiny.normal.textColor = cMuted;
        GUI.Label(new Rect(card.x, card.y + 166f, card.width, 16f), "Número desconocido · " + FormatClock(startMinutes) + " A.M.", hTiny);
        hTiny.alignment = TextAnchor.UpperLeft;

        // Onda de voz (o tres puntos mientras suena)
        float baseY = card.y + 216f;
        if (ringing)
        {
            for (int k = 0; k < 3; k++)
            {
                float a = 0.35f + 0.65f * Mathf.Clamp01(Mathf.Sin(Time.time * 5f - k * 0.9f));
                GUI.color = new Color(cFg.r, cFg.g, cFg.b, a);
                GUI.DrawTexture(new Rect(cx - 22f + k * 18f, baseY - 4f, 8f, 8f), texCircle);
            }
        }
        else
        {
            float bw = 6f, gap = 4f, total = vuBars.Length * (bw + gap) - gap;
            for (int k = 0; k < vuBars.Length; k++)
            {
                float h = 3f + vuBars[k] * 34f;
                GUI.color = new Color(cAccent.r, cAccent.g, cAccent.b, 0.35f + 0.65f * vuBars[k]);
                GUI.DrawTexture(new Rect(cx - total / 2f + k * (bw + gap), baseY - h / 2f, bw, h), rBar);
            }
        }
        GUI.color = old;

        // Subtítulos
        if (callStep == CallStep.Talking && callLine >= 0 && callLine < introLines.Length)
        {
            float sw = Mathf.Min(880f, W - 80f);
            string full = string.Concat(subPlain.ToArray());
            float th = hSub.CalcHeight(new GUIContent(full), sw - 48f);
            Rect sr = new Rect(cx - sw / 2f, H - 128f - th - 44f, sw, th + 50f);
            GUI.Box(sr, GUIContent.none, hPanel);
            hTiny.normal.textColor = cAccent;
            GUI.Label(new Rect(sr.x + 24f, sr.y + 12f, 200f, 16f), callerName, hTiny);
            hTinyRight.normal.textColor = cMuted;
            GUI.Label(new Rect(sr.xMax - 124f, sr.y + 12f, 100f, 16f), (callLine + 1) + " / " + introLines.Length, hTinyRight);
            hTiny.normal.textColor = cMuted;
            int vis = Mathf.CeilToInt(subLen * Mathf.Clamp01(lineT / Mathf.Max(0.3f, lineLen * 0.85f)));
            GUI.Label(new Rect(sr.x + 24f, sr.y + 32f, sw - 48f, th + 4f), SubtitleText(vis), hSub);
            // barra de progreso de la frase
            Bar(new Rect(sr.x + 24f, sr.yMax - 8f, sw - 48f, 2f), Mathf.Clamp01(lineT / Mathf.Max(0.1f, lineLen)), cAccent);
        }

        // Teclas
        if (callStep != CallStep.Ended)
        {
            KeyHint(cx - 150f, H - 76f, ringing ? "E · Contestar" : "E · Siguiente");
            KeyHint(cx + 150f, H - 76f, ringing ? "Enter · No contestar" : "Enter · Saltar llamada");
        }
    }

    // =====================================================================================
    // ARRESTO EN PRIMERA PERSONA: la policía abre la puerta de golpe, un policía entra con la
    // linterna, grita, te patea y caes al piso. Después, la ficha de detención (CAPTURADO).
    // =====================================================================================
    [Header("Escena de arresto (la arma el constructor)")]
    public Transform police;
    public Light policeLight;
    [Tooltip("Animación del policía: 0..walkLen = ciclo de caminata (se repite).")]
    public float policeWalkLen = 1.0f;
    [Tooltip("Segundo de la animación donde empieza la guardia (de ahí sigue la patada).")]
    public float policeStance = 1.0333f;
    [Tooltip("Segundo de la animación en que la patada pega.")]
    public float policeImpact = 1.7f;

    AudioClip shoutClip, radioClip, hitClip, fallClip, ringingClip;
    const float CopWalkStart = 0.6f;     // empieza a caminar cuando la puerta ya se abrió
    const float CopDoorOpen = 0.25f;     // la puerta se abre de golpe
    const float CopSpeed = 1.3f;         // metros por segundo (aprox., acorde a los pasos)
    const float CopStop = 1.15f;         // distancia a la que se para para patear
    float tImpact, tArrive, arrestRain = -1f, copSpeed, copPathLen;
    bool impactDone, fallDone, radioDone, arrestSkipped, copDoorDone;
    Vector3 camStartPos, copDir, copPos0, feetPos;
    Vector3[] copPath;
    ExitDoor copExit;
    Door copDoor;
    Vector3 copInward;
    Transform copArmature;
    Vector3 copArmPos, copArmScale, copBaseScale;
    Quaternion copArmRot;
    bool copBaseSaved;
    Quaternion camStartRot, camAim;
    Transform copHead, copLens;
    AnimationClip copClip;
    GameObject copAnimRoot;
    Texture2D texVignette;

    static Transform FindDeep(Transform t, string n)
    {
        if (t.name == n) return t;
        foreach (Transform c in t)
        {
            Transform r = FindDeep(c, n);
            if (r) return r;
        }
        return null;
    }

    void HidePolice()
    {
        if (police) police.gameObject.SetActive(false);
        if (policeLight) policeLight.intensity = 0f;
    }

    // Cuánto espacio libre hay desde el jugador hacia una dirección (para que el policía no aparezca en una pared)
    float FreeDistance(Vector3 from, Vector3 dir, float max)
    {
        RaycastHit hit;
        float best = max;
        foreach (float h in new[] { 0.4f, 1.0f, 1.5f })
            if (Physics.Raycast(from + Vector3.up * h, dir, out hit, max + 0.4f, ~0, QueryTriggerInteraction.Ignore))
                best = Mathf.Min(best, hit.distance - 0.4f);
        return best;
    }

    // ¿Se ve de a hacia b? (ignora al jugador, cuerpos, objetos sueltos y puertas)
    bool LineClear(Vector3 a, Vector3 b)
    {
        Vector3 d = b - a;
        float len = d.magnitude;
        if (len < 0.01f) return true;
        foreach (RaycastHit h in Physics.RaycastAll(a, d / len, len, ~0, QueryTriggerInteraction.Ignore))
        {
            Collider c = h.collider;
            if (c.GetComponentInParent<PlayerController>() || c.GetComponentInParent<Body>() || c.GetComponentInParent<Messy>()
                || c.GetComponentInParent<Evidence>() || c.GetComponentInParent<Door>() || c.GetComponentInParent<ExitDoor>()) continue;
            if (police && c.transform.IsChildOf(police)) continue;
            return false;
        }
        return true;
    }

    static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

    // Busca por dónde entra la policía: la puerta de salida si se ve, si no la puerta más cercana que se vea
    bool ChooseDoor(Vector3 eye)
    {
        copExit = null; copDoor = null;
        float best = float.MaxValue;
        bool bestIsExit = false;
        Vector3 bestCenter = Vector3.zero, bestIn = Vector3.zero;
#if UNITY_2023_1_OR_NEWER
        ExitDoor[] exits = FindObjectsByType<ExitDoor>(FindObjectsSortMode.None);
#else
        ExitDoor[] exits = FindObjectsOfType<ExitDoor>();
#endif
        var cands = new List<KeyValuePair<Component, bool>>();
        foreach (ExitDoor e in exits) if (e.policeEntry) cands.Add(new KeyValuePair<Component, bool>(e, true));
        if (doors != null) foreach (Door d in doors) if (d) cands.Add(new KeyValuePair<Component, bool>(d, false));
        foreach (var kv in cands)
        {
            bool isExit = kv.Value;
            Vector3 center = isExit ? ((ExitDoor)kv.Key).Center : ((Door)kv.Key).DoorwayCenter;
            Vector3 along = isExit ? ((ExitDoor)kv.Key).Along : ((Door)kv.Key).Along;
            center.y = feetPos.y;
            Vector3 n = Vector3.Cross(Vector3.up, along).normalized;
            Vector3 inward = n * Mathf.Sign(Vector3.Dot(feetPos - center, n));
            Vector3 inside = center + inward * 0.35f;
            float dist = Flat(inside - feetPos).magnitude;
            if (dist < 0.9f || dist > 10f) continue;
            if (!LineClear(inside + Vector3.up * 1.5f, eye)) continue;
            if (!LineClear(inside + Vector3.up * 1.0f, feetPos + Vector3.up * 1.0f)) continue;
            // la salida tiene prioridad: la policía viene de afuera
            if ((isExit && !bestIsExit) || (isExit == bestIsExit && dist < best))
            {
                best = dist; bestIsExit = isExit; bestCenter = center; bestIn = inward;
                copExit = isExit ? (ExitDoor)kv.Key : null;
                copDoor = isExit ? null : (Door)kv.Key;
            }
        }
        if (copExit == null && copDoor == null) return false;
        copInward = bestIn;
        Vector3 inside2 = bestCenter + bestIn * 0.35f;
        Vector3 toCop = Flat(inside2 - feetPos);
        float d2 = toCop.magnitude;
        Vector3 dir = toCop / Mathf.Max(0.001f, d2);
        Vector3 stop = d2 > CopStop + 0.1f ? feetPos + dir * CopStop : inside2;
        copPath = new[] { bestCenter - bestIn * 0.7f, bestCenter, stop };
        return true;
    }

    void StartArrest()
    {
        Open(Phase.Arrest);
        arrestT = 0f;
        impactDone = fallDone = radioDone = arrestSkipped = copDoorDone = false;
        Play(arrestClip, Sfx.Vol("arresto", 1f));
        if (siren) siren.volume = 0.35f * Mathf.Min(sirenK, 1.6f);
        if (rain) arrestRain = rain.volume;
        tArrive = CopWalkStart + 1f;
        tImpact = tArrive + (policeImpact - policeStance);

        PlayerController pc = PlayerController.I;
        if (pc == null || pc.cam == null) return;
        camStartPos = pc.cam.position;
        camStartRot = pc.cam.rotation;
        Vector3 fwd = pc.transform.forward; fwd.y = 0f; fwd.Normalize();
        Vector3 rightV = Vector3.Cross(Vector3.up, fwd);
        feetPos = pc.transform.position;
        RaycastHit hit;
        if (Physics.Raycast(camStartPos, Vector3.down, out hit, 3f, ~0, QueryTriggerInteraction.Ignore)) feetPos = hit.point;
        else feetPos.y = camStartPos.y - 1.62f;

        // 1) Entra por una puerta que se vea (la de salida primero)
        if (!ChooseDoor(camStartPos))
        {
            // 2) Si no hay ninguna a la vista, aparece por detrás (o por donde haya lugar)
            Vector3[] dirs = { -fwd, rightV, -rightV, fwd };
            float bestD = -1f;
            Vector3 dirB = -fwd;
            foreach (Vector3 d in dirs)
            {
                float free = FreeDistance(feetPos, d, 2.6f);
                if (free >= 1.8f) { dirB = d; bestD = free; break; }
                if (free > bestD) { bestD = free; dirB = d; }
            }
            float far = Mathf.Clamp(bestD, 0.8f, 2.6f);
            copPath = new[] { feetPos + dirB * far, feetPos + dirB * Mathf.Min(far, CopStop) };
        }
        for (int k = 0; k < copPath.Length; k++) copPath[k].y = feetPos.y;

        // Largo del camino y velocidad: llega justo al final de un ciclo de pasos
        copPathLen = 0f;
        for (int k = 1; k < copPath.Length; k++) copPathLen += Vector3.Distance(copPath[k - 1], copPath[k]);
        int cycles = copPathLen < 0.05f ? 0 : Mathf.Max(1, Mathf.RoundToInt(copPathLen / (CopSpeed * policeWalkLen)));
        float walkDur = cycles * policeWalkLen;
        copSpeed = walkDur > 0f ? copPathLen / walkDur : 0f;
        tArrive = CopWalkStart + Mathf.Max(walkDur, 0.9f);      // mínimo: que alcance a gritar
        tImpact = tArrive + (policeImpact - policeStance);
        copPos0 = copPath[copPath.Length - 1];
        copDir = Flat(copPos0 - feetPos);
        if (copDir.sqrMagnitude < 0.0001f) copDir = -fwd;
        copDir.Normalize();

        copHead = copLens = null;
        copClip = null;
        if (police)
        {
            police.gameObject.SetActive(true);
            Vector3 first = Flat(copPath[Mathf.Min(1, copPath.Length - 1)] - copPath[0]);
            if (first.sqrMagnitude < 0.0001f) first = -copDir;
            police.SetPositionAndRotation(copPath[0], Quaternion.LookRotation(first.normalized));
            copHead = FindDeep(police, "mixamorig:Head");
            copLens = FindDeep(police, "Lente");
            copArmature = FindDeep(police, "Armature");
            foreach (SkinnedMeshRenderer smr in police.GetComponentsInChildren<SkinnedMeshRenderer>(true)) smr.updateWhenOffscreen = true;
            if (!copBaseSaved)
            {
                copBaseSaved = true;
                copBaseScale = police.localScale;
                if (copArmature) { copArmPos = copArmature.localPosition; copArmRot = copArmature.localRotation; copArmScale = copArmature.localScale; }
            }
            police.localScale = copBaseScale;
            Animation an = police.GetComponentInChildren<Animation>(true);
            if (an)
            {
                an.playAutomatically = false;
                an.Stop();
                an.enabled = false;
                copAnimRoot = an.gameObject;
                copClip = an.clip;
                if (copClip == null) foreach (AnimationState st in an) { copClip = st.clip; break; }
            }
            SampleCop(0f);
            // Seguro contra escalas raras del FBX: la cabeza tiene que quedar a ~1,5 m del piso
            if (copHead)
            {
                float h = copHead.position.y - police.position.y;
                if (h > 0.05f && (h < 1.2f || h > 1.9f)) police.localScale = copBaseScale * (1.52f / h);
            }
        }
    }

    // Pone al policía en el cuadro "time" de su animación sin tocar la escala ni el giro de la armadura
    void SampleCop(float time)
    {
        if (!copClip || !copAnimRoot) return;
        copClip.SampleAnimation(copAnimRoot, Mathf.Clamp(time, 0f, copClip.length));
        if (copArmature) { copArmature.localPosition = copArmPos; copArmature.localRotation = copArmRot; copArmature.localScale = copArmScale; }
    }

    // Punto del camino a "s" metros del inicio
    Vector3 CopPathPoint(float s, out Vector3 dir)
    {
        dir = Vector3.zero;
        for (int k = 1; k < copPath.Length; k++)
        {
            Vector3 a = copPath[k - 1], b = copPath[k];
            float len = Vector3.Distance(a, b);
            if (len > 0.0001f) dir = (b - a) / len;
            if (s <= len || k == copPath.Length - 1) return Vector3.Lerp(a, b, len > 0.0001f ? Mathf.Clamp01(s / len) : 1f);
            s -= len;
        }
        return copPath[copPath.Length - 1];
    }

    Vector3 CopHeadPos()
    {
        if (copHead) return copHead.position + Vector3.up * 0.06f;
        Vector3 p = police ? police.position : copPos0;
        return p + Vector3.up * 1.62f;
    }

    static float Ease(float u) { u = Mathf.Clamp01(u); return u * u * (3f - 2f * u); }

    void UpdateArrest()
    {
        float dt = Time.deltaTime;
        arrestT += dt;
        float t = arrestT;

        // Sirena: rojo y azul por la ventana
        bool red = Mathf.Sin(Time.time * 14f) > 0f;
        if (sirenLight)
        {
            sirenLight.color = red ? new Color(1f, 0.15f, 0.15f) : new Color(0.15f, 0.35f, 1f);
            sirenLight.intensity = impactDone ? 2.2f : 4f;
        }

        if (t > 0.8f && (GameInput.Down(KeyCode.Return) || GameInput.Down(KeyCode.KeypadEnter) || GameInput.Down(KeyCode.Escape)
                         || GameInput.Down(KeyCode.Space) || GameInput.MouseDown()))
        {
            arrestSkipped = true;
            EndArrest();
            return;
        }

        // La puerta se abre de golpe
        if (!copDoorDone && t >= CopDoorOpen)
        {
            copDoorDone = true;
            if (copExit) copExit.Burst(copInward);
            if (copDoor) copDoor.OpenFrom(copPath[0]);
        }
        // Policía: entra caminando por la puerta, se para frente a Tomás y patea
        if (police && police.gameObject.activeSelf && copPath != null)
        {
            Vector3 face;
            if (t < tArrive && copSpeed > 0f)
            {
                float wt = Mathf.Max(0f, t - CopWalkStart);
                Vector3 mdir;
                police.position = CopPathPoint(wt * copSpeed, out mdir);
                face = mdir.sqrMagnitude > 0.001f ? mdir : Flat(feetPos - police.position);
                SampleCop(policeWalkLen > 0f ? wt % policeWalkLen : 0f);
            }
            else
            {
                police.position = copPos0;
                face = Flat(feetPos - copPos0);
                SampleCop(t < tArrive ? policeStance : policeStance + (t - tArrive));
            }
            face.y = 0f;
            if (face.sqrMagnitude > 0.0001f)
                police.rotation = Quaternion.Slerp(police.rotation, Quaternion.LookRotation(face.normalized), 1f - Mathf.Exp(-10f * dt));
        }
        if (t >= 0.45f && t - dt < 0.45f) Play(shoutClip, 1f);
        if (t >= tImpact - 0.28f && t - dt < tImpact - 0.28f) Play(hitClip, Sfx.Vol("golpe", 1f));

        // Linterna del policía: sale de la lente y apunta a la cara de Tomás
        PlayerController pc = PlayerController.I;
        Transform cam = pc ? pc.cam : null;
        if (policeLight && police && police.gameObject.activeSelf)
        {
            Vector3 lp = copLens ? copLens.position : police.position + Vector3.up * 1.5f + police.forward * 0.6f;
            policeLight.transform.position = lp;
            Vector3 target = cam ? cam.position : camStartPos;
            if (lp != target) policeLight.transform.rotation = Quaternion.LookRotation(target - lp);
            policeLight.intensity = Mathf.Lerp(0f, 4f, Ease((t - 0.25f) / 0.4f));
        }

        if (!impactDone && t >= tImpact)
        {
            impactDone = true;
            if (pc) pc.Knocked(-copDir);
            Play(ringingClip, 0.9f);
            if (rain && arrestRain >= 0f) rain.volume = arrestRain * 0.3f;
            if (siren) siren.volume *= 0.35f;
        }
        if (!fallDone && t >= tImpact + 0.55f) { fallDone = true; Play(fallClip, 0.9f); }
        if (!radioDone && t >= tImpact + 1.25f) { radioDone = true; Play(radioClip, 0.8f); }

        if (cam)
        {
            Vector3 head = CopHeadPos();
            Vector3 pos = camStartPos;
            Quaternion rot;
            if (t < tImpact)
            {
                // girar hacia la linterna y mirarlo a la cara
                Quaternion aim = Quaternion.LookRotation(head - camStartPos);
                rot = Quaternion.Slerp(camStartRot, aim, Ease((t - 0.3f) / 0.7f));
                float flinch = Ease((t - (tImpact - 0.15f)) / 0.15f);
                pos += (camStartPos - head).normalized * 0.05f * flinch;
                camAim = rot;
            }
            else
            {
                float k = t - tImpact;
                // caída al piso, lejos del policía, de costado
                float u = Mathf.Clamp01(k / 0.55f);
                float drop = u * u;
                float bounce = k > 0.55f ? Mathf.Sin(Mathf.Clamp01((k - 0.55f) / 0.25f) * Mathf.PI) * 0.04f : 0f;
                Vector3 floorEye = feetPos + Vector3.up * 0.22f - copDir * 0.3f;
                pos = Vector3.Lerp(camStartPos, floorEye, drop) + Vector3.up * bounce;
                Quaternion lookUp = Quaternion.LookRotation(head - pos) * Quaternion.Euler(0f, 0f, 28f);
                Quaternion hitTurn = camAim * Quaternion.Euler(6f, 22f, -14f);
                rot = k < 0.12f ? Quaternion.Slerp(camAim, hitTurn, k / 0.12f) : Quaternion.Slerp(hitTurn, lookUp, Ease((k - 0.12f) / 0.6f));
                // temblor que se apaga
                float sh = Mathf.Exp(-k * 5f) * 7f;
                rot *= Quaternion.Euler(Mathf.Sin(t * 47f) * sh, Mathf.Sin(t * 39f + 1f) * sh, Mathf.Sin(t * 31f + 2f) * sh * 0.6f);
                // respiración en el piso
                rot *= Quaternion.Euler(Mathf.Sin(t * 1.6f) * 1.2f, 0f, 0f);
            }
            cam.SetPositionAndRotation(pos, rot);
        }

        if (t >= tImpact + 3.7f) EndArrest();
    }

    void EndArrest()
    {
        if (sirenLight) sirenLight.intensity = 0f;
        if (siren) siren.volume = 0f;
        if (policeLight) policeLight.intensity = 0f;
        if (rain && arrestRain >= 0f) rain.volume = arrestRain;
        if (arrestSkipped && sfx) sfx.Stop();
        Open(Phase.End);
    }

    static Texture2D VignetteTex()
    {
        const int N = 128;
        var t = new Texture2D(N, N) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f;
                float d = Mathf.Sqrt(dx * dx + dy * dy) / 1.41f;
                t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01((d - 0.25f) / 0.75f) * Mathf.Clamp01((d - 0.25f) / 0.75f)));
            }
        t.Apply();
        return t;
    }

    void DrawArrest(float W, float H)
    {
        HudInit();
        if (texVignette == null) texVignette = VignetteTex();
        float t = arrestT;
        Rect full = new Rect(0, 0, W, H);
        Color old = GUI.color;

        // luces de la sirena sobre la imagen
        bool red = Mathf.Sin(Time.time * 14f) > 0f;
        float wash = impactDone ? 0.08f : 0.16f;
        GUI.color = red ? new Color(0.9f, 0.1f, 0.1f, wash) : new Color(0.1f, 0.3f, 1f, wash);
        GUI.DrawTexture(full, Texture2D.whiteTexture);

        // la linterna encandila cuando mira de frente
        PlayerController pc = PlayerController.I;
        if (pc && pc.cam && policeLight && policeLight.intensity > 0.1f)
        {
            Vector3 to = (policeLight.transform.position - pc.cam.position).normalized;
            float g = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(pc.cam.forward, to)), 10f) * Mathf.Clamp01(policeLight.intensity / 4f);
            if (g > 0.01f && !LineClear(pc.cam.position, policeLight.transform.position)) g = 0f;
            GUI.color = new Color(1f, 0.97f, 0.9f, g * 0.45f);
            GUI.DrawTexture(full, Texture2D.whiteTexture);
        }

        if (impactDone)
        {
            float k = t - tImpact;
            // destello del golpe
            GUI.color = new Color(1f, 1f, 1f, Mathf.Clamp01(1f - k / 0.12f) * 0.9f);
            GUI.DrawTexture(full, Texture2D.whiteTexture);
            GUI.color = new Color(0.55f, 0f, 0f, Mathf.Clamp01(1f - k / 0.8f) * 0.55f);
            GUI.DrawTexture(full, Texture2D.whiteTexture);
            // viñeta roja que late
            float beat = 0.55f + 0.25f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin((k - 0.35f) * Mathf.PI / 0.95f * 2f)), 6f);
            GUI.color = new Color(0.25f, 0f, 0f, Mathf.Clamp01(k / 0.3f) * beat);
            GUI.DrawTexture(new Rect(-W * 0.1f, -H * 0.1f, W * 1.2f, H * 1.2f), texVignette);
            GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(k / 1.5f) * 0.55f);
            GUI.DrawTexture(full, texVignette);

            // párpados: parpadea una vez y después se cierra
            float lid = 0f;
            if (k > 1.6f && k < 2.25f) lid = Mathf.Sin((k - 1.6f) / 0.65f * Mathf.PI) * 0.75f;
            if (k >= 2.5f) lid = Ease((k - 2.5f) / 0.8f);
            if (lid > 0f)
            {
                float lh = H * 0.5f * lid;
                GUI.color = Color.black;
                GUI.DrawTexture(new Rect(0, 0, W, lh), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(0, H - lh, W, lh), Texture2D.whiteTexture);
                GUI.color = new Color(0f, 0f, 0f, 0.6f);
                GUI.DrawTexture(new Rect(0, lh, W, 40f * lid), texShade);
                GUI.DrawTexture(new Rect(0, H - lh - 40f * lid, W, 40f * lid), texShade);
            }
        }
        GUI.color = old;

        // Subtítulos
        string who = null, line = null;
        if (t > 0.45f && t < tImpact - 0.15f) { who = "POLICÍA"; line = "¡Alto! ¡Policía! ¡Manos donde pueda verlas!"; }
        else if (impactDone && t > tImpact + 1.25f && t < tImpact + 3.0f) { who = "RADIO DEL POLICÍA"; line = "Central, sospechoso reducido. Mándenme una unidad."; }
        if (line != null)
        {
            if (hSub == null) hSub = new GUIStyle { font = hudBodyFont, fontSize = 22, normal = { textColor = Color.white }, wordWrap = true, richText = true };
            float sw = Mathf.Min(760f, W - 80f);
            Rect sr = new Rect(W / 2f - sw / 2f, H - 150f, sw, 78f);
            GUI.Box(sr, GUIContent.none, hPanel);
            hTiny.normal.textColor = cAlert;
            GUI.Label(new Rect(sr.x + 22f, sr.y + 12f, 300f, 16f), who, hTiny);
            hTiny.normal.textColor = cMuted;
            GUI.Label(new Rect(sr.x + 22f, sr.y + 32f, sw - 44f, 40f), line, hSub);
        }
        if (t > 0.8f)
        {
            hTinyRight.normal.textColor = new Color(1f, 1f, 1f, 0.45f);
            GUI.Label(new Rect(W - 220f, H - 30f, 200f, 16f), "ENTER · SALTAR", hTinyRight);
            hTinyRight.normal.textColor = cMuted;
        }
    }

    // ---------- Pantalla de CAPTURADO: foto de ficha + ficha de detención ----------
    GUIStyle cInkLabelValue;
    GUIStyle cInkStyle, cInkSmall, cInkLabel, cInkTitle, cBtn, cBtnGhost, cPlate, cPlateBig;
    Texture2D texPhoto, texPrint, rPaperCard, rBtnFill, rBtnGhost;

    void CapturedInit()
    {
        if (cInkStyle != null) return;
        HudInit();
        texPhoto = Resources.Load<Texture2D>("HUD/ficha_foto");
        texPrint = Resources.Load<Texture2D>("HUD/huella");
        rPaperCard = Rounded(32, 6, cPaper, new Color(0f, 0f, 0f, 0.25f));
        rBtnFill = Rounded(32, 8, cAccent, new Color(1f, 1f, 1f, 0.3f));
        rBtnGhost = Rounded(32, 8, new Color(0.06f, 0.07f, 0.09f, 0.95f), new Color(1f, 1f, 1f, 0.18f));
        Font title = hudTitleFont, ui = hudUiFont ? hudUiFont : hudBodyFont, body = hudBodyFont;
        Color label = new Color(0.45f, 0.40f, 0.33f);
        cInkStyle = new GUIStyle { font = body, fontSize = 15, normal = { textColor = cInk }, wordWrap = true, richText = true };
        cInkSmall = new GUIStyle(cInkStyle) { fontSize = 13 };
        cInkLabel = new GUIStyle { font = ui, fontSize = 11, normal = { textColor = label }, richText = true };
        cInkTitle = new GUIStyle { font = title, fontSize = 24, normal = { textColor = cInk }, richText = true };
        RectOffset b = new RectOffset(9, 9, 9, 9);
        cBtn = new GUIStyle { font = ui, fontSize = 18, alignment = TextAnchor.MiddleCenter, border = b,
            normal = { background = rBtnFill, textColor = cInk }, hover = { background = Rounded(32, 8, Color.Lerp(cAccent, Color.white, 0.25f), new Color(1f, 1f, 1f, 0.4f)), textColor = cInk },
            active = { background = rBtnFill, textColor = cInk } };
        cBtnGhost = new GUIStyle(cBtn) { normal = { background = rBtnGhost, textColor = cFg }, hover = { background = Rounded(32, 8, new Color(0.12f, 0.13f, 0.16f, 0.95f), new Color(1f, 1f, 1f, 0.3f)), textColor = Color.white },
            active = { background = rBtnGhost, textColor = cFg } };
        cPlate = new GUIStyle { font = ui, fontSize = 13, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.92f, 0.92f, 0.9f) } };
        cPlateBig = new GUIStyle(cPlate) { font = title, fontSize = 26 };
    }

    void DrawCaptured(float W, float H)
    {
        CapturedInit();
        if (texCircle == null) texCircle = CircleTex();
        Color old = GUI.color;
        GUI.color = new Color(0.025f, 0.03f, 0.045f, 1f);
        GUI.DrawTexture(new Rect(0, 0, W, H), Texture2D.whiteTexture);
        // reflejo de la sirena en la pared de la comisaría
        float s = Mathf.Sin(Time.time * 2.2f) * 0.5f + 0.5f;
        GUI.color = new Color(0.9f, 0.12f, 0.12f, 0.10f * s);
        GUI.DrawTexture(new Rect(-W * 0.3f, -H * 0.6f, W * 0.9f, H * 1.1f), texCircle);
        GUI.color = new Color(0.12f, 0.3f, 1f, 0.10f * (1f - s));
        GUI.DrawTexture(new Rect(W * 0.4f, -H * 0.6f, W * 0.9f, H * 1.1f), texCircle);
        GUI.color = old;

        // ---- Foto de la ficha (inclinada, con marco de papel) ----
        float pw = Mathf.Clamp(W * 0.30f, 260f, 380f), ph = pw * 740f / 600f;
        float cardW = Mathf.Min(580f, W - pw - 120f);
        float totalW = pw + 48f + cardW;
        float x0 = Mathf.Max(24f, (W - totalW) / 2f);
        Rect frame = new Rect(x0, 46f, pw + 24f, ph + 70f);
        Matrix4x4 m = GUI.matrix;
        Vector2 piv = frame.center;
        GUI.matrix = m * Matrix4x4.TRS(new Vector3(piv.x, piv.y, 0f), Quaternion.Euler(0f, 0f, -2.5f), Vector3.one) * Matrix4x4.TRS(new Vector3(-piv.x, -piv.y, 0f), Quaternion.identity, Vector3.one);
        GUI.color = new Color(0f, 0f, 0f, 0.45f);
        GUI.DrawTexture(new Rect(frame.x + 8, frame.y + 10, frame.width, frame.height), texShade);
        GUI.color = new Color(0.95f, 0.93f, 0.88f);
        GUI.DrawTexture(frame, Texture2D.whiteTexture);
        GUI.color = old;
        Rect photo = new Rect(frame.x + 12f, frame.y + 12f, pw, ph);
        if (texPhoto) GUI.DrawTexture(photo, texPhoto);
        else { GUI.color = new Color(0.7f, 0.72f, 0.75f); GUI.DrawTexture(photo, Texture2D.whiteTexture); GUI.color = old; }
        // texto del cartel (dentro del recuadro negro de la foto)
        Rect plate = new Rect(photo.x + photo.width * 0.22f, photo.y + photo.height * 0.443f, photo.width * 0.55f, photo.height * 0.2f);
        float pf = pw / 380f;
        cPlate.fontSize = Mathf.RoundToInt(12 * pf); cPlateBig.fontSize = Mathf.RoundToInt(25 * pf);
        GUI.Label(new Rect(plate.x, plate.y + plate.height * 0.08f, plate.width, plate.height * 0.25f), "POLICÍA DE PUERTO ALCÁZAR", cPlate);
        GUI.Label(new Rect(plate.x, plate.y + plate.height * 0.32f, plate.width, plate.height * 0.36f), "TOMÁS ARCE", cPlateBig);
        GUI.Label(new Rect(plate.x, plate.y + plate.height * 0.66f, plate.width, plate.height * 0.25f), "Nº 0310-" + levelNumber.ToString("00") + "  ·  " + ArrestClock() + " A.M.", cPlate);
        // pie de foto escrito a mano
        cInkLabel.fontSize = 13; cInkLabel.clipping = TextClipping.Clip;
        GUI.Label(new Rect(frame.x + 14f, photo.yMax + 12f, frame.width - 28f, 20f), "<color=#3a3530>ARCE, T. · " + arrestPlace.ToUpper() + "</color>", cInkLabel);
        cInkLabel.fontSize = 11; cInkLabel.clipping = TextClipping.Overflow;
        // sello CAPTURADO sobre la foto (no se sale del marco)
        Vector2 sp = new Vector2(photo.center.x, photo.y + photo.height * 0.80f);
        GUI.matrix = GUI.matrix * Matrix4x4.TRS(new Vector3(sp.x, sp.y, 0f), Quaternion.Euler(0f, 0f, -9f), Vector3.one) * Matrix4x4.TRS(new Vector3(-sp.x, -sp.y, 0f), Quaternion.identity, Vector3.one);
        float sw = pw * 0.78f, sh = 64f * pf;
        Rect stamp = new Rect(sp.x - sw / 2f, sp.y - sh / 2f, sw, sh);
        GUI.color = new Color(0.78f, 0.08f, 0.06f, 0.88f);
        float bt = 4f * pf;
        GUI.DrawTexture(new Rect(stamp.x, stamp.y, stamp.width, bt), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(stamp.x, stamp.yMax - bt, stamp.width, bt), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(stamp.x, stamp.y, bt, stamp.height), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(stamp.xMax - bt, stamp.y, bt, stamp.height), Texture2D.whiteTexture);
        GUI.color = old;
        int oldStamp = sStamp.fontSize;
        sStamp.fontSize = Mathf.RoundToInt(44 * pf);
        if (hudTitleFont) sStamp.font = hudTitleFont;
        GUI.Label(stamp, "CAPTURADO", sStamp);
        sStamp.fontSize = oldStamp;
        GUI.matrix = m;

        // ---- Ficha de detención ----
        float cx = frame.xMax + 48f;
        float y = 46f;
        hTiny.normal.textColor = cMuted;
        GUI.Label(new Rect(cx, y, cardW, 16f), "FIN DEL TURNO · NIVEL " + levelNumber + " · " + levelTitle.ToUpper(), hTiny);
        y += 18f;
        hClock.normal.textColor = cAlert;
        int oldClock = hClock.fontSize; hClock.fontSize = 40;
        GUI.Label(new Rect(cx, y, cardW, 48f), "CAPTURADO", hClock);
        hClock.fontSize = oldClock; hClock.normal.textColor = cFg;
        y += 54f;

        float pad = 22f, iw = cardW - pad * 2f;
        string story = endStory;
        string[] reasons = arrestReasons.Split('\n');
        float storyH = cInkStyle.CalcHeight(new GUIContent(story), iw);
        float reasonsH = 0f;
        foreach (string r in reasons) reasonsH += cInkStyle.CalcHeight(new GUIContent(r.Replace("•", "").Trim()), iw - 26f) + 4f;
        float cardH = pad + 50f + 1f + 14f + 72f + 10f + 16f + storyH + 14f + 16f + reasonsH + pad + 6f;
        Rect card = new Rect(cx, y, cardW, cardH);
        GUI.color = new Color(0f, 0f, 0f, 0.4f);
        GUI.DrawTexture(new Rect(card.x + 6, card.y + 8, card.width, card.height), texShade);
        GUI.color = old;
        GUI.Box(card, GUIContent.none, new GUIStyle { normal = { background = rPaperCard }, border = new RectOffset(7, 7, 7, 7) });
        float ix = card.x + pad, iy = card.y + pad;
        // encabezado
        GUI.Label(new Rect(ix, iy, iw, 14f), "POLICÍA DE PUERTO ALCÁZAR · DIVISIÓN HOMICIDIOS", cInkLabel);
        GUI.Label(new Rect(ix, iy + 16f, iw, 30f), "Ficha de detención", cInkTitle);
        GUIStyle right = new GUIStyle(cInkLabel) { alignment = TextAnchor.UpperRight, fontSize = 13 };
        GUI.Label(new Rect(ix, iy + 22f, iw, 18f), "<color=#9e2b25>Nº 0310-" + levelNumber.ToString("00") + "</color>", right);
        iy += 50f;
        GUI.color = new Color(cInk.r, cInk.g, cInk.b, 0.35f);
        GUI.DrawTexture(new Rect(ix, iy, iw, 1f), Texture2D.whiteTexture);
        GUI.color = old;
        iy += 14f;
        // datos en dos columnas
        float colW = (iw - 96f) / 2f;
        float wide = iw - 96f;
        Field(ix, iy, colW, "NOMBRE", "Tomás Arce");
        Field(ix + colW + 12f, iy, colW, "HORA", ArrestClock() + " A.M.");
        Field(ix, iy + 24f, wide, "LUGAR", arrestPlace);
        Field(ix, iy + 48f, wide, "CARGOS", "Encubrimiento · Alteración de la escena de un crimen");
        // huellas
        if (texPrint)
        {
            for (int k = 0; k < 2; k++)
            {
                Rect pr = new Rect(card.xMax - pad - 84f + k * 44f, iy - 6f, 38f, 46f);
                GUI.color = new Color(1f, 1f, 1f, 0.06f);
                GUI.DrawTexture(new Rect(pr.x - 3, pr.y - 3, pr.width + 6, pr.height + 6), Texture2D.whiteTexture);
                GUI.color = old;
                GUI.DrawTexture(pr, texPrint, ScaleMode.ScaleToFit);
            }
        }
        iy += 72f + 10f;
        GUI.Label(new Rect(ix, iy, iw, 14f), "INFORME DEL OFICIAL", cInkLabel);
        iy += 16f;
        GUI.Label(new Rect(ix, iy, iw, storyH), story, cInkStyle);
        iy += storyH + 14f;
        GUI.Label(new Rect(ix, iy, iw, 14f), "PRUEBAS EN SU CONTRA", cInkLabel);
        iy += 16f;
        foreach (string r in reasons)
        {
            string txt = r.Replace("•", "").Trim();
            if (txt.Length == 0) continue;
            float rh = cInkStyle.CalcHeight(new GUIContent(txt), iw - 26f);
            GUI.Label(new Rect(ix, iy - 1f, 20f, 20f), "<b><color=#b3261e>×</color></b>", new GUIStyle(cInkStyle) { fontSize = 18 });
            GUI.Label(new Rect(ix + 26f, iy, iw - 26f, rh), txt, cInkStyle);
            iy += rh + 4f;
        }
        y = card.yMax + 14f;

        hTiny.normal.textColor = cMuted;
        GUI.Label(new Rect(cx, y, cardW, 30f), "Para cobrar: sal con al menos el " + Mathf.RoundToInt(requiredClean * 100f) + " % de limpieza y sin dejar cuerpos. Esta noche no hay pago.", new GUIStyle(hTiny) { wordWrap = true, fontSize = 12 });
        y += 34f;
        if (GUI.Button(new Rect(cx, y, 200f, 46f), "REINTENTAR", cBtn)) Restart();
        if (GUI.Button(new Rect(cx + 212f, y, 130f, 46f), "TABLET", cBtnGhost)) OpenTablet(Phase.End);
        if (GUI.Button(new Rect(cx + 354f, y, Mathf.Min(200f, cardW - 354f), 46f), "MENÚ PRINCIPAL", cBtnGhost)) GoToScene(menuScene);
    }

    void Field(float x, float y, float w, string label, string value)
    {
        GUI.Label(new Rect(x, y + 3f, 90f, 14f), label, cInkLabel);
        GUI.Label(new Rect(x + 78f, y, w - 78f, 20f), value, cInkLabelValue ?? (cInkLabelValue = new GUIStyle(cInkSmall) { wordWrap = false, clipping = TextClipping.Clip }));
    }

    string ArrestClock() { return endStamp.Contains("·") ? endStamp.Substring(endStamp.LastIndexOf("·") + 1).Replace("A.M.", "").Trim() : ClockText(); }

    // =====================================================================================
    // NIVEL 3: manchas nuevas en el juego (gotas y huellas), caja fuerte, recomendaciones
    // =====================================================================================
    public bool InsideRoom(Vector3 p)
    {
        if (rooms == null) return false;
        foreach (Room r in rooms) if (r.Contains(p)) return true;
        return false;
    }

    Material BloodMaterial()
    {
        if (dripMat) return dripMat;
        foreach (Stain s in stains)
            if (s && !s.hidden) { Renderer r = s.GetComponent<Renderer>(); if (r) { dripMat = r.sharedMaterial; break; } }
        return dripMat;
    }

    // Huella de suela hecha a mano: textura con suela y taco
    public Material FootprintMaterial()
    {
        if (footMat) return footMat;
        Material baseMat = BloodMaterial();
        var t = new Texture2D(64, 128) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < 128; y++)
            for (int x = 0; x < 64; x++)
            {
                float u = (x + 0.5f) / 64f - 0.5f, v = (y + 0.5f) / 128f;
                float sole = (u * u) / (0.42f * 0.42f * 0.25f) + ((v - 0.66f) * (v - 0.66f)) / (0.3f * 0.3f);
                float heel = (u * u) / (0.34f * 0.34f * 0.25f) + ((v - 0.18f) * (v - 0.18f)) / (0.15f * 0.15f);
                float a = (sole < 1f || heel < 1f) ? 1f : 0f;
                if (a > 0f && Mathf.Repeat(v * 14f, 1f) < 0.22f) a = 0.35f;     // dibujo de la suela
                a *= 0.75f + 0.25f * Mathf.PerlinNoise(x * 0.2f, y * 0.2f);
                t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        t.Apply();
        footMat = baseMat ? new Material(baseMat) : new Material(Shader.Find("Sprites/Default"));
        footMat.mainTexture = t;
        footMat.color = new Color(0.32f, 0.22f, 0.13f, 0.9f);
        return footMat;
    }

    // Crea una mancha nueva (se limpia con el trapeador) y la suma al nivel y a su cuarto
    public Stain SpawnDynamicStain(Vector3 pos, Quaternion rot, float size, Material mat, string name, Vector3 scaleMul)
    {
        RaycastHit hit;
        if (!Physics.Raycast(pos + Vector3.up * 1.0f, Vector3.down, out hit, 2.5f, ~0, QueryTriggerInteraction.Ignore)) return null;
        if (hit.collider.name.StartsWith("Rampa")) return null;              // en la escalera no queda prolija
        if (Vector3.Angle(hit.normal, Vector3.up) > 10f) return null;
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Quad);
        go.name = name;
        Collider mc = go.GetComponent<Collider>();
        if (mc) Destroy(mc);
        go.transform.position = hit.point + Vector3.up * (0.013f + dynamicStains.Count % 5 * 0.0006f);
        go.transform.rotation = rot;
        go.transform.localScale = new Vector3(size * 1.6f * scaleMul.x, size * 1.6f * scaleMul.y, 1f);
        Renderer rend = go.GetComponent<Renderer>();
        rend.sharedMaterial = mat ? mat : BloodMaterial();
        rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var col = go.AddComponent<BoxCollider>();
        col.size = new Vector3(0.9f, 0.9f, 0.05f);
        col.isTrigger = true;
        Stain st = go.AddComponent<Stain>();
        st.size = size;
        dynamicStains.Add(st);
        var list = new List<Stain>(stains); list.Add(st); stains = list.ToArray();
        if (rooms != null && rooms.Length > 0)
        {
            Room r = RoomAt(go.transform.position);
            r.stains.Add(st);
            r.done = false;
        }
        return st;
    }

    public bool SpawnDrip(Vector3 at)
    {
        if (!InsideRoom(at)) return false;          // afuera la lluvia lo lava
        Vector3 jitter = new Vector3(Random.Range(-0.25f, 0.25f), 0f, Random.Range(-0.25f, 0.25f));
        Stain st = SpawnDynamicStain(at + jitter, Quaternion.Euler(90f, Random.Range(0f, 360f), 0f), Random.Range(0.22f, 0.32f), BloodMaterial(), "Gota de sangre", Vector3.one);
        if (st != null && !dripHinted)
        {
            dripHinted = true;
            Toast("¡El cuerpo gotea! Suéltalo (E) y mantén R para envolverlo en una sábana");
        }
        return st != null;
    }

    void ClearDynamicStains()
    {
        if (dynamicStains.Count == 0) return;
        var keep = new List<Stain>();
        foreach (Stain s in stains) if (s && !dynamicStains.Contains(s)) keep.Add(s);
        foreach (Stain s in dynamicStains) if (s) Destroy(s.gameObject);
        dynamicStains.Clear();
        stains = keep.ToArray();
        AssignRooms();
    }

    public void OnBodyPicked(Body b)
    {
        if (bodiesDrip && !b.wrapped && !SaveData.S.bodyBag) Toast("Ojo: sin envolver va a gotear. " + deliverHint);
        else Toast(deliverHint);
    }

    // ---------- Caja fuerte ----------
    public void OpenKeypad(CajaFuerte safe)
    {
        keypadSafe = safe;
        keypadEntry = "";
        keypadShakeT = keypadOkT = 0f;
        Open(Phase.Keypad);
    }

    void DrawKeypad(float W, float H)
    {
        HudInit();
        GUI.DrawTexture(new Rect(0, 0, W, H), texShade);
        float pw = 300f, ph = 430f;
        float shake = keypadShakeT > Time.time ? Mathf.Sin(Time.time * 60f) * 8f : 0f;
        Rect p = new Rect((W - pw) / 2f + shake, (H - ph) / 2f, pw, ph);
        GUI.Box(p, GUIContent.none, hPanelHot);
        hTiny.alignment = TextAnchor.UpperCenter; hTiny.normal.textColor = cMuted;
        GUI.Label(new Rect(p.x, p.y + 16, pw, 16), "CAJA FUERTE · 4 CIFRAS", hTiny);
        // pantalla
        Rect scr = new Rect(p.x + 30, p.y + 40, pw - 60, 64);
        GUI.color = new Color(0.04f, 0.07f, 0.05f, 1f);
        GUI.DrawTexture(scr, Texture2D.whiteTexture);
        GUI.color = Color.white;
        string shown = keypadEntry.PadRight(4, '_');
        bool ok = keypadOkT > 0f;
        var big = new GUIStyle(hClock) { alignment = TextAnchor.MiddleCenter, fontSize = 38, normal = { textColor = ok ? cOk : (keypadShakeT > Time.time ? cAlert : new Color(0.5f, 1f, 0.6f)) } };
        GUI.Label(scr, ok ? "ABIERTA" : shown.Substring(0, 2) + ":" + shown.Substring(2, 2), big);
        // teclas
        string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "←", "0", "OK" };
        var kst = new GUIStyle(hClock) { alignment = TextAnchor.MiddleCenter, fontSize = 24, normal = { background = rPanel, textColor = cFg }, hover = { background = rPanelHot, textColor = Color.white }, border = new RectOffset(9, 9, 9, 9) };
        for (int i = 0; i < 12; i++)
        {
            int r = i / 3, cc = i % 3;
            Rect k = new Rect(p.x + 30 + cc * 82, p.y + 122 + r * 62, 74, 54);
            if (!ok && GUI.Button(k, keys[i], kst)) KeypadPress(keys[i]);
        }
        hTiny.normal.textColor = cMuted;
        GUI.Label(new Rect(p.x, p.yMax - 34, pw, 16), ok ? "Clic para seguir" : "Esc · Salir", hTiny);
        hTiny.alignment = TextAnchor.UpperLeft;
        if (ok && Time.time > keypadOkT + 0.9f) { keypadSafe = null; Resume(); Toast("La caja fuerte se abrió: hay algo adentro"); }
    }

    void KeypadPress(string k)
    {
        PlayBlip();
        if (k == "←") { if (keypadEntry.Length > 0) keypadEntry = keypadEntry.Substring(0, keypadEntry.Length - 1); return; }
        if (k == "OK")
        {
            if (keypadSafe != null && keypadSafe.TryCode(keypadEntry)) { keypadOkT = Time.time; PlayFurniture(true, false); }
            else { keypadShakeT = Time.time + 0.4f; keypadEntry = ""; }
            return;
        }
        if (keypadEntry.Length < 4) keypadEntry += k;
    }

    // ---------- Recomendaciones del Relojero (ficha del trabajo) ----------
    void DrawRecommendations(Rect r)
    {
        HudInit();
        float y = r.y;
        GUI.Box(new Rect(r.x, y, r.width, r.height), GUIContent.none, hPanel);
        float x = r.x + 18f, w = r.width - 36f;
        y += 16f;
        hTiny.normal.textColor = cAccent;
        GUI.Label(new Rect(x, y, w, 16), "LO QUE RECOMIENDA EL RELOJERO", hTiny);
        y += 20f;
        var body = new GUIStyle(hLabel) { wordWrap = true, fontSize = 13, richText = true, normal = { textColor = cMuted } };
        string intro = "Este trabajo es más difícil. Con estas mejoras se puede hacer a tiempo (tablet · Tab).";
        float ih = body.CalcHeight(new GUIContent(intro), w);
        GUI.Label(new Rect(x, y, w, ih), intro, body);
        y += ih + 12f;
        int have = 0;
        foreach (string rec in recommendations)
        {
            string[] q = rec.Split('|');
            if (q.Length < 2) continue;
            bool shop = q[0].StartsWith("S");
            int id;
            if (!int.TryParse(q[0].Substring(2), out id)) continue;
            string name, cost;
            bool owned;
            if (shop)
            {
                if (id < 0 || id >= Shop.Items.Length) continue;
                name = Shop.Items[id].name; owned = Shop.Level(id) > 0;
                cost = owned ? "" : "$" + Shop.Price(id);
            }
            else
            {
                if (id < 0 || id >= Skills.Nodes.Length) continue;
                name = Skills.Nodes[id].name; owned = Skills.Has(id);
                cost = owned ? "" : Skills.Nodes[id].cost + (Skills.Nodes[id].cost == 1 ? " punto" : " puntos");
            }
            if (owned) have++;
            var title = new GUIStyle(hLabel) { fontSize = 14, richText = true, normal = { textColor = owned ? cOk : cFg } };
            GUI.Label(new Rect(x, y, w - 70, 18), (owned ? "✔ " : "• ") + "<b>" + name + "</b>", title);
            hTinyRight.normal.textColor = owned ? cOk : cAccent;
            GUI.Label(new Rect(x + w - 90, y + 2, 90, 16), owned ? "LISTO" : (shop ? "TIENDA " : "HABILIDAD ") + cost, hTinyRight);
            y += 19f;
            float rh = body.CalcHeight(new GUIContent(q[1]), w - 14);
            GUI.Label(new Rect(x + 14, y, w - 14, rh), q[1], body);
            y += rh + 9f;
        }
        y = Mathf.Max(y, r.yMax - 52f);
        var foot = new GUIStyle(hLabel) { fontSize = 13, wordWrap = true, richText = true, normal = { textColor = have >= 3 ? cOk : cAlert } };
        GUI.Label(new Rect(x, y, w, 40), have >= 3 ? "Vas bien preparado." : "Te faltan mejoras: si no te alcanza, repite los niveles 1 y 2 para juntar plata y estrellas.", foot);
        hTinyRight.normal.textColor = cMuted;
    }
}
