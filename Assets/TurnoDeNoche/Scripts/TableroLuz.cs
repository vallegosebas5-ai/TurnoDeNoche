using UnityEngine;

public class TableroLuz : MonoBehaviour, IUsable
{
    public Transform lever;   // palanca que gira al subirla
    Quaternion leverDown;
    bool init;

    void Awake()
    {
        if (lever) leverDown = lever.localRotation;
        init = true;
        GameManager.Restarted += OnRestart;
    }

    void OnDestroy() { GameManager.Restarted -= OnRestart; }

    void OnRestart() { if (lever && init) lever.localRotation = leverDown; }

    public string Hint()
    {
        return Apagon.I != null && Apagon.I.powerOn ? "La luz ya está encendida" : "E · Subir la palanca (vuelve la luz)";
    }

    public void Use()
    {
        if (Apagon.I == null || Apagon.I.powerOn) return;
        Apagon.I.SetPower(true);
        if (lever) lever.localRotation = leverDown * Quaternion.Euler(-70f, 0f, 0f);
        if (GameManager.I) { GameManager.I.PlayFurniture(true, false); GameManager.I.Toast("Volvió la luz"); }
    }
}
