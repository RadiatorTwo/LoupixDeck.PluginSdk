namespace LoupixDeck.PluginSdk;

/// <summary>
/// The single, stable bridge from a plugin back into the LoupixDeck core. An
/// instance is handed to each plugin in <see cref="LoupixPlugin.Initialize"/>.
/// Keeping all host interaction behind this interface keeps the plugin/core
/// coupling narrow.
/// </summary>
public interface IPluginHost
{
    /// <summary>Log sink scoped to the owning plugin.</summary>
    IPluginLogger Logger { get; }

    /// <summary>Isolated settings store for the owning plugin.</summary>
    IPluginSettings Settings { get; }

    /// <summary>
    /// The active UI language code, for example "en" or "de". The user can switch the
    /// language while the plugin runs, so read it when the value is needed rather than
    /// caching it at load time.
    /// </summary>
    string CurrentLanguage { get; }

    /// <summary>
    /// Translates free-form English text against the <c>strings.&lt;code&gt;.json</c> files the
    /// owning plugin ships next to its manifest, falling back to the plugin's English file,
    /// the host catalog, and finally the text itself. Use it for text the plugin builds while
    /// running; text in descriptors is translated by the host through the same files without
    /// any plugin code. Safe to call from any thread. Text the plugin has already drawn keeps
    /// its old language until the plugin draws it again.
    /// </summary>
    string Tr(string english);

    /// <summary>
    /// Key grid of the active device. Use this rather than <see cref="FolderLayout"/> when a
    /// folder provider computes slot indices — the constants there describe a 5x3 device and
    /// three of the supported models are 4x3.
    /// </summary>
    FolderGridInfo FolderGrid { get; }

    /// <summary>The device currently driven by the host, or null if none.</summary>
    DeviceInfo? ActiveDevice { get; }

    /// <summary>Requests a re-render of touch buttons bound to the given
    /// command name (used by display commands after data changes).</summary>
    void RequestButtonRefresh(string commandName);

    /// <summary>
    /// Asks the host to call <see cref="IPluginRequirements.GetRequirements"/> again, because
    /// something the plugin reports there has changed while it runs (for example a service that
    /// started refusing requests). The host evaluates off the calling thread and updates its
    /// notices when the result differs. Safe to call from any thread; do not call it from inside
    /// <see cref="IPluginRequirements.GetRequirements"/>. Added in SDK 1.34; on an older 1.x host
    /// the call throws <see cref="MissingMethodException"/>.
    /// </summary>
    void RequestRequirementsRefresh();

    /// <summary>Executes a command string through the host's command pipeline,
    /// enabling command chaining across plugin boundaries.</summary>
    void ExecuteCommand(string command);

    /// <summary>
    /// Executes the command <paramref name="name"/> with the given parameter values through the
    /// host's command pipeline. Unlike <see cref="ExecuteCommand(string)"/>, nothing is parsed:
    /// each value reaches <see cref="CommandContext.Parameters"/> exactly as passed, including
    /// commas, parentheses, <c>&amp;&amp;</c>, leading or trailing spaces and line breaks. A null
    /// value arrives as an empty string. Use it whenever a value comes from the user or from
    /// another application. Added in SDK 1.38; on an older 1.x host the call throws
    /// <see cref="MissingMethodException"/>.
    /// </summary>
    void ExecuteCommand(string name, IReadOnlyList<string> parameters);

    /// <summary>Opens a folder navigation view on the touch screen.</summary>
    void OpenFolder(IFolderProvider provider);

    /// <summary>
    /// Opens <paramref name="url"/> in the user's default browser. Returns true
    /// if the launch was dispatched. The host abstracts OS specifics (Windows:
    /// shell-execute, Linux: xdg-open) so OAuth and similar flows don't need
    /// per-plugin platform branches.
    /// </summary>
    bool OpenBrowser(string url);

    /// <summary>
    /// Temporarily paints <paramref name="text"/> on the touch slot at
    /// <paramref name="slot"/>, restoring the slot's normal content after
    /// <paramref name="duration"/>. A later call to this method on the same
    /// slot supersedes any pending restore — use it for transient feedback
    /// like volume changes or playback skips without dedicating a button.
    /// Fires and forgets; the host does the timing.
    /// </summary>
    void OverlayTouchText(int slot, string text, TimeSpan duration);

    /// <summary>
    /// Returns the touch slot that visually sits next to the rotary encoder at
    /// <paramref name="rotaryIndex"/>, or -1 if the active device has no such
    /// neighbour. Use this together with
    /// <see cref="OverlayTouchText"/> to flash a value (e.g. "75 %") on the
    /// slot adjacent to the rotary that fired the command, without having to
    /// hard-code per-device geometry in the plugin.
    /// </summary>
    int GetTouchSlotForRotary(int rotaryIndex);

    /// <summary>
    /// Asks the host to put the active device into exclusive mode driven by
    /// <paramref name="provider"/>. Returns false if another provider already
    /// owns the device (no stealing). The host calls <see cref="IExclusiveModeProvider.OnEnter"/>
    /// before returning true.
    /// </summary>
    bool RequestExclusiveMode(IExclusiveModeProvider provider);

    /// <summary>
    /// Releases exclusive mode. The provider parameter must match the currently
    /// active provider; otherwise the call is a no-op. The host calls
    /// <see cref="IExclusiveModeProvider.OnExit"/> and restores the normal page.
    /// </summary>
    void ReleaseExclusiveMode(IExclusiveModeProvider provider);

