namespace Waffle.Presentation.Tests;

/// <summary>
/// 사이트 주소는 앱의 언어를 따른다 — 영어는 뿌리, 다른 언어는 소문자 경로. 포르투갈의 포르투갈어만 사이트가 `pt` 로 짓는다
/// (소문자로만 바꾸면 `/pt-pt/` 라 404).
/// </summary>
public class SitesTests
{
    [Theory]
    [InlineData("en", "https://example.com/support/")]
    [InlineData("ko", "https://example.com/ko/support/")]
    [InlineData("zh-Hans", "https://example.com/zh-hans/support/")]
    [InlineData("pt-BR", "https://example.com/pt-br/support/")]
    [InlineData("pt-PT", "https://example.com/pt/support/")]
    [InlineData("xx", "https://example.com/support/")]
    public void ThePageInTheInterfacesLanguage(string language, string expected) =>
        Assert.Equal(expected, Sites.Url("https://example.com/", "/support/", language)?.AbsoluteUri);

    [Fact]
    public void NoWebsiteNoLink() => Assert.Null(Sites.Url(null, "/privacy/", "ko"));

    /// <summary>
    /// 공유하는 홈 페이지도 앱의 언어를 따른다 — 한국어로 쓰는 사람이 나누는 링크는 한국어 면이다. 영어의 뿌리는 도메인만으로 적는다
    /// (맥판의 sharedHomePage 와 같다).
    /// </summary>
    [Theory]
    [InlineData("en", "https://example.com/", "https://example.com")]
    [InlineData("ko", "https://example.com/ko/", "https://example.com/ko/")]
    [InlineData("xx", "https://example.com/", "https://example.com")]
    public void TheHomePageIsInTheInterfacesLanguage(string language, string home, string shared)
    {
        var info = new AppInfo("Waffle", "Waffle", "1.0.0", null, "https://example.com", language, null, null, []);
        Assert.Equal(home, info.HomePage?.AbsoluteUri);
        Assert.Equal(shared, info.SharedHomePage?.OriginalString);
        var none = info with { Website = null };
        Assert.Null(none.HomePage);
        Assert.Null(none.SharedHomePage);
    }

    /// <summary>정보 ▸ 라이선스는 찾은 차례가 아니라 이름의 차례로.</summary>
    [Fact]
    public void LicensesAreListedByName()
    {
        var info = new AppInfo("Waffle", "Waffle", "1.0.0", null, null, "en", null, null,
            [new LicenseNotice("WinUIEx", null, ""), new LicenseNotice("sqlite", null, ""), new LicenseNotice("CommunityToolkit", null, "")]);
        Assert.Equal(["CommunityToolkit", "sqlite", "WinUIEx"], info.Licenses.Select(license => license.Name));
    }

    /// <summary>
    /// 빌드가 남긴 앱의 사실에서 보일 값으로 — 그 언어의 이름이 없으면 앱의 이름, 판은 커밋을 뗀 것(없으면 어셈블리의 것),
    /// 아이콘이 없는 빌드는 창 아이콘도 없다.
    /// </summary>
    [Fact]
    public void TheBuildsFactsAreWhatTheWindowsShow()
    {
        var info = AppInfo.Read("Waffle", "Gaufre", "1.2.0+abc123", "1.2.0", "© 2026", "https://example.com", "ko",
            "AppIcon.png", "AppIcon.ico", []);
        Assert.Equal(("Gaufre", "Waffle", "1.2.0", "AppIcon.ico"), (info.Name, info.Identifier, info.Version, info.WindowIconPath));
        var plain = AppInfo.Read("Waffle", null, null, "1.0.0", null, null, "en", null, "AppIcon.ico", []);
        Assert.Equal(("Waffle", "1.0.0", null), (plain.Name, plain.Version, plain.WindowIconPath));
        Assert.Equal("", AppInfo.Read("Waffle", null, null, null, null, null, "en", null, null, []).Version);
    }
}
