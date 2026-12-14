using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Lee teclado y mouse con el Input System nuevo (Unity 6) o con el viejo, según el proyecto.
// Así no hace falta tocar "Active Input Handling".
public static class GameInput
{
#if ENABLE_INPUT_SYSTEM
    static Key Map(KeyCode k)
    {
        switch (k)
        {
            case KeyCode.W: return Key.W;
            case KeyCode.A: return Key.A;
            case KeyCode.S: return Key.S;
            case KeyCode.D: return Key.D;
            case KeyCode.E: return Key.E;
            case KeyCode.F: return Key.F;
            case KeyCode.M: return Key.M;
            case KeyCode.H: return Key.H;
            case KeyCode.UpArrow: return Key.UpArrow;
            case KeyCode.DownArrow: return Key.DownArrow;
            case KeyCode.LeftArrow: return Key.LeftArrow;
            case KeyCode.RightArrow: return Key.RightArrow;
            case KeyCode.LeftShift: return Key.LeftShift;
            case KeyCode.RightShift: return Key.RightShift;
            case KeyCode.Escape: return Key.Escape;
            case KeyCode.Tab: return Key.Tab;
            case KeyCode.Alpha1: return Key.Digit1;
            case KeyCode.Alpha2: return Key.Digit2;
            case KeyCode.Alpha3: return Key.Digit3;
            case KeyCode.Space: return Key.Space;
            case KeyCode.Return: return Key.Enter;
            case KeyCode.KeypadEnter: return Key.NumpadEnter;
            case KeyCode.R: return Key.R;
            default: return Key.None;
        }
    }

    public static bool Held(KeyCode k)
    {
        Keyboard kb = Keyboard.current;
        Key key = Map(k);
        return kb != null && key != Key.None && kb[key].isPressed;
    }

    public static bool Down(KeyCode k)
    {
        Keyboard kb = Keyboard.current;
        Key key = Map(k);
        return kb != null && key != Key.None && kb[key].wasPressedThisFrame;
    }

    public static Vector2 MouseDelta()
    {
        Mouse m = Mouse.current;
        return m == null ? Vector2.zero : m.delta.ReadValue() * 0.1f;
    }

    public static bool MouseHeld()
    {
        Mouse m = Mouse.current;
        return m != null && m.leftButton.isPressed;
    }

    public static bool MouseDown()
    {
        Mouse m = Mouse.current;
        return m != null && m.leftButton.wasPressedThisFrame;
    }

    public static float Scroll()
    {
        Mouse m = Mouse.current;
        return m == null ? 0f : m.scroll.ReadValue().y;
    }
#else
    public static bool Held(KeyCode k) { return Input.GetKey(k); }
    public static bool Down(KeyCode k) { return Input.GetKeyDown(k); }
    public static Vector2 MouseDelta() { return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")); }
    public static bool MouseHeld() { return Input.GetMouseButton(0); }
    public static bool MouseDown() { return Input.GetMouseButtonDown(0); }
    public static float Scroll() { return Input.GetAxis("Mouse ScrollWheel"); }
#endif

    public static float Horizontal()
    {
        float v = 0f;
        if (Held(KeyCode.D) || Held(KeyCode.RightArrow)) v += 1f;
        if (Held(KeyCode.A) || Held(KeyCode.LeftArrow)) v -= 1f;
        return v;
    }

    public static float Vertical()
    {
        float v = 0f;
        if (Held(KeyCode.W) || Held(KeyCode.UpArrow)) v += 1f;
        if (Held(KeyCode.S) || Held(KeyCode.DownArrow)) v -= 1f;
        return v;
    }

    public static bool Running()
    {
        return Held(KeyCode.LeftShift) || Held(KeyCode.RightShift);
    }
}
