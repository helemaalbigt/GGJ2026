using UnityEngine;
using UnityEngine.InputSystem;

public class CheatCodeManager : MonoBehaviour
{
    private const string CheatCode = "shade";
    private string _buffer = "";

    // toggled by typing the cheat code; grants immunity to burn damage while out of shadow
    public static bool GodModeEnabled { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        var go = new GameObject("CheatCodeManager");
        go.AddComponent<CheatCodeManager>();
        DontDestroyOnLoad(go);
    }

    private void OnEnable()
    {
        if (Keyboard.current != null)
            Keyboard.current.onTextInput += HandleTextInput;
    }

    private void OnDisable()
    {
        if (Keyboard.current != null)
            Keyboard.current.onTextInput -= HandleTextInput;
    }

    private void HandleTextInput(char c)
    {
        _buffer += char.ToLowerInvariant(c);
        if (_buffer.Length > CheatCode.Length)
            _buffer = _buffer.Substring(_buffer.Length - CheatCode.Length);

        if (_buffer == CheatCode)
        {
            GodModeEnabled = !GodModeEnabled;
            _buffer = "";
            Debug.Log($"[Cheat] God mode {(GodModeEnabled ? "ENABLED" : "DISABLED")}");
        }
    }
}
