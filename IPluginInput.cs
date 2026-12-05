namespace LoupixDeck.PluginSdk;

/// <summary>
/// Keyboard and mouse output through the host's own input path, reached through
/// <see cref="IPluginHost.Input"/>. The host sends the events with the backend the user set up
/// for macros (uinput on Linux, SendInput or Interception on Windows, CGEvent on macOS), so a
/// plugin needs no platform code and no extra permissions of its own.
///
/// Key names are the ones macros use: modifiers <c>Ctrl</c>, <c>Shift</c>, <c>Alt</c>,
/// <c>AltGr</c>, <c>Win</c>; keys such as <c>Enter</c>, <c>Esc</c>, <c>Tab</c>, <c>F1</c>…<c>F12</c>,
/// <c>Up</c>, <c>PageDown</c>, letters and digits; and single characters such as <c>ü</c> or
/// <c>#</c>, which the host resolves against the active keyboard layout. Names are matched
/// case-insensitively.
///
/// Every method returns false when the input backend is not available (for example when
/// uinput is not set up on Linux) or the request names a key the host does not know. All
/// methods are safe to call from any thread and do not wait for the events to be processed.
/// Added in SDK 1.39.
/// </summary>
public interface IPluginInput
{
    /// <summary>
    /// Presses the keys of <paramref name="combination"/> in order and releases them in reverse
    /// order, for example <c>"Ctrl+Shift+T"</c>. Separate keys with <c>+</c>; a <c>+</c> key itself
    /// is written as <c>"Ctrl++"</c>.
    /// </summary>
    bool SendKeyCombination(string combination);

    /// <summary>Types <paramref name="text"/> character by character.</summary>
    bool SendText(string text);

    /// <summary>
    /// Presses the key <paramref name="key"/> and keeps it held until <see cref="KeyUp"/> is
    /// called for the same key.
    /// </summary>
    bool KeyDown(string key);

    /// <summary>Releases a key held by <see cref="KeyDown"/>.</summary>
    bool KeyUp(string key);

    /// <summary>
    /// Turns the mouse wheel by <paramref name="clicks"/> detents: positive scrolls up (or right
    /// when <paramref name="horizontal"/> is true), negative down (or left). Returns false when the
    /// backend cannot scroll in the requested direction.
    /// </summary>
    bool Scroll(int clicks, bool horizontal = false);
}
