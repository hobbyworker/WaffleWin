namespace Waffle.Presentation.Tests;

/// <summary>설정 창이 여는 칸 — 간직한 칸이 아직 있으면 그 칸, 없거나 사라진 칸이면 첫 칸(일반).</summary>
public class SettingsPanesTests
{
    [Fact]
    public void AKeptPaneThatIsGoneOpensTheFirst()
    {
        string[] panes = ["general", "grid", "about", "support"];
        Assert.Equal("grid", SettingsPanes.Shown("grid", panes));
        Assert.Equal("support", SettingsPanes.Shown("support", panes));
        Assert.Equal("general", SettingsPanes.Shown("removed", panes));
        Assert.Equal("general", SettingsPanes.Shown(null, panes));
        Assert.Null(SettingsPanes.Shown("grid", []));
    }
}
