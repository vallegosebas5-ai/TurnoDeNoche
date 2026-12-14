using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Menú principal: continuar, partida nueva, niveles, tablet (habilidades y tienda), opciones y salir.
// Se dibuja con IMGUI sobre una calle nocturna en 3D con lluvia, relámpagos y la camioneta de Limpiezas Arce.
public class MainMenu : MonoBehaviour
{
    [Header("Escena de fondo")]
    public Transform cam;
    public Light flickerLight;
    public Light skyLight;            // se enciende con los relámpagos

    [Header("Aspecto")]
    public Font titleFont;            // títulos (serif)
    public Font uiFont;               // botones (condensada)
    public Font bodyFont;             // textos
    public Texture2D[] levelThumbs;   // fotos de los niveles

    enum Page { Main, Levels, Tablet, Options, ConfirmNew }
    Page page = Page.Main;

    struct LevelInfo
    {
        public string title, place, details, scene;
        public LevelInfo(string title, string place, string details, string scene)
        {
            this.title = title; this.place = place; this.details = details; this.scene = scene;
        }
        public bool Available { get { return !string.IsNullOrEmpty(scene); } }
    }

    static readonly LevelInfo[] Levels =
    {
        new LevelInfo("El contador", "Departamento 3B, calle Marina 14", "10 min · 35 manchas · 8 pruebas · 7 objetos · 1 cuerpo", "Nivel1_ElContador"),
        new LevelInfo("La Gaviota", "Restaurante en el muelle 4", "12 min · 34 manchas · 10 pruebas · 8 objetos · 2 cuerpos", "Nivel2_LaGaviota"),
        new LevelInfo("La casa del lago", "Casa del comisario, camino del lago km 9", "11 min · 49 manchas · 12 pruebas · 9 objetos · 3 cuerpos", "Nivel3_LaCasaDelLago"),
        new LevelInfo("Hora cero", "Archivo de la comisaría", "Llega en la versión beta", ""),
    };
    static readonly string[] CallTimes = { "2:47 a. m.", "2:21 a. m.", "1:58 a. m.", "3:06 a. m." };

    Vector3 camBasePos;
    Quaternion camBase;
    string toastMsg = "";
    float toastUntil;
    bool resetArmed;

    // Transiciones
    float fade = 1f;                  // 1 = negro
    string loadingScene;
    float pageT;                      // animación al cambiar de página
    Page lastPage = Page.Main;

    // Relámpagos
    float nextFlash, flash, thunderAt = -1f;
    AudioSource sfx;
    AudioClip hoverClip, clickClip, thunderClip;

    // Botones animados
    readonly Dictionary<string, float> hoverAmt = new Dictionary<string, float>();
    string hotId = "";

    // Lluvia dibujada en pantalla
    const int Drops = 160;
    readonly float[] dropX = new float[Drops], dropY = new float[Drops], dropSpeed = new float[Drops], dropLen = new float[Drops];

    // ---------- Ciclo de vida ----------

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Settings.Apply();
        if (cam) { camBase = cam.rotation; camBasePos = cam.position; }

        System.Random rng = new System.Random(3);
        for (int i = 0; i < Drops; i++)
        {
            dropX[i] = (float)rng.NextDouble();
            dropY[i] = (float)rng.NextDouble();
            dropSpeed[i] = 0.7f + (float)rng.NextDouble() * 0.7f;
            dropLen[i] = 10f + (float)rng.NextDouble() * 22f;
        }

        AudioSource rain = gameObject.AddComponent<AudioSource>();
        rain.clip = Sfx.Get("lluvia_menu", () => Sfx.Get("lluvia", RainClip));
        rain.loop = true;
        rain.volume = Sfx.Vol("lluvia_menu", Sfx.Vol("lluvia", 0.3f));
        rain.Play();

