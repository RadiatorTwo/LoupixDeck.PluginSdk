namespace LoupixDeck.PluginSdk;

/// <summary>
/// The entry point of a LoupixDeck plugin. Each plugin assembly provides
/// exactly one concrete subclass; the host discovers it, instantiates it,
/// calls <see cref="Initialize"/> once, collects its commands, and calls
/// <see cref="Shutdown"/> on unload or app exit.
/// </summary>
public abstract class LoupixPlugin
{
    /// <summary>Identity and versioning of this plugin.</summary>
    public abstract PluginMetadata Metadata { get; }

    /// <summary>Called once after load, before commands are collected. The
    /// host hands in the bridge the plugin keeps for its lifetime.</summary>
    public virtual void Initialize(IPluginHost host)
    {
    }

    /// <summary>Called on plugin unload or application exit. Release resources,
    /// stop background work, close connections.</summary>
    public virtual void Shutdown()
    {
    }

    /// <summary>Returns the commands this plugin contributes.</summary>
    public abstract IEnumerable<IPluginCommand> GetCommands();

    /// <summary>
    /// Returns descriptors for this plugin's command groups (categories), giving
    /// each a card icon, description and section in the command picker. Optional:
    /// groups without a descriptor fall back to a generic icon and the
    /// <see cref="CommandGroupSection.Plugins"/> section. Defaults to none.
    /// </summary>
    public virtual IReadOnlyList<CommandGroupDescriptor> GetCommandGroups() =>
        Array.Empty<CommandGroupDescriptor>();

    /// <summary>
    /// Returns the dial presets this plugin contributes: ready-made rotary
    /// configurations the user can apply in one step, listed next to the host's
    /// built-in presets. Defaults to none.
    /// </summary>
    /// <remarks>
    /// Called every time a preset surface is built, not once per load, so the
    /// list may depend on live state — one preset per audio endpoint, per scene,
    /// per sensor. Return promptly: unlike
    /// <see cref="IMenuContributor.GetMenuNodes"/> this is synchronous and the
    /// host does not apply a timeout, so a blocking implementation stalls the UI
    /// that asked. Cache whatever is expensive behind it.
    /// <para>
    /// The host validates each descriptor and drops the ones it cannot offer —
    /// an invalid preset never keeps the plugin from loading. Contributed
    /// presets are read-only for the user. See
    /// <see cref="DialPresetDescriptor"/>.
    /// </para>
    /// </remarks>
    public virtual IEnumerable<DialPresetDescriptor> GetDialPresets() =>
        Array.Empty<DialPresetDescriptor>();

    /// <summary>
    /// Returns the binding rewrites this plugin wants applied to dials the user has already
    /// configured — see <see cref="CommandMigration"/>. Read once per device after the command
    /// registry is built, and applied only to dials that match a rule exactly. Defaults to none.
    /// </summary>
    /// <remarks>
    /// The rules are the plugin's own history, so they can stay in place across releases: once a
    /// dial has been rewritten it no longer matches, and a user who never had the old binding is
    /// unaffected. A rule whose <see cref="CommandMigration.To"/> is not registered is skipped,
    /// so an incomplete install can never blank a dial.
    /// </remarks>
    public virtual IEnumerable<CommandMigration> GetCommandMigrations() =>
        Array.Empty<CommandMigration>();

    /// <summary>
    /// Returns the side-strip providers this plugin contributes (renderers a user can
    /// bind to a Razer side display strip in plugin-override mode). The host collects
    /// these after <see cref="Initialize"/>, alongside <see cref="GetCommands"/>.
    /// Defaults to none.
    /// </summary>
    public virtual IEnumerable<ISideStripProvider> GetSideStripProviders() =>
        Array.Empty<ISideStripProvider>();

    /// <summary>
    /// Returns the screensaver providers this plugin contributes (idle-triggered full-display
    /// renderers a user can select in Settings → Screensaver). The host collects these after
    /// <see cref="Initialize"/>, alongside <see cref="GetCommands"/>. Defaults to none.
    /// </summary>
    public virtual IEnumerable<IScreensaverProvider> GetScreensaverProviders() =>
        Array.Empty<IScreensaverProvider>();

    /// <summary>
    /// Returns the wallpaper providers this plugin contributes (animated page backgrounds a user can
    /// select in a page's wallpaper settings). The host collects these after <see cref="Initialize"/>,
    /// alongside <see cref="GetCommands"/>. Defaults to none. Added in SDK 1.41.
    /// </summary>
    public virtual IEnumerable<IWallpaperProvider> GetWallpaperProviders() =>
        Array.Empty<IWallpaperProvider>();
}
