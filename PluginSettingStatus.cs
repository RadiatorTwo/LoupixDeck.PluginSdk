namespace LoupixDeck.PluginSdk;

/// <summary>
/// The state a <see cref="PluginSettingKind.Heading"/> card shows with a marker in its title line,
/// e.g. whether the thing the card stands for is running. See <see cref="PluginSettingDescriptor.Status"/>.
/// </summary>
public enum PluginSettingStatus
{
    /// <summary>No marker.</summary>
    None,

    /// <summary>Works as expected.</summary>
    Ok,

    /// <summary>Works, but needs attention (starting, not logged in, …).</summary>
    Warning,

    /// <summary>Does not work.</summary>
    Error
}
