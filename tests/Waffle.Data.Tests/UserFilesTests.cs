using Waffle.Domain;

namespace Waffle.Data.Tests;

/// <summary>쓰지 못한 까닭은 문장이 아니라 값으로 — 권한 없음(읽기 전용도) · 디스크가 참 · 그 밖.</summary>
public class UserFilesTests : InFolder
{
    [Fact]
    public void AFailedWriteIsReadAsItsReason()
    {
        Assert.Equal(FileWriteFailure.NoPermission, UserFiles.Failure(new UnauthorizedAccessException()));
        Assert.Equal(FileWriteFailure.OutOfSpace, UserFiles.Failure(new IOException("full", unchecked((int)0x80070070))));
        Assert.Equal(FileWriteFailure.OutOfSpace, UserFiles.Failure(new IOException("full", unchecked((int)0x80070027))));
        Assert.Equal(FileWriteFailure.Other, UserFiles.Failure(new IOException("sharing", unchecked((int)0x80070020))));
    }

    [Fact]
    public async Task AReadOnlyFileIsNoPermission()
    {
        Directory.CreateDirectory(Folder);
        var path = Path.Combine(Folder, "settings.json");
        System.IO.File.WriteAllText(path, "{}");
        System.IO.File.SetAttributes(path, FileAttributes.ReadOnly);
        try
        {
            Assert.Equal(FileWriteFailure.NoPermission, await new UserFiles().WriteAsync(path, "{ }"));
        }
        finally
        {
            System.IO.File.SetAttributes(path, FileAttributes.Normal);
        }
        Assert.Null(await new UserFiles().WriteAsync(path, "{ }"));
    }
}
