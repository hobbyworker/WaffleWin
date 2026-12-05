using Waffle.Domain;

namespace Waffle.Data;

/// <summary>Files the user picked — the settings file Export writes and Import reads.</summary>
public sealed class UserFiles : IUserFiles
{
    /// <summary>ERROR_HANDLE_DISK_FULL and ERROR_DISK_FULL, as the HRESULT of an <see cref="IOException"/>.</summary>
    private static readonly IReadOnlyList<int> DiskFull = [unchecked((int)0x80070027), unchecked((int)0x80070070)];

    public async Task<FileWriteFailure?> WriteAsync(string path, string text)
    {
        try
        {
            await File.WriteAllTextAsync(path, text);
            return null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return Failure(exception);
        }
    }

    /// <summary>What a write's exception means: no permission (a read-only file or place too), a full disk, or else.</summary>
    internal static FileWriteFailure Failure(Exception exception) => exception switch
    {
        UnauthorizedAccessException => FileWriteFailure.NoPermission,
        IOException io when DiskFull.Contains(io.HResult) => FileWriteFailure.OutOfSpace,
        _ => FileWriteFailure.Other,
    };

    public async Task<string?> ReadAsync(string path)
    {
        try
        {
            return await File.ReadAllTextAsync(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
