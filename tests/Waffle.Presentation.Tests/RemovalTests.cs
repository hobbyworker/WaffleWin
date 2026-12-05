namespace Waffle.Presentation.Tests;

/// <summary>설치기가 앱을 지우기 전 — 로그인 때 시작을 끈다(없는 프로그램을 가리키는 시작 항목이 남지 않게). 설정은 남는다.</summary>
public class RemovalTests
{
    [Fact]
    public async Task StartingAtSignInGoesWithTheApp()
    {
        var startup = new FakeStartup { IsEnabled = true };

        await Removal.BeforeAsync(new LaunchAtLogin(startup));

        Assert.False(startup.IsEnabled);
    }

    [Fact]
    public async Task ABuildWithoutItHasNothingToDo() => await Removal.BeforeAsync(null);
}
