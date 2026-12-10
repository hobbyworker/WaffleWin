namespace Waffle.Presentation.Tests;

/// <summary>한국어는 띄어쓰기에서만 줄이 바뀐다 — 한 낱말의 글자 사이에 보이지 않는 낱말 이음표(U+2060)를 넣는다. 화면의 글에만.</summary>
public class KoreanLinesTests
{
    private const char J = KoreanLines.WordJoiner;

    /// <summary>한 낱말의 글자는 붙고 띄어쓰기는 그대로다.</summary>
    [Fact]
    public void AKoreanWordStaysTogether() =>
        Assert.Equal($"창{J}이 놓{J}일 자{J}리 미{J}리 보{J}기", KoreanLines.KeepWordsTogether("창이 놓일 자리 미리 보기"));

    /// <summary>한글에 붙은 라틴 글자 · 기호도 그 낱말이다 — 띄어쓰기 없는 라틴 낱말 안은 그대로.</summary>
    [Fact]
    public void WhatStandsNextToHangulStaysWithIt() =>
        Assert.Equal($"Windows{J}의 표{J}시 언{J}어{J}를", KoreanLines.KeepWordsTogether("Windows의 표시 언어를"));

    /// <summary>한글이 없는 글은 손대지 않는다 — 같은 문자열 그대로.</summary>
    [Fact]
    public void TextWithoutHangulIsLeftAsItIs()
    {
        const string text = "Keep the panel open until it's closed";
        Assert.Same(text, KoreanLines.KeepWordsTogether(text));
    }

    /// <summary>두 번 거쳐도 한 번과 같다.</summary>
    [Fact]
    public void JoinedTextIsntJoinedTwice()
    {
        var once = KoreanLines.KeepWordsTogether("닫을 때까지 패널 열어 두기");
        Assert.Equal(once, KoreanLines.KeepWordsTogether(once));
    }
}
