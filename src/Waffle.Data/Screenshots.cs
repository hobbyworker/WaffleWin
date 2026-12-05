#if DEBUG
using System.Runtime.InteropServices;

namespace Waffle.Data;

/// <summary>Where the debug screenshots of the windows go (debug builds): the file, and the display kept on meanwhile.</summary>
public static partial class Screenshots
{
    private const uint EsContinuous = 0x80000000;
    private const uint EsDisplayRequired = 0x00000002;

    /// <summary>Writes <paramref name="png"/> to <paramref name="path"/>, its folder made if there is none.</summary>
    public static async Task SaveAsync(string path, byte[] png)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        await File.WriteAllBytesAsync(path, png);
    }

    /// <summary>A display the system turned off for being idle shows nothing — this keeps it on.</summary>
    public static void KeepDisplayOn() => _ = SetThreadExecutionState(EsContinuous | EsDisplayRequired);

    [LibraryImport("kernel32.dll")]
    private static partial uint SetThreadExecutionState(uint flags);
}
#endif
