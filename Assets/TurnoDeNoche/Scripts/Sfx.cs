using System.Collections.Generic;
using UnityEngine;

// Banco de sonidos. Busca primero un archivo en Assets/TurnoDeNoche/Resources/Sonidos/<nombre>
// (.wav, .mp3 u .ogg, el nombre sin extensión). Si no está, usa el sonido generado por código.
// Así puedes ir agregando sonidos descargados de a uno, sin tocar el código.
public static class Sfx
{
    static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
    static readonly Dictionary<string, bool> fromFile = new Dictionary<string, bool>();

    // Volumen ajustado para cada archivo de Resources/Sonidos (los archivos vienen normalizados)
    static readonly Dictionary<string, float> fileVolume = new Dictionary<string, float>
    {
        { "lluvia", 0.55f }, { "lluvia_menu", 0.5f }, { "ambiente", 0.22f }, { "musica_menu", 0.35f },
        { "trapeador", 0.6f }, { "esponja", 0.45f }, { "sirena", 2.5f },   // sirena: multiplica la subida del último minuto
        { "trueno", 0.8f }, { "puerta_abrir", 0.55f }, { "puerta_cerrar", 0.6f }, { "puerta", 0.55f },
        { "cuerpo", 0.8f }, { "arresto", 0.9f }, { "bolsa", 0.9f }, { "enjuagar", 0.7f },
        { "cuarto_listo", 0.45f }, { "pasos", 0.5f }, { "pasos2", 0.5f }, { "pasos3", 0.5f },
        { "recoger", 0.7f }, { "menu_click", 0.6f }, { "menu_hover", 0.35f },
        { "telefono_timbre", 0.55f }, { "telefono_descolgar", 0.8f }, { "telefono_colgar", 0.6f },
    };

    // Volumen a usar: el ajustado si hay archivo, si no el del sonido generado
    public static float Vol(string key, float generated)
    {
        bool file;
        float v;
        if (fromFile.TryGetValue(key, out file) && file && fileVolume.TryGetValue(key, out v)) return v;
        return generated;
    }

    public static AudioClip Get(string key, System.Func<AudioClip> fallback = null)
    {
        AudioClip c;
        if (cache.TryGetValue(key, out c) && c != null) return c;
        c = Resources.Load<AudioClip>("Sonidos/" + key);
        fromFile[key] = c != null;
        if (c == null && fallback != null) c = fallback();
        cache[key] = c;
        return c;
    }

    // ¿El jugador puso un archivo propio para este sonido?
    public static bool HasFile(string key)
    {
        return Resources.Load<AudioClip>("Sonidos/" + key) != null;
    }

    // ---------- Sonidos generados (respaldo) ----------

    public static AudioClip Noise(string name, float seconds, float smooth, float volume = 1f)
    {
        int rate = 44100, len = (int)(rate * seconds);
        float[] data = new float[len];
        System.Random rng = new System.Random(name.GetHashCode());
        float prev = 0f;
        for (int i = 0; i < len; i++)
        {
            prev += ((float)(rng.NextDouble() * 2.0 - 1.0) - prev) * smooth;
            data[i] = prev * volume;
        }
        return Make(name, data, rate);
    }

    // Ráfaga de ruido con envolvente (pasos, agua, bolsa...)
    public static AudioClip Burst(string name, float seconds, float smooth, float attack, float volume)
    {
        int rate = 44100, len = (int)(rate * seconds);
        float[] data = new float[len];
        System.Random rng = new System.Random(name.GetHashCode());
        float prev = 0f;
        for (int i = 0; i < len; i++)
        {
            float k = (float)i / len;
            prev += ((float)(rng.NextDouble() * 2.0 - 1.0) - prev) * smooth;
            float env = k < attack ? k / attack : Mathf.Pow(1f - (k - attack) / (1f - attack), 2f);
            data[i] = prev * env * volume;
        }
        return Make(name, data, rate);
    }

    // Notas seguidas (avisos, cuarto terminado)
    public static AudioClip Chime(string name, float[] freqs, float noteSeconds, float volume)
    {
        int rate = 44100, per = (int)(rate * noteSeconds), len = per * freqs.Length + rate / 4;
        float[] data = new float[len];
        for (int n = 0; n < freqs.Length; n++)
            for (int i = 0; i < len - n * per; i++)
            {
                float t = (float)i / rate;
                float env = Mathf.Exp(-t * 5f);
                data[n * per + i] += Mathf.Sin(2f * Mathf.PI * freqs[n] * t) * env * volume
                                   + Mathf.Sin(4f * Mathf.PI * freqs[n] * t) * env * volume * 0.25f;
            }
        return Make(name, data, rate);
    }

    // Sirena que sube y baja (respaldo para "arresto")
    public static AudioClip Whoop(string name, float seconds, float volume)
    {
        int rate = 44100, len = (int)(rate * seconds);
        float[] data = new float[len];
        double ph = 0;
        for (int i = 0; i < len; i++)
        {
            double t = (double)i / rate;
            double f = 600 + 500 * System.Math.Abs(System.Math.Sin(System.Math.PI * t / 0.9));
            ph += 2 * System.Math.PI * f / rate;
            float k = (float)i / len;
            data[i] = (float)System.Math.Sin(ph) * volume * Mathf.Min(1f, k * 20f) * Mathf.Min(1f, (1f - k) * 6f);
        }
        return Make(name, data, rate);
    }

    static AudioClip Make(string name, float[] data, int rate)
    {
        AudioClip c = AudioClip.Create(name, data.Length, 1, rate, false);
        c.SetData(data, 0);
        return c;
    }
}
