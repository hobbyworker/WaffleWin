namespace Waffle.Data.Tests;

/// <summary>
/// Windows 가 독차지하는 자리 — 위 가장자리로 끈 창은 Windows 11 의 스냅 레이아웃이 받는다. 다른 자리는 모서리 팔레트에 남는다.
/// </summary>
public class Win32TilingTests
{
    [Fact]
    public void WindowsKeepsTheTopEdgeAndNothingElse()
    {
        var tiling = new Win32Tiling();
        Assert.True(tiling.KeepsToItself(ScreenSpot.Top));
        Assert.All(ScreenSpots.All.Where(spot => spot != ScreenSpot.Top), spot => Assert.False(tiling.KeepsToItself(spot)));
    }
}
