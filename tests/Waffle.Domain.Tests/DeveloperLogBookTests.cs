using Waffle.Domain.UseCases;
using Waffle.PortFakes;

namespace Waffle.Domain.Tests;

/// <summary>
/// 개발자 로그의 규칙 — 개발자 모드를 켠 동안만 남기고, 최근 줄만 두고, 끄면 지운다. 켠 동안 남은 로그는 모드가 꺼진 채 다시 읽을 때
/// 지운다.
/// </summary>
public class DeveloperLogBookTests
{
    private static DeveloperLogEntry[] Entries(params string[] messages) =>
        [.. messages.Select(message => new DeveloperLogEntry(DateTimeOffset.MinValue, message))];

    private static FakeSettings Settings(bool? developerMode = null)
    {
        var settings = new FakeSettings();
        if (developerMode is { } on)
        {
            settings.SetBool(Setting.DeveloperMode, on);
        }
        return settings;
    }

    [Fact]
    public void DeveloperModeIsOffUntilTurnedOn() =>
        Assert.False(new DeveloperLogBook(new FakeDeveloperLogStore(), Settings()).IsRecording);

    [Fact]
    public void NothingIsKeptWhileOff()
    {
        var store = new FakeDeveloperLogStore();
        var book = new DeveloperLogBook(store, Settings());

        book.Append(Entries("dropped"));

        Assert.Empty(store.Stored);
        Assert.Null(store.LastLimit);
    }

    [Fact]
    public void LinesAreKeptWhileOnUpToTheCapacity()
    {
        var store = new FakeDeveloperLogStore();
        var book = new DeveloperLogBook(store, Settings(developerMode: true), capacity: 2);

        book.Append(Entries("1", "2", "3"));

        Assert.Equal(["2", "3"], store.Stored.Select(entry => entry.Message));
        Assert.Equal(2, store.LastLimit);
        Assert.Equal(10_000, new DeveloperLogBook(store, Settings()).Capacity);
    }

    [Fact]
    public void TurningItOffDeletesWhatWasKept()
    {
        var store = new FakeDeveloperLogStore(Entries("kept"));
        var settings = Settings(developerMode: true);
        var book = new DeveloperLogBook(store, settings);

        book.SetRecording(false);

        Assert.False(settings.GetBool(Setting.DeveloperMode));
        Assert.Empty(store.Stored);

        book.SetRecording(true);
        Assert.True(book.IsRecording);
    }

    /// <summary>가져오기나 초기화는 스위치를 거치지 않고 개발자 모드를 끈다 — 다음에 읽을 때 남은 로그를 지운다.</summary>
    [Fact]
    public void ALogLeftWithDeveloperModeOffGoesWhenRead()
    {
        var store = new FakeDeveloperLogStore(Entries("left"));
        var book = new DeveloperLogBook(store, Settings());

        Assert.Empty(book.Load());
        Assert.Empty(store.Stored);
    }

    [Fact]
    public void ReadingHandsTheLatestLines()
    {
        var store = new FakeDeveloperLogStore(Entries("1", "2", "3"));
        var book = new DeveloperLogBook(store, Settings(developerMode: true), capacity: 2);

        Assert.Equal(["2", "3"], book.Load().Select(entry => entry.Message));
    }
}
