using UnityEngine;

// La tablet de Tomás: árbol de habilidades, tienda de herramientas y expediente de casos.
// Se usa desde el menú principal y dentro de los niveles (tecla Tab). Dibujada con IMGUI.
public static class TabletUI
{
    public static int tab;        // 0 = habilidades, 1 = tienda, 2 = expediente
    static int selected;
    static bool resetArmed;
    static string msg = "";
    static float msgUntil;

    static readonly string[] TabNames = { "HABILIDADES", "TIENDA", "EXPEDIENTE" };

    static readonly Color Accent = new Color(0.18f, 0.83f, 0.78f);
    static readonly Color Owned = new Color(0.30f, 0.86f, 0.52f);
    static readonly Color Locked = new Color(0.33f, 0.38f, 0.44f);
    static readonly Color Fg = new Color(0.87f, 0.92f, 0.95f);
    static readonly Color Muted = new Color(0.52f, 0.60f, 0.66f);
    static readonly Color Warn = new Color(0.95f, 0.55f, 0.45f);

    static GUIStyle sBrand, sTab, sTabOn, sClose, sBranch, sNode, sBadge, sBig, sLabel, sSmall, sSmallCenter, sBtn, sBtnGhost, sPoints, sCardTitle, sIcon, sCenter;
    static Texture2D tWhite, tDim, tBezel, tScreen, tLine, tPanel, tCircle, tRing, tAccentDim;

    public static void Message(string text)
    {
        msg = text;
        msgUntil = Time.time + 2.5f;
    }

    static Texture2D Tex(Color c)
    {
        Texture2D t = new Texture2D(1, 1);
        t.SetPixel(0, 0, c);
        t.Apply();
        return t;
    }

