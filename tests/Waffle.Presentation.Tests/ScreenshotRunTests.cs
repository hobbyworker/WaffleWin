#if DEBUG
namespace Waffle.Presentation.Tests;

/// <summary>디버그 화면 찍기 — 창 이름을 읽는 법과 여는 순서 · 기다림 · 저장 · 끝.</summary>
public class ScreenshotRunTests
{
    [Fact]
    public void TheWindowIsReadFromItsName()
    {
        Assert.Equal(new ScreenshotTarget.Panel(false), ScreenshotTarget.Of("panel"));
        Assert.Equal(new ScreenshotTarget.Panel(true), ScreenshotTarget.Of("panel:unfolded"));
        Assert.Equal(new ScreenshotTarget.Log(), ScreenshotTarget.Of("log"));
        Assert.Equal(new ScreenshotTarget.Settings("about", null), ScreenshotTarget.Of("settings:about"));
        Assert.Equal(new ScreenshotTarget.Settings("general", "reset"), ScreenshotTarget.Of("settings:general:reset"));
        Assert.Equal(new ScreenshotTarget.Settings(null, null), ScreenshotTarget.Of("settings"));
    }

    [Fact]
    public void AnUnaskedRunIsGeneralAfterASecondAndAHalf()
    {
        Assert.Equal(new ScreenshotRequest("a.png", new ScreenshotTarget.Settings("general", null), TimeSpan.FromMilliseconds(1500)),
                     ScreenshotRequest.Asked("a.png", null, null));
        Assert.Equal(TimeSpan.FromMilliseconds(1500), ScreenshotRequest.Asked("a.png", "log", "soon").Delay);
        Assert.Equal(TimeSpan.FromMilliseconds(300), ScreenshotRequest.Asked("a.png", "log", "300").Delay);
    }

    [Fact]
    public async Task ASettingsDialogOpensOverItsPaneAndThePictureIsSaved()
    {
        var steps = new List<string>();
        var windows = new FakeScreenshotWindows(steps);
        await ScreenshotRun.RunAsync(
            ScreenshotRequest.Asked("a.png", "settings:general:reset", "200"), windows,
            delay =>
            {
                steps.Add($"wait {delay.TotalMilliseconds}");
                return Task.CompletedTask;
            },
            (path, png) =>
            {
                steps.Add($"save {path} {png.Length}");
                return Task.CompletedTask;
            },
            () => steps.Add("display on"), () => steps.Add("done"));
        Assert.Equal(["display on", "wait 500", "settings general", "wait 600", "dialog reset", "wait 200", "take", "save a.png 3", "done"],
                     steps);
    }

    [Fact]
    public async Task AnUnfoldedPanelIsFoldedBackAfterward()
    {
        var steps = new List<string>();
        await ScreenshotRun.RunAsync(
            ScreenshotRequest.Asked("a.png", "panel:unfolded", "0"), new FakeScreenshotWindows(steps), _ => Task.CompletedTask,
            (_, _) => Task.CompletedTask, () => { }, () => steps.Add("done"));
        Assert.Equal(["panel True", "take", "fold", "done"], steps);
    }

    /// <summary>열린 창이 없으면 찍지 않고 끝낸다.</summary>
    [Fact]
    public async Task NoWindowNoPicture()
    {
        var steps = new List<string>();
        await ScreenshotRun.RunAsync(
            ScreenshotRequest.Asked("a.png", "log", "0"), new FakeScreenshotWindows(steps, opens: false), _ => Task.CompletedTask,
            (_, _) =>
            {
                steps.Add("save");
                return Task.CompletedTask;
            },
            () => { }, () => steps.Add("done"));
        Assert.Equal(["log", "done"], steps);
    }

    private sealed class FakeScreenshotWindows(List<string> steps, bool opens = true) : IScreenshotWindows
    {
        public Func<Task<byte[]>>? ShowPanel(bool unfolded) => Opened($"panel {unfolded}");

        public void FoldPanel() => steps.Add("fold");

        public Func<Task<byte[]>>? OpenLog() => Opened("log");

        public Func<Task<byte[]>>? OpenSettings(string? pane) => Opened($"settings {pane}");

        public void OpenDialog(string dialog) => steps.Add($"dialog {dialog}");

        private Func<Task<byte[]>>? Opened(string step)
        {
            steps.Add(step);
            return opens ? Take : null;
        }

        private Task<byte[]> Take()
        {
            steps.Add("take");
            return Task.FromResult(new byte[3]);
        }
    }
}
#endif
