using System.Diagnostics;

namespace Waffle.Data.Tests;

/// <summary>
/// 패널 머리글의 앱 이름 — 꾸러미 앱은 시작 메뉴가 부르는 이름(메모장)을 먼저 쓴다. 꾸러미가 아닌 프로세스에는 그 이름이 없다.
/// </summary>
public class Win32AppsTests
{
    [Fact]
    public void AProcessThatIsNotPackagedHasNoPackagedName()
    {
        Assert.Null(Win32Apps.PackagedName((uint)Environment.ProcessId));
    }

    [Fact]
    public void AProcessThatIsGoneHasNoPackagedName()
    {
        using var process = Process.Start(new ProcessStartInfo("cmd.exe", "/c exit") { CreateNoWindow = true })!;
        process.WaitForExit();
        Assert.Null(Win32Apps.PackagedName((uint)process.Id));
    }
}
