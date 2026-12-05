namespace Waffle.Domain.Tests;

/// <summary>창이 어느 화면에 있는지, 다음 화면이 어디인지.</summary>
public class ScreenArrangementTests
{
    private static readonly IReadOnlyList<DisplayScreen> All = Displays.All;

    [Fact]
    public void AStraddlingWindowBelongsToTheScreenShowingMoreOfIt()
    {
        var window = new Rect(1700, 100, 600, 400);   // 220 on the primary, 380 on the right
        Assert.Equal("right", ScreenArrangement.ScreenContaining(window, All)?.Id);
    }

    [Fact]
    public void AnOffScreenWindowBelongsToTheNearestScreen()
    {
        var window = new Rect(500, 3000, 300, 200);
        Assert.Equal("primary", ScreenArrangement.ScreenContaining(window, All)?.Id);
    }

    [Fact]
    public void NextScreenGoesLeftToRightAndWraps()
    {
        Assert.Equal(["left", "primary", "right"], ScreenArrangement.Ordered(All).Select(screen => screen.Id));
        Assert.Equal("primary", ScreenArrangement.ScreenAfter("left", All)?.Id);
        Assert.Equal("right", ScreenArrangement.ScreenAfter("primary", All)?.Id);
        Assert.Equal("left", ScreenArrangement.ScreenAfter("right", All)?.Id);
        Assert.Null(ScreenArrangement.ScreenAfter("gone", All));
        Assert.Equal("primary", ScreenArrangement.ScreenAfter("primary", [Displays.Primary])?.Id);
    }

    [Fact]
    public void ThePointerPicksTheScreenUnderIt()
    {
        Assert.Equal("left", ScreenArrangement.ScreenContaining(new Point(-10, 500), All)?.Id);
        Assert.Equal("right", ScreenArrangement.ScreenContaining(new Point(2500, -300), All)?.Id);
    }
}
