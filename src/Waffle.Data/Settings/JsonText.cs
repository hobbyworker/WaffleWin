using System.Text.Encodings.Web;
using System.Text.Json;

namespace Waffle.Data;

/// <summary>
/// How the JSON that people read and edit is written — the settings file, an exported copy, the lists kept in them:
/// letters and signs as they are ("Ctrl+Alt+G", "격자"), only quotes, backslashes and control characters escaped. These
/// files never go into a web page, which is what the default escaping guards against. Each call makes new options: they
/// can be changed until first used and cache type information, so the instance that writes keeps its own.
/// </summary>
internal static class JsonText
{
    public static JsonSerializerOptions Compact() => new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    public static JsonSerializerOptions Indented() =>
        new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, WriteIndented = true };
}
