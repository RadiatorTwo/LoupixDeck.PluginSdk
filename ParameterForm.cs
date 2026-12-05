using System.Globalization;
using System.Text.Json;

namespace LoupixDeck.PluginSdk;

/// <summary>The fields of a form parameter (see <see cref="IParameterFormCommand"/>). Added in SDK 1.39.</summary>
public sealed class ParameterForm
{
    /// <summary>The fields, top to bottom.</summary>
    public IReadOnlyList<FormField> Fields { get; init; } = [];
}

/// <summary>How the host draws a <see cref="FormField"/>. Added in SDK 1.39.</summary>
public enum FormFieldKind
{
    /// <summary>A single line of text.</summary>
    Text,

    /// <summary>A whole number. <see cref="FormField.Minimum"/> and <see cref="FormField.Maximum"/> bound it when set.</summary>
    Integer,

    /// <summary>A decimal number, stored with a dot as separator.</summary>
    Number,

    /// <summary>One of <see cref="FormField.Choices"/>; the value is the chosen <see cref="FormChoice.Value"/>.</summary>
    Choice,

    /// <summary>A checkbox; the value is <c>true</c> or <c>false</c>.</summary>
    Check,

    /// <summary>A slider from <see cref="FormField.Minimum"/> to <see cref="FormField.Maximum"/> in steps of <see cref="FormField.Step"/>.</summary>
    Slider,

    /// <summary>A key combination the user records, written the way <see cref="IPluginInput.SendKeyCombination"/> takes it.</summary>
    Key,

    /// <summary>A path to a file the user picks.</summary>
    File,

    /// <summary>A path to a folder the user picks.</summary>
    Directory,
}

/// <summary>One choice of a <see cref="FormFieldKind.Choice"/> field. Added in SDK 1.39.</summary>
/// <param name="Value">What is stored when the choice is picked.</param>
/// <param name="Label">What the user sees.</param>
public sealed record FormChoice(string Value, string Label);

/// <summary>One field of a <see cref="ParameterForm"/>. Added in SDK 1.39.</summary>
public sealed class FormField
{
    /// <summary>Key of the field in the stored values. Keep it stable: saved commands refer to it.</summary>
    public required string Name { get; init; }

    /// <summary>Label shown next to the field.</summary>
    public required string Label { get; init; }

    public FormFieldKind Kind { get; init; } = FormFieldKind.Text;

    /// <summary>Optional help text shown with the field.</summary>
    public string? Description { get; init; }

    /// <summary>Optional hint shown in an empty text field.</summary>
    public string? Placeholder { get; init; }

    /// <summary>When true the host marks the field as one the user must fill in.</summary>
    public bool Required { get; init; }

    /// <summary>When false the field is shown but cannot be edited.</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>
    /// The value the field shows, or null to keep the value the user entered. Set it to fill in a
    /// default or to change a value in answer to another field.
    /// </summary>
    public string? Value { get; init; }

    /// <summary>The choices of a <see cref="FormFieldKind.Choice"/> field.</summary>
    public IReadOnlyList<FormChoice> Choices { get; init; } = [];

    /// <summary>Lower bound of a number or slider; null for none.</summary>
    public double? Minimum { get; init; }

    /// <summary>Upper bound of a number or slider; null for none.</summary>
    public double? Maximum { get; init; }

    /// <summary>Step of a number or slider; null means 1.</summary>
    public double? Step { get; init; }
}

/// <summary>What the host hands to <see cref="IParameterFormCommand"/>. Added in SDK 1.39.</summary>
public sealed class ParameterFormRequest
{
    /// <summary>
    /// All positional parameters of the command as currently entered, the form parameter
    /// included (as its JSON), in the order of <see cref="CommandDescriptor.Parameters"/>.
    /// </summary>
    public required string[] Parameters { get; init; }

    /// <summary>Name of the form parameter the request is about.</summary>
    public required string ParameterName { get; init; }

    /// <summary>The form's current values by field name; empty when nothing is set yet.</summary>
    public required IReadOnlyDictionary<string, string> Values { get; init; }
}

/// <summary>Reads and writes the JSON value of a form parameter. Added in SDK 1.39.</summary>
public static class ParameterFormValues
{
    /// <summary>
    /// The values stored in <paramref name="json"/>. Returns an empty map for an empty or
    /// malformed value, so a hand-edited command never throws. Numbers and booleans in the JSON
    /// are read as their invariant text.
    /// </summary>
    public static IReadOnlyDictionary<string, string> Parse(string? json)
    {
        Dictionary<string, string> values = new(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(json))
            return values;

        try
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return values;

            foreach (JsonProperty property in doc.RootElement.EnumerateObject())
            {
                values[property.Name] = property.Value.ValueKind switch
                {
                    JsonValueKind.String => property.Value.GetString() ?? "",
                    JsonValueKind.True => "true",
                    JsonValueKind.False => "false",
                    JsonValueKind.Number => property.Value.GetDouble().ToString(CultureInfo.InvariantCulture),
                    _ => property.Value.GetRawText(),
                };
            }
        }
        catch (JsonException)
        {
            values.Clear();
        }

        return values;
    }

    /// <summary>The JSON value for <paramref name="values"/>; empty text when there are none.</summary>
    public static string Format(IReadOnlyDictionary<string, string> values) =>
        values.Count == 0 ? "" : JsonSerializer.Serialize(values);
}
