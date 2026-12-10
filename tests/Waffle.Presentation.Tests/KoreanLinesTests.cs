namespace Waffle.Presentation.Tests;

/// <summary>한국어는 띄어쓰기에서만 줄이 바뀐다 — 한 낱말의 글자 사이에 보이지 않는 낱말 이음표(U+2060)를 넣는다. 화면의 글에만.</summary>
public class KoreanLinesTests
{
    private const char J = KoreanLines.WordJoiner;

    /// <summary>한 낱말의 글자는 붙고 띄어쓰기는 그대로다.</summary>
    [Fact]
    public void AKoreanWordStaysTogether() =>
        Assert.Equal($"후{J}원{J}이 큰 힘{J}이 됩{J}니{J}다{J}.", KoreanLines.KeepWordsTogether("후원이 큰 힘이 됩니다."));

    /// <summary>한글에 붙은 라틴 글자 · 기호도 그 낱말이다 — 띄어쓰기 없는 라틴 낱말 안은 그대로.</summary>
    [Fact]
    public void WhatStandsNextToHangulStaysWithIt() =>
        Assert.Equal($"Microsoft Store{J}에 평{J}점{J}을", KoreanLines.KeepWordsTogether("Microsoft Store에 평점을"));

    /// <summary>한글이 없는 글은 손대지 않는다 — 같은 문자열 그대로.</summary>
    [Fact]
    public void TextWithoutHangulIsLeftAsItIs()
    {
        const string text = "If Waffle has been helpful, please rate it on the Microsoft Store.";
        Assert.Same(text, KoreanLines.KeepWordsTogether(text));
    }

    /// <summary>두 번 거쳐도 한 번과 같다.</summary>
    [Fact]
    public void JoinedTextIsntJoinedTwice()
    {
        var once = KoreanLines.KeepWordsTogether("와플은 무료입니다.");
        Assert.Equal(once, KoreanLines.KeepWordsTogether(once));
    }
}
