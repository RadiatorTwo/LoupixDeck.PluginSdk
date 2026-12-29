namespace LoupixDeck.PluginSdk;

/// <summary>
/// Plugin-supplied controller for the global exclusive mode. While a provider
/// is active, the host suppresses normal page-mappings, freezes the folder
/// navigation, and routes the hardware input of the active device to this
/// provider. Use it for device takeovers like a telemetry HUD or a
/// game-specific overlay; for sub-navigation prefer <see cref="IFolderProvider"/>.
/// </summary>
/// <remarks>
/// The takeover does not have to cover the whole device: <see cref="Scope"/> declares
/// which control categories are overridden. Controls outside the scope keep their
/// normal page assignments, and this provider's input callbacks never fire for them.
/// </remarks>
public interface IExclusiveModeProvider
{
    /// <summary>Title shown by the host (e.g. on a status overlay).</summary>
    string Title { get; }

    /// <summary>Called once when the host has accepted the exclusive request.</summary>
    void OnEnter();

    /// <summary>Called once when the provider is released (manually or by shutdown).</summary>
    void OnExit();

    /// <summary>Current touch-slot content (up to the active device's slot count).
    /// Slots not returned are cleared to black by the host. Entries for slots outside
    /// <see cref="Scope"/> are ignored — those slots keep their normal page content.</summary>
    IReadOnlyList<FolderEntry> BuildTouchEntries();

    /// <summary>A simple (hardware) button was pressed. Index is zero-based.
    /// Only raised while <see cref="Scope"/> contains
    /// <see cref="ExclusiveControlScope.SimpleButtons"/>.</summary>
    void OnSimpleButtonPressed(int index);

    /// <summary>A touch slot was tapped. Index is the slot index. Only raised while
    /// <see cref="Scope"/> contains <see cref="ExclusiveControlScope.TouchButtons"/>
    /// (grid slots) resp. <see cref="ExclusiveControlScope.SideDisplays"/> (strip slots).</summary>
    void OnTouchPressed(int slotIndex);

    /// <summary>A rotary encoder was pressed. Only raised while <see cref="Scope"/>
    /// contains <see cref="ExclusiveControlScope.RotaryPress"/>. The Loupedeck CT wheel
    /// reports index 6 and follows the rule in <see cref="WheelFollowsRotaryScope"/>.</summary>
    void OnRotaryPressed(int index);

    /// <summary>A rotary encoder turned. <paramref name="delta"/> is positive for
    /// clockwise / right and negative for counter-clockwise / left. Only raised while
    /// <see cref="Scope"/> contains <see cref="ExclusiveControlScope.RotaryTurn"/>. The Loupedeck CT
    /// wheel reports index 6 and follows the rule in <see cref="WheelFollowsRotaryScope"/>.</summary>
    void OnRotated(int index, int delta);

    /// <summary>Raised when the touch entries (or their displayed data) changed
    /// and the host must redraw the slots. Also the "re-evaluate now" signal after
    /// <see cref="Scope"/> changed.</summary>
    event EventHandler EntriesChanged;

    /// <summary>
    /// Which device controls this provider overrides. Controls outside the scope keep
    /// their normal page assignments — their commands still run, plugin side strips keep
    /// rendering, page swipes keep working. Defaults to <see cref="ExclusiveControlScope.All"/>,
    /// the whole-device takeover that exclusive mode always performed.
    /// </summary>
    /// <remarks>
    /// The host re-reads this property on every input and every redraw and never caches it,
    /// so a provider may change what it overrides while running (e.g. per mode or state).
    /// Raise <see cref="EntriesChanged"/> afterwards to make the host repaint immediately;
    /// input routing follows the new value without it.
    /// </remarks>
    ExclusiveControlScope Scope => ExclusiveControlScope.All;

    /// <summary>
    /// How the host should push this provider's frames to the device. Defaults to
    /// <see cref="ExclusiveRenderMode.FullScreen"/> (one composited blit + DRAW).
    /// Override to opt into per-tile strategies — e.g. <see cref="ExclusiveRenderMode.DirtyTiles"/>
    /// for a telemetry HUD that only changes a few slots per frame.
    /// </summary>
    ExclusiveRenderMode RenderMode => ExclusiveRenderMode.FullScreen;

    /// <summary>
    /// Target slot index for <see cref="ExclusiveRenderMode.SingleTile"/>. Ignored
    /// by every other mode. Defaults to slot 0.
    /// </summary>
    int SingleTileSlot => 0;

