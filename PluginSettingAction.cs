namespace LoupixDeck.PluginSdk;

/// <summary>
/// A button the host shows on a plugin's settings form, e.g. "Test Connection".
/// </summary>
public sealed class PluginSettingAction
{
    /// <summary>Button label.</summary>
    public required string Label { get; init; }

    /// <summary>
    /// Runs the action and returns a short status message for the host to
    /// display (e.g. "Connected" or "Failed: timeout").
    /// </summary>
    public required Func<Task<string>> Invoke { get; init; }

    /// <summary>
    /// The <see cref="PluginSettingDescriptor.Key"/> of a <see cref="PluginSettingKind.Heading"/>
    /// in <see cref="IPluginSettingsPage.SettingsSchema"/>. The host shows the button in that
    /// heading's card, so a plugin that manages several things (devices, accounts, installed
    /// packages) gives each its own card with its own buttons. Null, or a key that names no
    /// heading: the button shows at the top of the page. Added in SDK 1.39; an older host
    /// ignores it and shows the button with the others.
    /// </summary>
    public string? Section { get; init; }

    /// <summary>
    /// When set, the host first shows an open-file dialog with these options and then calls
    /// <see cref="InvokeWithFile"/> with the chosen path. When the user cancels the dialog,
    /// nothing is called. Added in SDK 1.39; an older host ignores it and calls
    /// <see cref="Invoke"/> instead, so keep <see cref="Invoke"/> working without a file (for
    /// example by reading a path from a text setting).
    /// </summary>
    public PluginFilePick? PickFile { get; init; }

    /// <summary>
    /// Runs the action with the file the user picked in the dialog <see cref="PickFile"/>
    /// describes, and returns a short status message like <see cref="Invoke"/>. Used only when
    /// <see cref="PickFile"/> is set. Added in SDK 1.39.
    /// </summary>
    public Func<string, Task<string>>? InvokeWithFile { get; init; }

    /// <summary>
    /// When set, the host asks this yes/no question before it runs the action, e.g.
    /// "Remove VLC and its settings?". Use it for actions that cannot be undone. Translated like
    /// other plugin texts. Added in SDK 1.39; an older host ignores it and runs the action
    /// without asking.
    /// </summary>
    public string? Confirm { get; init; }
}
