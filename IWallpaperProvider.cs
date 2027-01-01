namespace LoupixDeck.PluginSdk;

/// <summary>
/// A plugin-supplied, discoverable source for the animated background of a touch page. The user picks
/// one in the page's wallpaper settings; the host then plays it behind the keys, which stay visible and
/// work as usual.
///
/// The provider itself is a stateless descriptor + factory. The host calls <see cref="CreateRenderer"/>
/// every time it starts the wallpaper: per device and display size, so two decks showing the same
/// wallpaper have a renderer each, and again when the user comes back to the page.
///
/// The frames come from an ordinary <see cref="IFullDisplayRenderer"/>, so one scene can serve as a
/// wallpaper and as a screensaver (<see cref="IScreensaverProvider"/>). The host treats it differently
/// from a full-display takeover in these points:
/// <list type="bullet">
///   <item><see cref="IFullDisplayRenderer.OnStart"/>, <see cref="IFullDisplayRenderer.RenderFrame"/> and
///     <see cref="IFullDisplayRenderer.OnStop"/> are called one after the other on a thread of their own.
///     A frame is rendered while the previous one is sent to the device, so
///     <see cref="IFullDisplayRenderer.RenderFrame"/> may use the whole frame time to draw.</item>
///   <item>The buffer does not hold the previous frame. Write the whole picture every time.</item>
///   <item>Time stands still while the wallpaper is not shown (an open folder, the screensaver, a device
///     that is off): <see cref="FullDisplayFrameContext.Elapsed"/> counts only the time it played, and
///     <see cref="FullDisplayFrameContext.Delta"/> is at most 250 ms.</item>
///   <item>A <see cref="IFullDisplayRenderer.OnStart"/> that throws, or a
///     <see cref="IFullDisplayRenderer.RenderFrame"/> that throws three times in a row, ends the
///     wallpaper. The page then shows the image, clip or generated background it had before.</item>
/// </list>
/// Return <see cref="FullDisplayFrameResult.Skip"/> while the picture does not change: nothing is sent to
/// the device then.
///
/// Added in SDK 1.41. This is an independent, optional interface. Existing plugins neither implement nor
/// reference it and are unaffected.
/// </summary>
public interface IWallpaperProvider
{
    /// <summary>Stable, unique id persisted in the host config. Recommended form:
    /// <c>"{pluginId}.{name}"</c> to avoid collisions across plugins. A page referring to an id that no
    /// longer resolves shows the background it had before.</summary>
    string Id { get; }

    /// <summary>Human-readable label shown in the wallpaper settings.</summary>
    string Title { get; }

    /// <summary>
    /// Creates a fresh renderer. The display size arrives in <see cref="IFullDisplayRenderer.OnStart"/>.
    /// The host also creates a short-lived one to draw a preview picture. Return quickly and do the
    /// loading in <see cref="IFullDisplayRenderer.OnStart"/>, because this may be called on the UI
    /// thread. Return <c>null</c> to decline; the page then shows the background it had before.
    /// </summary>
    IFullDisplayRenderer? CreateRenderer();
}