    // Círculo (relleno o anillo) con bordes suaves, en blanco: se tiñe con GUI.color.
    static Texture2D Circle(int n, bool ring)
    {
        Texture2D t = new Texture2D(n, n);
        float r = n / 2f;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = x + 0.5f - r, dy = y + 0.5f - r;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float outer = Mathf.Clamp01(r - d);
                float a = ring ? outer * Mathf.Clamp01(d - (r - 5f)) : outer;
                px[y * n + x] = new Color(1f, 1f, 1f, a);
            }
        t.SetPixels(px);
        t.Apply();
        return t;
    }

    static void Init()
    {
        if (sBrand != null) return;
        tWhite = Tex(Color.white);
        tDim = Tex(new Color(0f, 0f, 0f, 0.6f));
        tBezel = Tex(new Color(0.05f, 0.06f, 0.07f, 1f));
        tScreen = Tex(new Color(0.055f, 0.10f, 0.12f, 1f));
        tLine = Tex(new Color(Accent.r, Accent.g, Accent.b, 0.18f));
        tPanel = Tex(new Color(0.08f, 0.14f, 0.17f, 1f));
        tAccentDim = Tex(new Color(Accent.r, Accent.g, Accent.b, 0.22f));
        tCircle = Circle(128, false);
        tRing = Circle(128, true);

        sBrand = new GUIStyle { fontSize = 26, fontStyle = FontStyle.Bold, normal = { textColor = Accent }, richText = true };
        sTab = new GUIStyle { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Muted }, hover = { textColor = Fg } };
        sTabOn = new GUIStyle(sTab) { normal = { background = tAccentDim, textColor = Accent }, hover = { background = tAccentDim, textColor = Accent } };
        sClose = new GUIStyle { fontSize = 30, alignment = TextAnchor.MiddleCenter, normal = { textColor = Muted }, hover = { textColor = Color.white } };
        sBranch = new GUIStyle { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Fg } };
        sNode = new GUIStyle { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Fg } };
        sBadge = new GUIStyle { fontSize = 12, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.05f, 0.08f, 0.1f) } };
        sBig = new GUIStyle { fontSize = 26, fontStyle = FontStyle.Bold, normal = { textColor = Fg }, wordWrap = true, richText = true };
        sLabel = new GUIStyle { fontSize = 16, normal = { textColor = Fg }, wordWrap = true, richText = true };
        sSmall = new GUIStyle { fontSize = 13, normal = { textColor = Muted }, wordWrap = true, richText = true };
        sSmallCenter = new GUIStyle(sSmall) { alignment = TextAnchor.MiddleCenter };
        sCenter = new GUIStyle(sLabel) { alignment = TextAnchor.MiddleCenter };
        sCardTitle = new GUIStyle(sLabel) { fontSize = 18, fontStyle = FontStyle.Bold };
        sBtn = new GUIStyle
        {
            fontSize = 17, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
            normal = { background = Tex(Owned), textColor = new Color(0.03f, 0.08f, 0.05f) },
            hover = { background = Tex(new Color(0.45f, 0.95f, 0.65f)), textColor = new Color(0.03f, 0.08f, 0.05f) },
            active = { background = Tex(Owned), textColor = new Color(0.03f, 0.08f, 0.05f) }
        };
        sBtnGhost = new GUIStyle(sBtn)
        {
            normal = { background = Tex(new Color(1f, 1f, 1f, 0.07f)), textColor = Fg },
            hover = { background = Tex(new Color(1f, 1f, 1f, 0.16f)), textColor = Color.white },
            active = { background = Tex(new Color(1f, 1f, 1f, 0.07f)), textColor = Fg }
        };
        sPoints = new GUIStyle { fontSize = 17, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(16, 16, 0, 0), normal = { background = tAccentDim, textColor = Accent }, richText = true };
        sIcon = new GUIStyle { fontSize = 20, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { background = tAccentDim, textColor = Accent } };
    }

    // Dibuja la tablet. Devuelve true si el jugador la cierra con la X.
    public static bool Draw(float W, float H)
    {
        Init();
        float tw = Mathf.Min(1120f, W - 24f), th = Mathf.Min(660f, H - 24f);
        Rect dev = new Rect((W - tw) / 2f, (H - th) / 2f, tw, th);

        GUI.DrawTexture(new Rect(0, 0, W, H), tDim);
        GUI.DrawTexture(dev, tBezel);
        Rect scr = new Rect(dev.x + 14, dev.y + 14, dev.width - 28, dev.height - 28);
        GUI.DrawTexture(scr, tScreen);
        // Cámara de la tablet (detalle del marco)
        GUI.color = new Color(0.2f, 0.22f, 0.25f);
        GUI.DrawTexture(new Rect(dev.x + dev.width / 2f - 4, dev.y + 4, 8, 6), tCircle);
        GUI.color = Color.white;

        // Encabezado
        GUI.Label(new Rect(scr.x + 24, scr.y + 18, 220, 36), "ARCE<color=#e9e2d0>·OS</color>", sBrand);
        float tabW = Mathf.Min(170f, (scr.width - 360f) / TabNames.Length);
        float tx = scr.x + scr.width / 2f - tabW * TabNames.Length / 2f;
        for (int i = 0; i < TabNames.Length; i++)
        {
            Rect r = new Rect(tx + i * tabW, scr.y, tabW - 4, 70);
            if (GUI.Button(r, TabNames[i], tab == i ? sTabOn : sTab)) { tab = i; resetArmed = false; }
            if (tab == i) { GUI.color = Accent; GUI.DrawTexture(new Rect(r.x, r.yMax - 3, r.width, 3), tWhite); GUI.color = Color.white; }
        }
        bool close = GUI.Button(new Rect(scr.xMax - 58, scr.y + 14, 42, 42), "×", sClose);
        GUI.DrawTexture(new Rect(scr.x, scr.y + 70, scr.width, 1), tLine);

        Rect body = new Rect(scr.x + 24, scr.y + 88, scr.width - 48, scr.height - 88 - 18);
        switch (tab)
        {
            case 0: DrawSkills(body); break;
            case 1: DrawShop(body); break;
            default: DrawFiles(body); break;
        }

        if (Time.time < msgUntil)
        {
            float mw = Mathf.Min(520f, scr.width - 40f);
            Rect m = new Rect(scr.x + scr.width / 2f - mw / 2f, scr.y + 78, mw, 36);
            GUI.DrawTexture(m, tPanel);
            GUI.Label(m, msg, sCenter);
        }
        return close;
    }

    // ---------- Pestaña HABILIDADES ----------

    static void DrawSkills(Rect body)
    {
        float treeW = body.width * 0.62f;
        Rect tree = new Rect(body.x, body.y, treeW, body.height - 60f);
        Rect side = new Rect(body.x + treeW + 20f, body.y, body.width - treeW - 20f, body.height - 60f);
        float colW = tree.width / Skills.Branches.Length;
        float step = Mathf.Min(104f, (tree.height - 110f) / (Skills.PerBranch - 1));

        // Líneas
        for (int b = 0; b < Skills.Branches.Length; b++)
        {
            float cx = tree.x + colW * b + colW / 2f;
            GUI.Label(new Rect(cx - colW / 2f, tree.y, colW, 22), Skills.Branches[b], sBranch);
            for (int t = 0; t < Skills.PerBranch - 1; t++)
            {
                int id = b * Skills.PerBranch + t;
                float y1 = tree.y + 70f + t * step, y2 = y1 + step;
                GUI.color = Skills.Has(id + 1) ? Owned : Skills.Has(id) ? Accent : new Color(Locked.r, Locked.g, Locked.b, 0.6f);
                GUI.DrawTexture(new Rect(cx - 1.5f, y1, 3f, y2 - y1), tWhite);
                GUI.color = Color.white;
            }
        }

        // Nodos
        for (int id = 0; id < Skills.Nodes.Length; id++)
        {
            int b = Skills.Branch(id), t = Skills.Tier(id);
            float cx = tree.x + colW * b + colW / 2f;
            float cy = tree.y + 70f + t * step;
            Rect nr = new Rect(cx - 33f, cy - 33f, 66f, 66f);

            bool has = Skills.Has(id), can = Skills.CanUnlock(id), open = Skills.PrereqMet(id);
            Color ring = has ? Owned : open ? Accent : Locked;
            Color fill = has ? new Color(Owned.r * 0.35f, Owned.g * 0.35f, Owned.b * 0.35f, 1f) : new Color(0.06f, 0.11f, 0.13f, 1f);

            if (selected == id)
            {
                GUI.color = new Color(Accent.r, Accent.g, Accent.b, 0.45f + 0.25f * Mathf.Sin(Time.realtimeSinceStartup * 4f));
                GUI.DrawTexture(new Rect(cx - 42f, cy - 42f, 84f, 84f), tRing);
            }
            GUI.color = fill; GUI.DrawTexture(nr, tCircle);
            GUI.color = ring; GUI.DrawTexture(nr, tRing);
            GUI.color = Color.white;

            sNode.normal.textColor = has ? Color.white : open ? Fg : Muted;
            GUI.Label(nr, Skills.Nodes[id].tag, sNode);

            Rect badge = new Rect(nr.xMax - 20f, nr.yMax - 20f, 24f, 24f);
            GUI.color = has ? Owned : can ? Accent : Locked;
            GUI.DrawTexture(badge, tCircle);
            GUI.color = Color.white;
            GUI.Label(badge, Skills.Nodes[id].cost.ToString(), sBadge);
            if (IsRecommendedSkill(id) && !has)
            {
                GUI.color = new Color(0.91f, 0.70f, 0.30f, 1f);
                GUI.DrawTexture(new Rect(nr.x - 2f, nr.y - 2f, 14f, 14f), tCircle);
                GUI.color = Color.white;
            }

            if (GUI.Button(nr, GUIContent.none, GUIStyle.none)) { selected = id; resetArmed = false; }
        }

        DrawSkillDetail(side);

        // Barra inferior
        float by = body.yMax - 46f;
        GUI.Label(new Rect(body.x, by, 300, 44), "PUNTOS DISPONIBLES    <size=22>" + Skills.Available() + "</size>", sPoints);
        GUI.Label(new Rect(body.x + 316, by, Mathf.Max(100f, treeW - 316f), 44),
            "Ganas puntos con cada estrella nueva, al terminar un nivel por primera vez y al encontrar documentos.", sSmall);
        if (GUI.Button(new Rect(side.x, by, side.width, 44), resetArmed ? "¿SEGURO? CLIC OTRA VEZ" : "REINICIAR ÁRBOL (DEVUELVE LOS PUNTOS)", sBtnGhost))
        {
            if (resetArmed) { Skills.ResetTree(); resetArmed = false; Message("Árbol reiniciado: puntos devueltos"); ApplyToPlayer(); }
            else resetArmed = true;
        }
    }

    static void DrawSkillDetail(Rect side)
    {
        GUI.DrawTexture(side, tPanel);
        int id = Mathf.Clamp(selected, 0, Skills.Nodes.Length - 1);
        Skills.Node n = Skills.Nodes[id];
        float x = side.x + 20f, w = side.width - 40f, y = side.y + 18f;

        GUI.Label(new Rect(x, y, w, 20), Skills.Branches[Skills.Branch(id)] + " · NIVEL " + (Skills.Tier(id) + 1), sSmall);
        y += 22f;
        float nh = sBig.CalcHeight(new GUIContent(n.name), w);
        GUI.Label(new Rect(x, y, w, nh), n.name, sBig);
        y += nh + 10f;
        if (IsRecommendedSkill(id))
        {
            GUI.Label(new Rect(x, y - 6f, w, 20), "<color=#e8b34d><b>RECOMENDADA PARA ESTE TRABAJO</b></color>", sSmall);
            y += 18f;
        }
        float dh = sLabel.CalcHeight(new GUIContent(n.desc), w);
        GUI.Label(new Rect(x, y, w, dh), n.desc, sLabel);
        y += dh + 16f;
        GUI.Label(new Rect(x, y, w, 22), "Costo: <b>" + n.cost + (n.cost == 1 ? " punto" : " puntos") + "</b>", sLabel);
        y += 30f;

        if (!Skills.PrereqMet(id))
        {
            GUI.Label(new Rect(x, y, w, 40), "<color=#f28c73>Primero desbloquea «" + Skills.Nodes[id - 1].name + "».</color>", sSmall);
        }
        else if (!Skills.Has(id) && Skills.Available() < n.cost)
        {
            int falta = n.cost - Skills.Available();
            GUI.Label(new Rect(x, y, w, 40), "<color=#f28c73>Te " + (falta == 1 ? "falta 1 punto" : "faltan " + falta + " puntos") + ".</color>", sSmall);
        }

        Rect btn = new Rect(x, side.yMax - 66f, w, 48f);
        if (Skills.Has(id))
        {
            GUI.color = Owned;
            GUI.Label(btn, "DESBLOQUEADA", new GUIStyle(sCenter) { fontStyle = FontStyle.Bold });
            GUI.color = Color.white;
        }
        else
        {
            bool can = Skills.CanUnlock(id);
            GUI.enabled = can;
            if (GUI.Button(btn, "DESBLOQUEAR  (-" + n.cost + ")", can ? sBtn : sBtnGhost))
            {
                if (Skills.Unlock(id)) { Message("Habilidad desbloqueada: " + n.name); ApplyToPlayer(); }
            }
            GUI.enabled = true;
        }
    }

    static void ApplyToPlayer()
    {
        if (PlayerController.I) PlayerController.I.ApplyUpgrades();
    }

    // ---------- Pestaña TIENDA ----------

    static void DrawShop(Rect body)
    {
        SaveState s = SaveData.S;
        GUI.Label(new Rect(body.x, body.y, body.width - 200, 22), "Herramientas de Limpiezas Arce. Se pagan con el dinero de cada trabajo y sirven en todos los niveles.", sSmall);
        GUI.Label(new Rect(body.xMax - 200, body.y - 8, 200, 34), "<b>$" + s.money + "</b>", new GUIStyle(sBig) { alignment = TextAnchor.UpperRight });
        float y0 = body.y + 32f;
        int n = Shop.Items.Length;
        int cols = n > 6 ? 2 : 1;
        int rows = Mathf.CeilToInt(n / (float)cols);
        float gap = 8f;
        float colW = (body.width - gap * (cols - 1)) / cols;
        float rowH = Mathf.Min(88f, (body.height - 32f) / rows - gap);
        bool compact = cols > 1;

        for (int i = 0; i < n; i++)
        {
            Shop.Item item = Shop.Items[i];
            int lvl = Shop.Level(i);
            float x = body.x + (i % cols) * (colW + gap);
            float y = y0 + (i / cols) * (rowH + gap);
            Rect row = new Rect(x, y, colW, rowH);
            GUI.DrawTexture(row, tPanel);

            float ic = Mathf.Min(rowH - 24f, 56f);
            GUI.Box(new Rect(x + 12, y + (rowH - ic) / 2f, ic, ic), item.icon, sIcon);

            string pips = "";
            for (int k = 0; k < item.max; k++) pips += k < lvl ? "■" : "□";
            float btnW = compact ? 132f : 186f, btnH = compact ? 40f : 46f;
            float tx = x + 24 + ic, tw = colW - (btnW + 40f) - ic;
            string rec = IsRecommended(i) ? "  <size=11><color=#e8b34d>RECOMENDADO</color></size>" : "";
            GUI.Label(new Rect(tx, y + 8, tw, 24), item.name + "   <size=13><color=#2fd3c6>" + pips + "</color></size>" + rec, sCardTitle);
            GUI.Label(new Rect(tx, y + 32, tw, rowH - 34), item.desc, sSmall);

            Rect btn = new Rect(x + colW - btnW - 12f, y + (rowH - btnH) / 2f, btnW, btnH);
            if (lvl >= item.max)
            {
                GUI.color = Owned;
                GUI.Label(btn, item.max > 1 ? "AL MÁXIMO" : "COMPRADO", new GUIStyle(sCenter) { fontStyle = FontStyle.Bold });
                GUI.color = Color.white;
            }
            else
            {
                int price = Shop.Price(i);
                bool canBuy = s.money >= price;
                GUI.enabled = canBuy;
                if (GUI.Button(btn, (compact ? "$" : "COMPRAR  $") + price, canBuy ? sBtn : sBtnGhost))
                {
                    if (Shop.Buy(i)) { Message("Compraste: " + item.name); ApplyToPlayer(); }
                }
                GUI.enabled = true;
                if (!canBuy)
                    GUI.Label(new Rect(btn.x - 10, btn.yMax, btn.width + 20, 16), "Te faltan $" + (price - s.money), sSmallCenter);
            }
        }
    }

    static bool IsRecommendedSkill(int id)
    {
        GameManager gm = GameManager.I;
        if (gm == null || gm.recommendations == null) return false;
        foreach (string r in gm.recommendations)
            if (r.StartsWith("K:" + id + "|")) return true;
        return false;
    }

    // ¿El Relojero recomienda esta herramienta para el nivel actual?
    static bool IsRecommended(int shopIndex)
    {
        GameManager gm = GameManager.I;
        if (gm == null || gm.recommendations == null) return false;
        foreach (string r in gm.recommendations)
            if (r.StartsWith("S:" + shopIndex + "|")) return true;
        return false;
    }

    // ---------- Pestaña EXPEDIENTE ----------

    static void DrawFiles(Rect body)
    {
        float gap = 14f;
        float cw = (body.width - gap) / 2f, ch = (body.height - gap) / 2f;
        for (int i = 0; i < Lore.CaseTitles.Length; i++)
        {
            Rect c = new Rect(body.x + (i % 2) * (cw + gap), body.y + (i / 2) * (ch + gap), cw, ch);
            GUI.DrawTexture(c, tPanel);
            float x = c.x + 18f, w = c.width - 36f, y = c.y + 14f;

            GUI.Label(new Rect(x, y, w, 20), "CASO " + (i + 1), sSmall);
            int stars = SaveData.S.bestStars[i];
            string st = "";
            for (int k = 1; k <= 3; k++) st += k <= stars ? "★" : "<color=#ffffff30>★</color>";
            GUI.Label(new Rect(x, y, w, 20), "<color=#e8c15a>" + st + "</color>", new GUIStyle(sSmall) { alignment = TextAnchor.UpperRight, fontSize = 16 });
            y += 20f;
            GUI.Label(new Rect(x, y, w, 26), Lore.CaseTitles[i], sCardTitle);
            y += 32f;

            if (i >= Lore.Docs.Length)
            {
                GUI.Label(new Rect(x, y, w, 40), "Caso todavía no disponible. Llega en la versión beta.", sSmall);
            }
            else if (SaveData.S.docs[i])
            {
                Lore.Doc d = Lore.Docs[i];
                GUI.Label(new Rect(x, y, w, 20), "<color=#2fd3c6>" + d.title + "</color>", sSmall);
                y += 22f;
                GUI.Label(new Rect(x, y, w, c.yMax - y - 8f), d.body, sSmall);
            }
            else
            {
                GUI.Label(new Rect(x, y, w, 60), "Documento secreto: <b>no encontrado</b>.\nRevisa el lugar con más calma la próxima vez.", sSmall);
            }
        }
    }
}