    /// <summary>
    /// Whether the Loupedeck CT wheel counts as a rotary for <see cref="ExclusiveControlScope.RotaryTurn"/>
    /// and <see cref="ExclusiveControlScope.RotaryPress"/>. <c>true</c> (the default) keeps the behaviour
    /// from before the wheel had its own flag: the rotary flags take the wheel along with the side dials.
    /// Return <c>false</c> to make the rotary flags cover the side dials only; the wheel is then taken
    /// only through <see cref="ExclusiveControlScope.Wheel"/>. A scope with
    /// <see cref="ExclusiveControlScope.Wheel"/> owns the wheel either way.
    /// </summary>
    /// <remarks>
    /// Added in SDK 1.32.0. Read on every input like <see cref="Scope"/>. An older host ignores the
    /// member and always treats the wheel as a rotary; check <see cref="SdkInfo.Version"/> when the
    /// provider depends on it.
    /// </remarks>
    bool WheelFollowsRotaryScope => true;

    /// <summary>
    /// Draws the Loupedeck CT's round wheel screen while this provider is active. The canvas is
    /// square (<see cref="IRenderCanvas.Width"/> equals <see cref="IRenderCanvas.Height"/>), only
    /// its inscribed circle is visible, and it is cleared to black before the call. Return
    /// <c>false</c> (the default) to leave the wheel to its normal page content. The host repaints
    /// the wheel when the provider enters and on <see cref="EntriesChanged"/>; it is never called
    /// on a device without a wheel screen.
    /// </summary>
    /// <remarks>
    /// Added in SDK 1.32.0. An older host ignores the member, so the wheel keeps its page content
    /// there; check <see cref="SdkInfo.Version"/> when the provider depends on it.
    /// </remarks>
    bool RenderWheel(IRenderCanvas canvas) => false;

    /// <summary>
    /// A touch frame on the Loupedeck CT's wheel screen while this provider owns the wheel's press
    /// (<see cref="ExclusiveControlScope.RotaryPress"/> under the rule in <see cref="WheelFollowsRotaryScope"/>,
    /// or <see cref="ExclusiveControlScope.Wheel"/>). Return <c>true</c> for any phase of a touch to claim
    /// it: the host then raises no <see cref="OnRotaryPressed"/> and no <see cref="OnWheelSwiped"/> for it.
    /// The default returns <c>false</c>, so a short tap still arrives as <see cref="OnRotaryPressed"/>.
    /// </summary>
    /// <remarks>
    /// Added in SDK 1.32.0. Runs on the device input thread; keep it fast. An older host never calls it.
    /// See <see cref="IWheelInputHandler"/> for the coordinate space and when input is withheld.
    /// </remarks>
    bool OnWheelTouch(WheelTouch touch) => false;

    /// <summary>
    /// A swipe across the Loupedeck CT's wheel screen in a touch this provider did not claim through
    /// <see cref="OnWheelTouch"/>, while it owns the wheel's press. The host's own swipe actions
    /// (workspace switch, wheel-mode menu) are always suppressed while it owns the wheel, so the
    /// return value only says whether the swipe was used. The default returns <c>false</c>.
    /// </summary>
    /// <remarks>Added in SDK 1.32.0. An older host never calls it.</remarks>
    bool OnWheelSwiped(WheelSwipeDirection direction) => false;

    /// <summary>
    /// A touch frame on a side display strip while this provider owns the strips
    /// (<see cref="ExclusiveControlScope.SideDisplays"/>). Return <c>true</c> for a
    /// <see cref="StripTouchPhase.Start"/> or <see cref="StripTouchPhase.Move"/> frame to claim the touch
    /// from that frame on: the host then raises no <see cref="OnTouchPressed"/> for it, keeps delivering
    /// its frames when the finger slides off the strip, and presses no key the finger slides onto. The
    /// default returns <c>false</c>, so a strip touch still arrives as <see cref="OnTouchPressed"/>.
    /// </summary>
    /// <remarks>
    /// <para>Every touch that was offered with <see cref="StripTouchPhase.Start"/> ends with exactly one
    /// <see cref="StripTouchPhase.End"/> or <see cref="StripTouchPhase.Cancel"/> while the provider stays
    /// active; when the provider is released, <see cref="OnExit"/> ends every touch and no frame
    /// follows it. The host follows one touch per strip. See <see cref="ISideStripTouchHandler"/> for
    /// the coordinate space and the threads the frames arrive on.</para>
    /// <para>Added in SDK 1.40.0. An older host never calls it.</para>
    /// </remarks>
    bool OnStripTouch(StripTouch touch) => false;
}
