using System.Collections.Generic;
using UnityEngine;

// Nivel 3: la casa empieza sin luz hasta que se sube la palanca del tablero.
public class Apagon : MonoBehaviour
{
    public static Apagon I;
    [Tooltip("Luces de la casa: empiezan apagadas hasta que se sube la palanca del tablero.")]
    public Light[] lights;
    [Tooltip("Linterna de mano del jugador (se prende sola mientras no hay luz).")]
    public Light headlamp;
    [Tooltip("Materiales de lámparas que brillan cuando hay luz.")]
    public Material[] glowMats;
    public bool powerOn { get; private set; }
    float[] full;
    Color[] glowCols;
    bool hinted;

    void Awake()
    {
        I = this;
        full = new float[lights != null ? lights.Length : 0];
        for (int i = 0; i < full.Length; i++) if (lights[i]) full[i] = lights[i].intensity;
        glowCols = new Color[glowMats != null ? glowMats.Length : 0];
        for (int i = 0; i < glowCols.Length; i++)
            if (glowMats[i] && glowMats[i].HasProperty("_EmissionColor")) glowCols[i] = glowMats[i].GetColor("_EmissionColor");
        SetPower(false);
        GameManager.Restarted += OnRestart;
    }

    void OnDestroy() { GameManager.Restarted -= OnRestart; }

    void OnRestart() { SetPower(false); hinted = false; }

    public void SetPower(bool on)
    {
        powerOn = on;
        for (int i = 0; i < full.Length; i++) if (lights[i]) lights[i].intensity = on ? full[i] : 0f;
        for (int i = 0; i < glowCols.Length; i++)
            if (glowMats[i] && glowMats[i].HasProperty("_EmissionColor")) glowMats[i].SetColor("_EmissionColor", on ? glowCols[i] : Color.black);
        if (headlamp) headlamp.enabled = !on;
    }

    void Update()
    {
        // Pista: la primera vez que entra a la casa a oscuras
        GameManager gm = GameManager.I;
        if (hinted || powerOn || gm == null || gm.phase != GameManager.Phase.Play || PlayerController.I == null) return;
        if (gm.InsideRoom(PlayerController.I.transform.position))
        {
            hinted = true;
            gm.Toast("No hay luz: el tablero está en el lavadero (o sigue con la linterna)");
        }
    }

    void OnDisable() { if (I == this) I = null; }
}