        // Música del menú: "musica_menu" o, si no hay, la de tensión ("ambiente")
        AudioClip song = Sfx.Get("musica_menu");
        float songVol = Sfx.Vol("musica_menu", 0.35f);
        if (song == null) { song = Sfx.Get("ambiente"); songVol = Sfx.Vol("ambiente", 0.2f) * 1.6f; }
        if (song)
        {
            AudioSource m = gameObject.AddComponent<AudioSource>();
            m.clip = song;
            m.loop = true;
            m.volume = songVol;
            m.Play();
        }
        sfx = gameObject.AddComponent<AudioSource>();
        hoverClip = Sfx.Get("menu_hover", () => Tone("Hover", 0.035f, 1400f, 0.12f));
        clickClip = Sfx.Get("menu_click", () => Tone("Clic", 0.08f, 520f, 0.25f));
        thunderClip = Sfx.Get("trueno", ThunderClip);
        nextFlash = Time.time + 4f;
    }

    void Update()
    {
        float t = Time.time;
        if (cam)
        {
            // Paneo lento de un lado a otro
            cam.position = camBasePos + new Vector3(Mathf.Sin(t * 0.05f) * 0.8f, Mathf.Sin(t * 0.11f) * 0.05f, 0f);
            cam.rotation = camBase * Quaternion.Euler(Mathf.Sin(t * 0.21f) * 0.6f, Mathf.Sin(t * 0.07f) * 3f, 0f);
        }
        if (flickerLight)
            flickerLight.intensity = 2.4f + Mathf.Sin(t * 3f) * 0.1f - (Mathf.Sin(t * 11f) > 0.96f ? 1.8f : 0f);

        // Relámpago: doble destello y trueno un poco después
        if (t > nextFlash)
        {
            flash = 1f;
            thunderAt = t + 0.6f + Random.value * 1.2f;
            nextFlash = t + 14f + Random.value * 16f;
        }
        if (flash > 0f)
        {
            flash = Mathf.Max(0f, flash - Time.deltaTime * 2.2f);
            if (flash < 0.62f && flash > 0.55f) flash = 0.9f; // segundo destello
        }
        if (thunderAt > 0f && t > thunderAt)
        {
            thunderAt = -1f;
            if (sfx && thunderClip) sfx.PlayOneShot(thunderClip, Sfx.Vol("trueno", 0.7f));
        }
        if (skyLight) skyLight.intensity = flash * 3f;

        for (int i = 0; i < Drops; i++)
        {
            dropY[i] += dropSpeed[i] * Time.deltaTime;
            dropX[i] -= dropSpeed[i] * Time.deltaTime * 0.1f;
            if (dropY[i] > 1.05f) { dropY[i] = -0.05f; dropX[i] = Random01(i); }
            if (dropX[i] < -0.02f) dropX[i] += 1.04f;
        }

        // Fundido de entrada y de salida
        if (loadingScene != null)
        {
            fade = Mathf.MoveTowards(fade, 1f, Time.deltaTime * 2.2f);
            if (fade >= 1f) { string s = loadingScene; loadingScene = null; SceneManager.LoadScene(s); }
        }
        else fade = Mathf.MoveTowards(fade, 0f, Time.deltaTime * 0.9f);

        if (page != lastPage) { lastPage = page; pageT = 0f; }
        pageT = Mathf.MoveTowards(pageT, 1f, Time.deltaTime * 4f);
    }

    float Random01(int i)
    {
        return Mathf.Abs(Mathf.Sin(i * 12.9898f + Time.time * 78.233f)) % 1f;
    }

    // ---------- Sonidos generados ----------

    AudioClip RainClip()
    {
        int rate = 44100, len = rate * 2;
        float[] data = new float[len];
        System.Random rng = new System.Random(7);
        float prev = 0f;
        for (int i = 0; i < len; i++)
        {
            prev += ((float)(rng.NextDouble() * 2.0 - 1.0) - prev) * 0.12f;
            data[i] = prev;
        }
        AudioClip c = AudioClip.Create("LluviaMenu", len, 1, rate, false);
        c.SetData(data, 0);
        return c;
    }

    static AudioClip Tone(string name, float seconds, float freq, float vol)
    {
        int rate = 44100, len = (int)(rate * seconds);
        float[] data = new float[len];
        for (int i = 0; i < len; i++)
        {
            float k = (float)i / len;
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * i / rate * (1f - 0.3f * k)) * vol * (1f - k) * (1f - k);
        }
        AudioClip c = AudioClip.Create(name, len, 1, rate, false);
        c.SetData(data, 0);
        return c;
    }

    static AudioClip ThunderClip()
    {
        int rate = 22050, len = rate * 4;
        float[] data = new float[len];
        System.Random rng = new System.Random(11);
        float a = 0f, b = 0f;
        for (int i = 0; i < len; i++)
        {
            float k = (float)i / len;
            a += ((float)(rng.NextDouble() * 2.0 - 1.0) - a) * 0.02f;   // retumbo grave
            b += ((float)(rng.NextDouble() * 2.0 - 1.0) - b) * 0.2f;    // crujido
            float env = Mathf.Exp(-k * 3.2f) * (0.7f + 0.3f * Mathf.Sin(k * 40f));
            data[i] = (a * 5f + b * (k < 0.1f ? 0.6f : 0.1f)) * env;
        }
        AudioClip c = AudioClip.Create("Trueno", len, 1, rate, false);
        c.SetData(data, 0);
        return c;
    }

    void Click() { if (sfx && clickClip) sfx.PlayOneShot(clickClip, Sfx.Vol("menu_click", 1f)); }

    // ---------- Acciones ----------

    int ContinueLevel()
    {
        int n = Mathf.Clamp(SaveData.S.unlockedLevel, 1, Levels.Length);
        while (n > 1 && !Levels[n - 1].Available) n--;
        return n;
    }

    bool HasProgress()
    {
        SaveState s = SaveData.S;
        return s.unlockedLevel > 1 || s.money > 0 || s.mopLevel > 0 || s.shoeLevel > 0 || s.uvLamp || s.scanner;
    }

    void LoadLevel(int number)
    {
        LevelInfo info = Levels[number - 1];
        if (!info.Available || loadingScene != null) return;
        if (!Application.CanStreamedLevelBeLoaded(info.scene))
        {
            Toast("Ese nivel no está construido: usa Turno de Noche > Construir todos los niveles");
            return;
        }
        loadingScene = info.scene;
    }

    void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Toast(string msg)
    {
        toastMsg = msg;
        toastUntil = Time.time + 3f;
    }

    int TotalStars()
    {
        int n = 0;
        for (int i = 0; i < Levels.Length; i++) if (Levels[i].Available) n += SaveData.S.bestStars[i];
        return n;
    }

    int AvailableLevels()
    {
        int n = 0;
        foreach (LevelInfo l in Levels) if (l.Available) n++;
        return n;
    }

    // ---------- Estilos ----------

    GUIStyle sTitle, sEyebrow, sBig, sBigRight, sSmall, sSmallRight, sLabel, sItem, sBtnLabel, sBtnHint, sButton, sGhost, sCenter, sStars, sPaperTitle, sPaperText, sStamp, sNumber;
    Texture2D texWhite, texPanel, texVignette, texRain, texPaper;
    readonly Color cFg = new Color(0.90f, 0.92f, 0.95f);
    readonly Color cPaper = new Color(0.93f, 0.90f, 0.82f);
    readonly Color cInk = new Color(0.14f, 0.125f, 0.105f);
    readonly Color cMuted = new Color(0.58f, 0.63f, 0.70f);
    readonly Color cBlood = new Color(0.62f, 0.17f, 0.145f);
    readonly Color cBloodHi = new Color(0.80f, 0.24f, 0.20f);
    readonly Color cGold = new Color(0.91f, 0.76f, 0.35f);

    static Texture2D Tex(Color c)
    {
        Texture2D t = new Texture2D(1, 1);
        t.SetPixel(0, 0, c);
        t.Apply();
        return t;
    }

    void InitStyles()
    {
        if (sTitle != null) return;
        texWhite = Tex(Color.white);
        texRain = Tex(new Color(0.75f, 0.82f, 0.95f, 0.22f));
        texPaper = Tex(cPaper);

        // Panel con degradé horizontal (opaco a la izquierda, transparente a la derecha)
        texPanel = new Texture2D(256, 1) { wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < 256; x++)
        {
            float k = x / 255f;
            float a = k < 0.62f ? 0.9f : Mathf.Lerp(0.9f, 0f, (k - 0.62f) / 0.38f);
            texPanel.SetPixel(x, 0, new Color(0.02f, 0.03f, 0.055f, a));
        }
        texPanel.Apply();

        // Viñeta
        texVignette = new Texture2D(128, 128) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < 128; y++)
            for (int x = 0; x < 128; x++)
            {
                float dx = (x - 63.5f) / 63.5f, dy = (y - 63.5f) / 63.5f;
                float d = Mathf.Sqrt(dx * dx * 0.8f + dy * dy);
                texVignette.SetPixel(x, y, new Color(0f, 0f, 0f, Mathf.Clamp01((d - 0.55f) * 1.1f) * 0.85f));
            }
        texVignette.Apply();

        Font body = bodyFont, ui = uiFont ? uiFont : bodyFont, title = titleFont ? titleFont : bodyFont;
        sTitle = new GUIStyle { font = title, fontSize = 70, fontStyle = titleFont ? FontStyle.Normal : FontStyle.Bold, normal = { textColor = cFg }, richText = true };
        sEyebrow = new GUIStyle { font = ui, fontSize = 13, normal = { textColor = cMuted }, richText = true };
        sBig = new GUIStyle { font = title, fontSize = 34, fontStyle = titleFont ? FontStyle.Normal : FontStyle.Bold, normal = { textColor = cFg }, richText = true };
        sBigRight = new GUIStyle(sBig) { alignment = TextAnchor.UpperRight };
        sSmall = new GUIStyle { font = body, fontSize = 13, normal = { textColor = cMuted }, wordWrap = true, richText = true };
        sSmallRight = new GUIStyle(sSmall) { alignment = TextAnchor.UpperRight };
        sLabel = new GUIStyle { font = body, fontSize = 17, normal = { textColor = cFg }, wordWrap = true, richText = true };
        sItem = new GUIStyle(sLabel) { font = title, fontSize = 22, fontStyle = titleFont ? FontStyle.Normal : FontStyle.Bold };
        sCenter = new GUIStyle(sLabel) { alignment = TextAnchor.MiddleCenter };
        sStars = new GUIStyle { font = body, fontSize = 22, normal = { textColor = cGold }, richText = true };
        sBtnLabel = new GUIStyle { font = ui, fontSize = 22, fontStyle = uiFont ? FontStyle.Normal : FontStyle.Bold, alignment = TextAnchor.MiddleLeft, normal = { textColor = cFg }, richText = true };
        sBtnHint = new GUIStyle { font = body, fontSize = 12, alignment = TextAnchor.MiddleRight, normal = { textColor = cMuted }, richText = true };
        sNumber = new GUIStyle { font = ui, fontSize = 12, alignment = TextAnchor.MiddleLeft, normal = { textColor = cMuted } };
        sPaperTitle = new GUIStyle { font = title, fontSize = 20, normal = { textColor = cInk }, richText = true };
        sPaperText = new GUIStyle { font = body, fontSize = 14, normal = { textColor = cInk }, wordWrap = true, richText = true };
        sStamp = new GUIStyle { font = ui, fontSize = 26, fontStyle = uiFont ? FontStyle.Normal : FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.72f, 0.12f, 0.1f, 0.85f) } };

        sButton = new GUIStyle
        {
            font = ui, fontSize = 18, fontStyle = uiFont ? FontStyle.Normal : FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
            normal = { background = texPaper, textColor = cInk },
            hover = { background = texWhite, textColor = cInk },
            active = { background = texPaper, textColor = cInk }
        };
        sGhost = new GUIStyle(sButton)
        {
            normal = { background = Tex(new Color(1f, 1f, 1f, 0.06f)), textColor = cFg },
            hover = { background = Tex(new Color(1f, 1f, 1f, 0.16f)), textColor = Color.white },
            active = { background = Tex(new Color(1f, 1f, 1f, 0.06f)), textColor = cFg }
        };
    }

    void Fill(Rect r, Color c)
    {
        Color old = GUI.color;
        GUI.color = new Color(c.r, c.g, c.b, c.a * old.a);
        GUI.DrawTexture(r, texWhite);
        GUI.color = old;
    }

    // Gira lo que se dibuje después alrededor de un punto (funciona con la escala del menú)
    static void Rotate(float angle, Vector2 pivot)
    {
        GUI.matrix = GUI.matrix * Matrix4x4.TRS(new Vector3(pivot.x, pivot.y, 0f), Quaternion.Euler(0f, 0f, angle), Vector3.one)
                                * Matrix4x4.TRS(new Vector3(-pivot.x, -pivot.y, 0f), Quaternion.identity, Vector3.one);
    }

    // Texto con sombra
    void Shadowed(Rect r, string text, GUIStyle st, float off = 3f)
    {
        Color old = st.normal.textColor;
        st.normal.textColor = new Color(0f, 0f, 0f, 0.6f);
        GUI.Label(new Rect(r.x + off, r.y + off, r.width, r.height), StripColor(text), st);
        st.normal.textColor = old;
        GUI.Label(r, text, st);
    }

    static string StripColor(string s)
    {
        return System.Text.RegularExpressions.Regex.Replace(s, "<color=[^>]*>|</color>", "");
    }

    float Anim(string id, bool hot)
    {
        float v;
        hoverAmt.TryGetValue(id, out v);
        if (Event.current.type == EventType.Repaint)
        {
            v = Mathf.MoveTowards(v, hot ? 1f : 0f, Time.unscaledDeltaTime * 7f);
            hoverAmt[id] = v;
        }
        return v;
    }

    // Botón grande del menú: barra roja que crece, texto que se desliza y sonido al pasar el mouse
    bool MenuButton(Rect r, string id, string number, string label, string hint, bool primary)
    {
        bool hot = r.Contains(Event.current.mousePosition) && loadingScene == null;
        if (hot && hotId != id && Event.current.type == EventType.Repaint)
        {
            hotId = id;
            if (sfx && hoverClip) sfx.PlayOneShot(hoverClip, Sfx.Vol("menu_hover", 1f));
        }
        else if (!hot && hotId == id && Event.current.type == EventType.Repaint) hotId = "";
        float h = Anim(id, hot);

        if (primary) Fill(r, Color.Lerp(cBlood, cBloodHi, h));
        else Fill(r, new Color(1f, 1f, 1f, 0.035f + 0.07f * h));
        Fill(new Rect(r.x, r.y, 3f + 5f * h, r.height), primary ? new Color(1f, 1f, 1f, 0.7f) : new Color(cBloodHi.r, cBloodHi.g, cBloodHi.b, 0.35f + 0.65f * h));

        float tx = r.x + 20f + 10f * h;
        GUI.Label(new Rect(tx, r.y, 28f, r.height), number, sNumber);
        Color old = sBtnLabel.normal.textColor;
        sBtnLabel.normal.textColor = primary ? Color.white : Color.Lerp(cFg, Color.white, h);
        GUI.Label(new Rect(tx + 28f, r.y, r.width - 60f, r.height), label, sBtnLabel);
        sBtnLabel.normal.textColor = old;
        if (!string.IsNullOrEmpty(hint))
        {
            Color oh = sBtnHint.normal.textColor;
            sBtnHint.normal.textColor = primary ? new Color(1f, 1f, 1f, 0.75f) : new Color(cMuted.r, cMuted.g, cMuted.b, 0.6f + 0.4f * h);
            GUI.Label(new Rect(r.x, r.y, r.width - 16f, r.height), hint, sBtnHint);
            sBtnHint.normal.textColor = oh;
        }
        if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { Click(); return true; }
        return false;
    }

    bool SmallButton(Rect r, string text, GUIStyle st)
    {
        if (GUI.Button(r, text, st)) { Click(); return true; }
        return false;
    }

    // ---------- Dibujo ----------

    void OnGUI()
    {
        InitStyles();
        float scale = Screen.height / 720f;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
        float W = Screen.width / scale, H = 720f;

        // Lluvia y viñeta
        for (int i = 0; i < Drops; i++)
            GUI.DrawTexture(new Rect(dropX[i] * W, dropY[i] * H, 1.5f, dropLen[i]), texRain);
        GUI.DrawTexture(new Rect(0, 0, W, H), texVignette);
        if (flash > 0f) Fill(new Rect(0, 0, W, H), new Color(0.8f, 0.85f, 1f, flash * 0.35f));

        if (page == Page.Tablet)
        {
            if (TabletUI.Draw(W, H)) page = Page.Main;
            DrawFade(W, H);
            return;
        }

        // Panel lateral con degradé
        float panelW = page == Page.Main ? Mathf.Min(560f, W) : Mathf.Min(800f, W);
        GUI.DrawTexture(new Rect(0, 0, panelW + 240f, H), texPanel);

        // Las páginas entran deslizándose
        float slide = (1f - Mathf.SmoothStep(0f, 1f, pageT)) * 30f;
        Color oldC = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, pageT));
        Rect area = new Rect(Mathf.Min(64f, panelW * 0.08f) - slide, 44f, panelW - Mathf.Min(112f, panelW * 0.16f), H - 88f);
        switch (page)
        {
            case Page.Main: DrawMain(area, W, H); break;
            case Page.Levels: DrawLevels(area); break;
            case Page.Options: DrawOptions(area); break;
            case Page.ConfirmNew: DrawConfirmNew(area); break;
        }
        GUI.color = oldC;

        if (Time.time < toastUntil)
        {
            float tw = Mathf.Min(640f, W - 32f);
            Rect r = new Rect(W / 2 - tw / 2, H - 84, tw, 46);
            Fill(r, new Color(0.07f, 0.095f, 0.14f, 0.95f));
            Fill(new Rect(r.x, r.y, 4, r.height), cBloodHi);
            GUI.Label(r, toastMsg, sCenter);
        }
        DrawFade(W, H);
    }

    void DrawFade(float W, float H)
    {
        if (fade <= 0.001f) return;
        Fill(new Rect(0, 0, W, H), new Color(0f, 0f, 0f, fade));
        if (loadingScene != null)
        {
            Color old = sLabel.normal.textColor;
            sLabel.normal.textColor = new Color(cFg.r, cFg.g, cFg.b, fade);
            GUI.Label(new Rect(W - 260, H - 60, 220, 30), "Saliendo hacia el trabajo…", sLabel);
            sLabel.normal.textColor = old;
        }
    }

    void Header(Rect a, ref float y, string eyebrow, string title, bool showMoney)
    {
        GUI.Label(new Rect(a.x, y, a.width, 20), eyebrow, sEyebrow);
        Shadowed(new Rect(a.x, y + 18, a.width, 48), title, sBig, 2f);
        if (showMoney) GUI.Label(new Rect(a.x, y + 18, a.width, 48), "$" + SaveData.S.money, sBigRight);
        Fill(new Rect(a.x, y + 68, 60, 3), cBloodHi);
        y += 90;
    }

    void DrawMain(Rect a, float W, float H)
    {
        float y = a.y + 4;
        GUI.Label(new Rect(a.x, y, a.width, 20), "LIMPIEZAS ARCE  ·  PUERTO ALCÁZAR  ·  2009", sEyebrow);
        y += 22;
        Shadowed(new Rect(a.x, y, a.width, 170), "TURNO\nDE <color=#c43a31>NOCHE</color>", sTitle, 4f);
        y += 172;
        Fill(new Rect(a.x, y, 90, 3), cBloodHi);
        GUI.Label(new Rect(a.x + 104, y - 9, a.width - 104, 22), "<i>Alguien hizo el desastre. Tú lo haces desaparecer.</i>", sSmall);
        y += 26;

        float bw = Mathf.Min(400f, a.width), bh = 44f, gap = 7f;
        int n = ContinueLevel();
        if (HasProgress())
        {
            if (MenuButton(new Rect(a.x, y, bw, bh), "continuar", "01", "CONTINUAR", "Nivel " + n + " · " + Levels[n - 1].title, true)) LoadLevel(n);
            y += bh + gap;
            if (MenuButton(new Rect(a.x, y, bw, bh), "nueva", "02", "NUEVA PARTIDA", "empezar de cero", false)) page = Page.ConfirmNew;
        }
        else
        {
            if (MenuButton(new Rect(a.x, y, bw, bh), "nueva", "01", "NUEVA PARTIDA", "primer trabajo", true)) LoadLevel(1);
            y += bh + gap;
            if (MenuButton(new Rect(a.x, y, bw, bh), "continuar", "02", "CONTINUAR", "sin partida guardada", false)) Toast("Todavía no tienes una partida guardada");
        }
        y += bh + gap;
        if (MenuButton(new Rect(a.x, y, bw, bh), "niveles", "03", "NIVELES", "★ " + TotalStars() + "/" + (AvailableLevels() * 3), false)) page = Page.Levels;
        y += bh + gap;
        if (MenuButton(new Rect(a.x, y, bw, bh), "tablet", "04", "TABLET", Skills.Available() + " pts · $" + SaveData.S.money, false)) { TabletUI.tab = 0; page = Page.Tablet; }
        y += bh + gap;
        if (MenuButton(new Rect(a.x, y, bw, bh), "opciones", "05", "OPCIONES", "", false)) { page = Page.Options; resetArmed = false; }
        y += bh + gap;
        if (MenuButton(new Rect(a.x, y, bw, bh), "salir", "06", "SALIR", "", false)) Quit();

        // Pie: progreso en "chips"
        float fy = a.yMax - 26;
        float cx = a.x;
        cx = Chip(cx, fy, "★ " + TotalStars() + " de " + (AvailableLevels() * 3));
        cx = Chip(cx, fy, "Documentos " + SaveData.DocsFound() + "/" + AvailableLevels());
        cx = Chip(cx, fy, "$" + SaveData.S.money);
        GUI.Label(new Rect(a.x, fy + 30, a.width, 18), "Versión alfa 0.26", sSmall);

        // Orden de trabajo del próximo nivel (a la derecha, si hay espacio)
        if (W > 1040f) DrawWorkOrder(new Rect(W - 400f, 120f, 330f, 420f), n);
    }

    float Chip(float x, float y, string text)
    {
        float w = sSmall.CalcSize(new GUIContent(text)).x + 22f;
        Fill(new Rect(x, y, w, 24), new Color(1f, 1f, 1f, 0.07f));
        GUI.Label(new Rect(x + 11, y + 4, w, 20), text, sSmall);
        return x + w + 8f;
    }

    void DrawWorkOrder(Rect r, int n)
    {
        LevelInfo l = Levels[n - 1];
        Matrix4x4 m = GUI.matrix;
        Rotate(2.5f, r.center);

        Fill(new Rect(r.x + 8, r.y + 10, r.width, r.height), new Color(0f, 0f, 0f, 0.45f));   // sombra
        Fill(r, cPaper);
        Fill(new Rect(r.x, r.y, r.width, 6), cBlood);
        // Clip arriba
        Fill(new Rect(r.center.x - 34, r.y - 12, 68, 22), new Color(0.55f, 0.57f, 0.6f));

        float x = r.x + 22, y = r.y + 26, w = r.width - 44;
        GUI.Label(new Rect(x, y, w, 20), "ORDEN DE TRABAJO  Nº 04" + (70 + n), sPaperText);
        y += 22;
        GUI.Label(new Rect(x, y, w, 30), "Nivel " + n + " · " + l.title, sPaperTitle);
        y += 38;
        Line(x, y, w);
        y += 10;
        y = Field(x, y, w, "Llamada", CallTimes[n - 1] + " · teléfono público");
        y = Field(x, y, w, "Dirección", l.place);
        y = Field(x, y, w, "Trabajo", l.details);
        int st = SaveData.S.bestStars[n - 1];
        string stars = "";
        for (int k = 1; k <= 3; k++) stars += k <= st ? "★" : "☆";
        y = Field(x, y, w, "Mejor nota", stars + (SaveData.S.docs[n - 1] ? "   · documento encontrado" : ""));
        Line(x, y + 4, w);
        GUI.Label(new Rect(x, y + 14, w, 60), "<i>«Que no quede nada. Ni una gota.\nEl pago, como siempre, en el sobre.»</i>", sPaperText);

        // Sello
        Rotate(-14f, new Vector2(r.xMax - 90, r.yMax - 46));
        Rect stamp = new Rect(r.xMax - 160, r.yMax - 70, 140, 46);
        Color sc = new Color(0.72f, 0.12f, 0.1f, 0.8f);
        Fill(new Rect(stamp.x, stamp.y, stamp.width, 3), sc);
        Fill(new Rect(stamp.x, stamp.yMax - 3, stamp.width, 3), sc);
        Fill(new Rect(stamp.x, stamp.y, 3, stamp.height), sc);
        Fill(new Rect(stamp.xMax - 3, stamp.y, 3, stamp.height), sc);
        GUI.Label(stamp, "URGENTE", sStamp);
        GUI.matrix = m;
    }

    void Line(float x, float y, float w) { Fill(new Rect(x, y, w, 1), new Color(0f, 0f, 0f, 0.18f)); }

    float Field(float x, float y, float w, string label, string value)
    {
        GUI.Label(new Rect(x, y, 96, 20), "<b>" + label + "</b>", sPaperText);
        float h = Mathf.Max(20f, sPaperText.CalcHeight(new GUIContent(value), w - 100));
        GUI.Label(new Rect(x + 100, y, w - 100, h), value, sPaperText);
        return y + h + 8;
    }

    void DrawLevels(Rect a)
    {
        float y = a.y;
        Header(a, ref y, "EL TELÉFONO PÚBLICO SUENA DE NOCHE", "Elige un trabajo", false);

        float cardH = 112f;
        for (int i = 0; i < Levels.Length; i++)
        {
            LevelInfo l = Levels[i];
            bool unlocked = l.Available && SaveData.S.unlockedLevel >= i + 1;
            Rect card = new Rect(a.x, y, a.width, cardH);
            bool hot = card.Contains(Event.current.mousePosition) && unlocked;
            float h = Anim("nivel" + i, hot);
            Fill(card, new Color(0.07f + 0.03f * h, 0.095f + 0.03f * h, 0.14f + 0.03f * h, 0.94f));
            Fill(new Rect(card.x, card.y, 4, card.height), unlocked ? cBloodHi : new Color(1f, 1f, 1f, 0.1f));

            // Foto
            Rect photo = new Rect(a.x + 16, y + 10, 118, 92);
            if (levelThumbs != null && i < levelThumbs.Length && levelThumbs[i] != null)
            {
                Color pc = GUI.color;
                if (!unlocked) GUI.color = new Color(pc.r * 0.6f, pc.g * 0.6f, pc.b * 0.6f, pc.a);
                GUI.DrawTexture(photo, levelThumbs[i], ScaleMode.ScaleAndCrop);
                GUI.color = pc;
            }
            else Fill(photo, new Color(1f, 1f, 1f, 0.06f));

            float tx = a.x + 152;
            GUI.Label(new Rect(tx, y + 12, 200, 18), "NIVEL " + (i + 1), sEyebrow);
            GUI.Label(new Rect(tx, y + 28, a.width - 420, 30), l.title, sItem);
            GUI.Label(new Rect(tx, y + 60, a.width - 420, 20), l.place, sSmall);
            GUI.Label(new Rect(tx, y + 80, a.width - 300, 20), l.details, sSmall);

            if (l.Available)
            {
                int st = SaveData.S.bestStars[i];
                string stars = "";
                for (int k = 1; k <= 3; k++) stars += k <= st ? "★" : "<color=#ffffff30>★</color>";
                GUI.Label(new Rect(a.xMax - 250, y + 18, 100, 30), stars, sStars);
                GUI.Label(new Rect(a.xMax - 250, y + 52, 110, 40), SaveData.S.docs[i] ? "Documento\nencontrado" : "Documento\npendiente", sSmall);
            }

            Rect btn = new Rect(a.xMax - 132, y + 32, 112, 48);
            if (unlocked)
            {
                if (SmallButton(btn, "JUGAR", sButton)) LoadLevel(i + 1);
            }
            else GUI.Label(btn, l.Available ? "BLOQUEADO" : "PRÓXIMAMENTE", new GUIStyle(sSmall) { alignment = TextAnchor.MiddleCenter });
            y += cardH + 8;
        }

        GUI.Label(new Rect(a.x, y + 2, a.width, 20), "Gana un nivel para desbloquear el siguiente.", sSmall);
        if (SmallButton(new Rect(a.x, a.yMax - 44, 180, 44), "VOLVER", sGhost)) page = Page.Main;
    }

    void DrawOptions(Rect a)
    {
        float y = a.y;
        Header(a, ref y, "AJUSTES", "Opciones", false);
        float labelW = 220f, sliderW = Mathf.Min(300f, a.width - labelW - 80f);

        GUI.Label(new Rect(a.x, y, labelW, 24), "Volumen", sLabel);
        float vol = GUI.HorizontalSlider(new Rect(a.x + labelW, y + 6, sliderW, 20), Settings.Volume, 0f, 1f);
        if (!Mathf.Approximately(vol, Settings.Volume)) Settings.Volume = vol;
        GUI.Label(new Rect(a.x + labelW + sliderW + 16, y, 70, 24), Mathf.RoundToInt(vol * 100f) + " %", sLabel);
        y += 50;

        GUI.Label(new Rect(a.x, y, labelW, 24), "Sensibilidad del mouse", sLabel);
        float sens = GUI.HorizontalSlider(new Rect(a.x + labelW, y + 6, sliderW, 20), Settings.MouseSensitivity, 0.2f, 3f);
        if (!Mathf.Approximately(sens, Settings.MouseSensitivity)) Settings.MouseSensitivity = sens;
        GUI.Label(new Rect(a.x + labelW + sliderW + 16, y, 70, 24), sens.ToString("0.0") + " ×", sLabel);
        y += 50;

        GUI.Label(new Rect(a.x, y + 12, labelW, 24), "Pantalla completa", sLabel);
        if (SmallButton(new Rect(a.x + labelW, y, 140, 44), Screen.fullScreen ? "SÍ" : "NO", sGhost))
            Screen.fullScreen = !Screen.fullScreen;
        y += 76;

        Fill(new Rect(a.x, y, a.width, 1), new Color(1f, 1f, 1f, 0.08f));
        y += 20;
        GUI.Label(new Rect(a.x, y, a.width, 24), "Partida guardada", sLabel);
        GUI.Label(new Rect(a.x, y + 26, a.width, 40),
            "Dinero $" + SaveData.S.money + " · nivel " + ContinueLevel() + " desbloqueado · " + TotalStars() + " estrellas", sSmall);
        y += 56;
        if (SmallButton(new Rect(a.x, y, 260, 44), resetArmed ? "¿SEGURO? CLIC OTRA VEZ" : "BORRAR PARTIDA", sGhost))
        {
            if (resetArmed)
            {
                SaveData.Reset();
                resetArmed = false;
                Toast("Partida borrada");
            }
            else resetArmed = true;
        }

        if (SmallButton(new Rect(a.x, a.yMax - 44, 180, 44), "VOLVER", sGhost))
        {
            Settings.SaveNow();
            page = Page.Main;
        }
    }

    void DrawConfirmNew(Rect a)
    {
        float y = a.y;
        Header(a, ref y, "NUEVA PARTIDA", "¿Empezar de cero?", false);
        GUI.Label(new Rect(a.x, y, a.width, 70),
            "Se borran tu dinero ($" + SaveData.S.money + "), las mejoras de la tienda, las estrellas y los niveles desbloqueados. Las opciones se mantienen.", sLabel);
        y += 90;
        if (SmallButton(new Rect(a.x, y, 260, 48), "SÍ, EMPEZAR DE CERO", sButton))
        {
            SaveData.Reset();
            LoadLevel(1);
        }
        if (SmallButton(new Rect(a.x + 272, y, 160, 48), "CANCELAR", sGhost)) page = Page.Main;
    }
}
