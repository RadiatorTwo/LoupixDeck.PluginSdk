namespace LoupixDeck.PluginSdk;

/// <summary>
/// A command with a parameter whose fields the command decides at runtime, such as a list of
/// scenes it reads from an application or a field that only appears once a checkbox is ticked.
/// Declare the parameter with <see cref="CommandParameter.IsForm"/> set; the host then calls
/// <see cref="GetForm"/> when the user opens the command in the editor and
/// <see cref="FormValueChanged"/> after every edit of a field, and draws the fields each call
/// returns. The values the user entered are stored with the command as the parameter's JSON
/// value and reach <see cref="IPluginCommand.Execute"/> like any other parameter.
///
/// Both methods run off the UI thread and the host waits for them with a timeout, so answer
/// quickly; a failure or a timeout leaves the form as it was.
/// Added in SDK 1.39. An older host never calls the interface.
/// </summary>
public interface IParameterFormCommand : IPluginCommand
{
    /// <summary>
    /// Describes the form for the values in <paramref name="request"/>. Return null when the
    /// command has no form for these parameters; the host then hides the parameter.
    /// </summary>
    Task<ParameterForm?> GetForm(ParameterFormRequest request);

    /// <summary>
    /// Called after the user changed the field <paramref name="fieldName"/>;
    /// <paramref name="request"/> already holds the new value. Return the form as it should look
    /// now, for example with new choices for a dependent list. Returns the result of
    /// <see cref="GetForm"/> by default.
    /// </summary>
    Task<ParameterForm?> FormValueChanged(ParameterFormRequest request, string fieldName) => GetForm(request);
}
