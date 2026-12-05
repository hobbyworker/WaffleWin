using System.Reflection;

namespace Waffle.Data;

/// <summary>
/// What the build puts in the app: the files next to its executable — its pictures, and the licenses of what it carries —
/// and the values it puts in an assembly.
/// </summary>
public static class AppBundle
{
    /// <summary>A value the build put in <paramref name="assembly"/> (<c>AssemblyMetadata</c>), or null.</summary>
    public static string? Metadata(Assembly assembly, string key) =>
        assembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(item => item.Key == key)?.Value;

    /// <summary>A file in Assets, or null when the build has none (no brand icon).</summary>
    public static string? Asset(string name) =>
        Path.Combine(AppContext.BaseDirectory, "Assets", name) is var path && File.Exists(path) ? path : null;

    /// <summary>
    /// The licenses in Licenses\*.txt, each made into <typeparamref name="T"/> by <paramref name="notice"/> from its name,
    /// where it comes from and its license text — a file's first line, its second and the rest. In the order the folder
    /// gives them; none when there's no such folder.
    /// </summary>
    public static IReadOnlyList<T> Licenses<T>(Func<string, string, string, T> notice)
    {
        var licenses = new List<T>();
        try
        {
            foreach (var file in Directory.EnumerateFiles(Path.Combine(AppContext.BaseDirectory, "Licenses"), "*.txt"))
            {
                var parts = File.ReadAllText(file).Split('\n', 3);
                if (parts.Length == 3)
                {
                    licenses.Add(notice(parts[0].Trim(), parts[1].Trim(), parts[2].Trim()));
                }
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
        }
        return licenses;
    }
}
