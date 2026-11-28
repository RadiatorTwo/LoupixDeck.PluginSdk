namespace LoupixDeck.PluginSdk;

/// <summary>
/// Haptic effect a plugin can play on the active device through
/// <see cref="IPluginHost.Vibrate"/>. The host maps each value to an effect of the device's
/// haptic motor, so a plugin never sends raw effect ids. Added in SDK 1.38.
/// </summary>
public enum HapticPattern
{
    /// <summary>One strong click. A good default to confirm an action.</summary>
    Click = 0,

    /// <summary>One soft click, for frequent or minor feedback.</summary>
    SoftClick = 1,

    /// <summary>One short, sharp click.</summary>
    SharpClick = 2,

    /// <summary>Two clicks in quick succession, for example to confirm a long press.</summary>
    DoubleClick = 3,

    /// <summary>Three clicks in quick succession.</summary>
    TripleClick = 4,

    /// <summary>A short, strong buzz.</summary>
    Buzz = 5,

    /// <summary>An alert of about 750 ms, for example when a timer runs out.</summary>
    Alert = 6,

    /// <summary>An alert of about one second.</summary>
    LongAlert = 7,

    /// <summary>A vibration that grows stronger.</summary>
    RampUp = 8,

    /// <summary>A vibration that fades out.</summary>
    RampDown = 9,
}
