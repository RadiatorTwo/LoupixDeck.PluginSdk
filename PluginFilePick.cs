namespace LoupixDeck.PluginSdk;

/// <summary>
/// The open-file dialog a <see cref="PluginSettingAction"/> asks the host to show before it runs.
/// See <see cref="PluginSettingAction.PickFile"/>.
/// </summary>
public sealed class PluginFilePick
{
    /// <summary>Title of the dialog, e.g. "Install a plugin". Translated like other plugin texts.</summary>
    public required string Title { get; init; }

    /// <summary>Name of the file filter, e.g. "Loupedeck plugin". Translated like other plugin texts.</summary>
    public string FilterName { get; init; } = string.Empty;

    /// <summary>
    /// File extensions the dialog offers, without the dot, e.g. <c>["lplug4"]</c>. Empty: any file.
    /// </summary>
    public IReadOnlyList<string> Extensions { get; init; } = [];
}
