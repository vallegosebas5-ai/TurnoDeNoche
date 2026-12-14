using UnityEngine;

// Opciones del jugador (volumen, sensibilidad del mouse). Se guardan aparte de la partida.
public static class Settings
{
    const string VolumeKey = "TurnoDeNoche_Volumen";
    const string MouseKey = "TurnoDeNoche_Mouse";

    public static float Volume
    {
        get { return PlayerPrefs.GetFloat(VolumeKey, 0.8f); }
        set
        {
            PlayerPrefs.SetFloat(VolumeKey, Mathf.Clamp01(value));
            AudioListener.volume = Mathf.Clamp01(value);
        }
    }

    // Multiplicador de la sensibilidad del mouse (1 = normal).
    public static float MouseSensitivity
    {
        get { return PlayerPrefs.GetFloat(MouseKey, 1f); }
        set { PlayerPrefs.SetFloat(MouseKey, Mathf.Clamp(value, 0.2f, 3f)); }
    }

    public static void Apply()
    {
        AudioListener.volume = Volume;
    }

    public static void SaveNow()
    {
        PlayerPrefs.Save();
    }
}
