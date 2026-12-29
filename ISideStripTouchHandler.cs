namespace LoupixDeck.PluginSdk;

/// <summary>Where a <see cref="StripTouch"/> is in its lifetime.</summary>
public enum StripTouchPhase
{
    /// <summary>The finger went down on the strip.</summary>
    Start,

    /// <summary>The finger moved while it stayed down.</summary>
    Move,

    /// <summary>The finger lifted.</summary>
    End,

    /// <summary>The host took the touch away before the finger lifted: the strip changed its owner
    /// (page change, folder, takeover, device off), or a second finger landed on the same strip.
    /// No further frame of this touch follows.</summary>
    Cancel
}

/// <summary>
/// One touch frame on a side display strip.
/// </summary>
/// <param name="Phase">Whether the finger went down, moved, lifted or was taken away.</param>
/// <param name="Side">The strip the touch began on.</param>
/// <param name="X">Horizontal position in strip space, from 0 to the strip width minus 1 (the same
/// space <see cref="ISideStripSession.RenderStrip"/> draws in). A finger that has left the strip
/// reports the nearest edge.</param>
/// <param name="Y">Vertical position in strip space, from 0 (top) to the strip height minus 1. A
/// finger that has left the strip reports the nearest edge.</param>
/// <param name="Id">The firmware's id for the finger. All frames of one touch carry the same id.</param>
/// <remarks>Added in SDK 1.40.0.</remarks>
public readonly record struct StripTouch(StripTouchPhase Phase, StripSide Side, int X, int Y, int Id);

/// <summary>
/// Optional capability of a side-strip session: it follows a finger along the strip instead of only
/// learning about a tap or a swipe once the finger has lifted. Implement it on the session next to
/// <see cref="ISideStripSession"/>, for a strip in plugin-override mode
/// (<see cref="ISideStripProvider"/>) or the strip of a folder (<see cref="IFolderSideStripProvider"/>).
/// </summary>
/// <remarks>
/// <para>The host offers every frame of a touch that began on the strip to the session before its own
/// gestures. Returning <c>true</c> from <see cref="OnStripTouch"/> for a
/// <see cref="StripTouchPhase.Start"/> or <see cref="StripTouchPhase.Move"/> frame claims the touch:
/// the host then raises no <see cref="ISideStripSession.OnStripTapped"/> and no
/// <see cref="ISideStripSession.OnStripSwiped"/> for it, keeps delivering its frames when the finger
/// slides off the strip, and presses no key the finger slides onto. A touch nobody claims behaves as
/// before; its frames are still offered, so a session may claim it later, for example once the
/// finger has travelled far enough to be a drag.</para>
/// <para>Every touch that was offered with <see cref="StripTouchPhase.Start"/> ends with exactly one
/// <see cref="StripTouchPhase.End"/> or <see cref="StripTouchPhase.Cancel"/>. The host cancels a
/// touch before it disposes the session. It follows one touch per strip: a second finger on the same
/// strip cancels the first.</para>
/// <para>The session of a strip in segmented mode is not asked: there a drag pages the dials. Frames
/// arrive at the rate the device reports them, on the device input thread;
/// <see cref="StripTouchPhase.Cancel"/> may arrive on another thread. Keep the method fast and free
/// of blocking work.</para>
/// <para>Added in SDK 1.40.0. An older host does not know the interface and never calls it; check
/// <see cref="SdkInfo.Version"/> when the plugin depends on it.</para>
/// </remarks>
public interface ISideStripTouchHandler
{
    /// <summary>A touch frame on the strip this session drives.</summary>
    /// <param name="touch">Phase, strip, position and finger id.</param>
    /// <returns><c>true</c> to claim the touch from this frame on. The value is ignored for
    /// <see cref="StripTouchPhase.End"/> and <see cref="StripTouchPhase.Cancel"/>.</returns>
    bool OnStripTouch(StripTouch touch);
}