    /// <summary>True while a provider currently owns the active device.</summary>
    bool IsInExclusiveMode { get; }

    /// <summary>
    /// Requests exclusive ownership of the ENTIRE active-device display for raw BGRA frame streaming
    /// driven by <paramref name="renderer"/>. Returns a session handle, or null when the display is
    /// already owned (another full-display renderer, or exclusive mode is active) — no stealing,
    /// mirroring <see cref="RequestExclusiveMode"/>. The host calls
    /// <see cref="IFullDisplayRenderer.OnStart"/> before returning a non-null session and registers
    /// the renderer on the device's animation scheduler. Release the returned session (or the
    /// plugin's <see cref="LoupixPlugin.Shutdown"/>) to stop streaming and restore the normal page.
    /// </summary>
    IFullDisplayRenderSession? RequestFullDisplayRenderer(IFullDisplayRenderer renderer);

    /// <summary>
    /// Returns the names of all states defined on the (first) stateful button bound to
    /// <paramref name="commandName"/>, in list order, or an empty list if none is found.
    /// Use together with <see cref="SetActiveState"/> to drive an externally controlled button.
    /// </summary>
    IReadOnlyList<string> GetButtonStates(string commandName);

    /// <summary>
    /// Returns the active state's name for the (first) stateful button bound to
    /// <paramref name="commandName"/>, or null if no such button exists.
    /// </summary>
    string? GetActiveButtonState(string commandName);

    /// <summary>
    /// Sets the active state — by state name (case-insensitive) or id — of every stateful button
    /// bound to <paramref name="commandName"/>. Intended for externally controlled buttons; the
    /// visible state changes only when the plugin calls this. Returns true if a button was updated.
    /// </summary>
    bool SetActiveButtonState(string commandName, string stateNameOrId);

    /// <summary>
    /// Asks the host to call <see cref="IButtonStateCommand.GetButtonState"/> for every button bound
    /// to <paramref name="commandName"/> and to show the state each one reports. Call it when the
    /// data behind the states changed; the host does not poll. Safe to call from any thread. Added
    /// in SDK 1.34; on an older 1.x host the call throws <see cref="MissingMethodException"/>.
    /// </summary>
    void RefreshButtonStates(string commandName);

    /// <summary>
    /// Tells the host whether the plugin can currently do its work, for example whether it is
    /// connected to the application it controls. While a plugin is unavailable, the host draws
    /// every touch button bound to one of its commands dimmed and marked with a "disconnected"
    /// symbol; the buttons keep their content and still execute when pressed. A plugin is
    /// available until it says otherwise, and the mark is cleared when the plugin is unloaded.
    /// Safe to call from any thread; repeating the current value does nothing. Added in SDK 1.36;
    /// on an older 1.x host the call throws <see cref="MissingMethodException"/>.
    /// </summary>
    void SetAvailable(bool available);

    /// <summary>
    /// Asks the host to rebuild the menus it built from this plugin's
    /// <see cref="IMenuContributor.GetMenuNodes"/>, because what they list has changed — for
    /// example the application the plugin controls connected, or its scenes or devices changed.
    /// The host calls <see cref="IMenuContributor.GetMenuNodes"/> again off the calling thread and
    /// keeps the user's selection in the command list. Calls in quick succession are merged into
    /// one rebuild. Safe to call from any thread. Added in SDK 1.36; on an older 1.x host the call
    /// throws <see cref="MissingMethodException"/>.
    /// </summary>
    void RequestMenuRefresh();

    /// <summary>
    /// Asks the host to rebuild this plugin's settings page from
    /// <see cref="IPluginSettingsPage.SettingsSchema"/> and
    /// <see cref="IPluginSettingsPage.SettingsActions"/>, because what they show has changed
    /// while the page may be open — for example a service the plugin manages stopped, or an
    /// account logged out. The host rebuilds the page only when it is open and the user has no
    /// unsaved edits on it. Calls in quick succession are merged into one rebuild. Safe to call
    /// from any thread. Added in SDK 1.39; on an older 1.x host the call throws
    /// <see cref="MissingMethodException"/>.
    /// </summary>
    void RequestSettingsRefresh();

    /// <summary>
    /// Plays <paramref name="pattern"/> on the haptic motor of a device, for example to confirm
    /// that a long press ran a different action than a tap, or to signal an alarm. While a command
    /// runs because of a button press, the device the button is on vibrates; a call from the
    /// plugin's own thread vibrates the device that enabled the plugin. Returns false when that
    /// device has no haptic motor or no device is connected. The host stops a running effect when
    /// the user lifts a finger from a touch button that has vibration enabled. The call does not
    /// block and does not depend on the user's vibration settings for touches. Safe to call from
    /// any thread. Added in SDK 1.38; on an older 1.x host the call throws
    /// <see cref="MissingMethodException"/>.
    /// </summary>
    bool Vibrate(HapticPattern pattern);

    /// <summary>
    /// Keyboard and mouse output through the host's input path, for example to send a shortcut
    /// to the focused application or type text. See <see cref="IPluginInput"/>. Added in SDK
    /// 1.39; on an older 1.x host reading the property throws <see cref="MissingMethodException"/>.
    /// </summary>
    IPluginInput Input { get; }
}
