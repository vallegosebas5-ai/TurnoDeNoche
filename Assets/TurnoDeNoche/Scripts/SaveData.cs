using UnityEngine;

// Todo lo que se guarda entre partidas.
[System.Serializable]
public class SaveState
{
    public int money;
    public int unlockedLevel = 1;
    public int mopLevel;     // Trapeador industrial (0 a 3)
    public int shoeLevel;    // Zapatillas (0 a 2)
    public bool uvLamp;      // Linterna UV
    public bool scanner;     // Escáner de pruebas
    public bool cart;        // Carro de transporte (cuerpos)
    public bool microfiber;  // Paños de microfibra (se ensucian más lento)
    public bool bodyBag;     // Bolsas para cadáveres (no gotean)
    public bool shoeCovers;  // Cubrebotas (no dejan huellas de barro)
    public int skillPoints;  // Puntos de habilidad ganados en total
    public int skillMask;    // Habilidades desbloqueadas (un bit por habilidad)
    public int pointsVersion;
    public int[] bestStars = new int[4];
    public bool[] docs = new bool[4];
}

// Guarda y carga la partida en PlayerPrefs (en Windows, en el registro del usuario).
public static class SaveData
{
    const string Key = "TurnoDeNoche_Save_v1";
    static SaveState state;

    public static SaveState S
    {
        get
        {
            if (state == null) Load();
            return state;
        }
    }

    public static void Load()
    {
        string json = PlayerPrefs.GetString(Key, "");
        state = null;
        if (!string.IsNullOrEmpty(json))
        {
            try { state = JsonUtility.FromJson<SaveState>(json); }
            catch { state = null; }
        }
        if (state == null) state = new SaveState();
        if (state.bestStars == null || state.bestStars.Length != 4) state.bestStars = new int[4];
        if (state.docs == null || state.docs.Length != 4) state.docs = new bool[4];

        // Partidas de versiones anteriores: dar los puntos de lo que ya se había logrado.
        if (state.pointsVersion < 1)
        {
            int pts = 0;
            for (int i = 0; i < 4; i++)
            {
                if (state.bestStars[i] > 0) pts += state.bestStars[i] + 1;
                if (state.docs[i]) pts++;
            }
            state.skillPoints = Mathf.Max(state.skillPoints, pts);
            state.pointsVersion = 1;
        }
    }

    public static void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(S));
        PlayerPrefs.Save();
    }

    public static void Reset()
    {
        state = new SaveState();
        state.pointsVersion = 1;
        Save();
    }

    public static int DocsFound()
    {
        int n = 0;
        foreach (bool d in S.docs) if (d) n++;
        return n;
    }

    // Suma los puntos de habilidad de un nivel ganado y devuelve cuántos se ganaron ahora.
    public static int AwardLevel(int index, int stars, bool docFound)
    {
        SaveState s = S;
        int old = s.bestStars[index];
        int gained = Mathf.Max(0, stars - old);
        if (old == 0) gained += 1;                 // primer trabajo terminado
        if (docFound && !s.docs[index]) gained += 1; // documento nuevo
        s.skillPoints += gained;
        return gained;
    }
}
