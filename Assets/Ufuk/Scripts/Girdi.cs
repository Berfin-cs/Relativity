using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// Klavye ve fareyi okur. Projede eski ya da yeni giriş sistemi seçili olsa da çalışır.
public static class Girdi
{
#if ENABLE_INPUT_SYSTEM
    static bool Basili(Key a, Key b)
    {
        Keyboard k = Keyboard.current;
        return k != null && (k[a].isPressed || k[b].isPressed);
    }
    static bool Basildi(Key a)
    {
        Keyboard k = Keyboard.current;
        return k != null && k[a].wasPressedThisFrame;
    }
    public static bool Ileri   { get { return Basili(Key.W, Key.UpArrow); } }
    public static bool Geri    { get { return Basili(Key.S, Key.DownArrow); } }
    public static bool Sol     { get { return Basili(Key.A, Key.LeftArrow); } }
    public static bool Sag     { get { return Basili(Key.D, Key.RightArrow); } }
    public static bool Bosluk  { get { return Basildi(Key.Space); } }
    public static bool Bukulme { get { return Basildi(Key.B); } }
    public static bool Kalite  { get { return Basildi(Key.K); } }
    public static bool SagTus  { get { return Mouse.current != null && Mouse.current.rightButton.isPressed; } }
    public static Vector2 Fare { get { return Mouse.current == null ? Vector2.zero : Mouse.current.delta.ReadValue() * 0.1f; } }
    public static float Teker  { get { return Mouse.current == null ? 0f : Mathf.Clamp(Mouse.current.scroll.ReadValue().y, -1f, 1f); } }
#else
    public static bool Ileri   { get { return Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow); } }
    public static bool Geri    { get { return Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow); } }
    public static bool Sol     { get { return Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow); } }
    public static bool Sag     { get { return Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow); } }
    public static bool Bosluk  { get { return Input.GetKeyDown(KeyCode.Space); } }
    public static bool Bukulme { get { return Input.GetKeyDown(KeyCode.B); } }
    public static bool Kalite  { get { return Input.GetKeyDown(KeyCode.K); } }
    public static bool SagTus  { get { return Input.GetMouseButton(1); } }
    public static Vector2 Fare { get { return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")); } }
    public static float Teker  { get { return Mathf.Clamp(Input.mouseScrollDelta.y, -1f, 1f); } }
#endif
}
