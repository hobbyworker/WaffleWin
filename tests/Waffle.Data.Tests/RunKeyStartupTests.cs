using Microsoft.Win32;

namespace Waffle.Data.Tests;

/// <summary>
/// 로그인 때 시작 — Run 키의 값 하나. 테스트는 테스트가 만든 HKCU 아래의 키에서 켜고 끈다. 작업 관리자가 끈 것(StartupApproved 의 홀수 첫
/// 바이트)은 꺼짐으로 읽고, 켜면 그것도 풀린다. 끄면 두 값을 다 지운다 — 앱을 지울 때 남는 것이 없게. 실제 위치는 상수의 값만 본다.
/// </summary>
public sealed class RunKeyStartupTests : IDisposable
{
    private readonly string root = $@"Software\WaffleTests\{Guid.NewGuid():N}";

    private string RunKey => root + @"\Run";

    private string ApprovedKey => root + @"\StartupApproved\Run";

    public void Dispose()
    {
        Registry.CurrentUser.DeleteSubKeyTree(root, throwOnMissingSubKey: false);
        // 다른 테스트가 아직 쓰고 있으면 비어 있지 않아 남는다 — 비었을 때만 지운다.
        try
        {
            Registry.CurrentUser.DeleteSubKey(@"Software\WaffleTests", throwOnMissingSubKey: false);
        }
        catch (InvalidOperationException)
        {
        }
    }

    private RunKeyStartup Startup() => new(RunKey, ApprovedKey, "Waffle", @"C:\Program Files\Waffle\Waffle.exe");

    [Fact]
    public async Task OnWritesTheValueAndOffRemovesIt()
    {
        var startup = Startup();
        Assert.False(startup.IsEnabled);

        Assert.True(await startup.SetEnabledAsync(true));
        using (var run = Registry.CurrentUser.OpenSubKey(RunKey))
        {
            Assert.Equal(@"""C:\Program Files\Waffle\Waffle.exe"" --background", run?.GetValue("Waffle"));
        }

        Assert.False(await startup.SetEnabledAsync(false));
        using (var run = Registry.CurrentUser.OpenSubKey(RunKey))
        {
            Assert.Null(run?.GetValue("Waffle"));
        }
    }

    [Fact]
    public async Task TaskManagersOffIsReadAndTurningOnClearsIt()
    {
        var startup = Startup();
        await startup.SetEnabledAsync(true);
        using (var approved = Registry.CurrentUser.CreateSubKey(ApprovedKey))
        {
            approved.SetValue("Waffle", new byte[] { 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, RegistryValueKind.Binary);
        }
        Assert.False(startup.IsEnabled);

        Assert.True(await startup.SetEnabledAsync(true));
        using var cleared = Registry.CurrentUser.OpenSubKey(ApprovedKey);
        Assert.Null(cleared?.GetValue("Waffle"));
    }

    [Fact]
    public async Task TurningOffLeavesNeitherValue()
    {
        var startup = Startup();
        await startup.SetEnabledAsync(true);
        using (var approved = Registry.CurrentUser.CreateSubKey(ApprovedKey))
        {
            approved.SetValue("Waffle", new byte[] { 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, RegistryValueKind.Binary);
        }

        Assert.False(await startup.SetEnabledAsync(false));
        using var run = Registry.CurrentUser.OpenSubKey(RunKey);
        using var cleared = Registry.CurrentUser.OpenSubKey(ApprovedKey);
        Assert.Null(run?.GetValue("Waffle"));
        Assert.Null(cleared?.GetValue("Waffle"));
    }

    [Fact]
    public void TheRealPlacesAreTheUsersRunKeyAndTaskManagersSwitch()
    {
        Assert.Equal(@"Software\Microsoft\Windows\CurrentVersion\Run", RunKeyStartup.UserRunKey);
        Assert.Equal(@"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run", RunKeyStartup.UserApprovedKey);
    }
}
