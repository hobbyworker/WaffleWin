namespace Waffle.Data.Tests;

/// <summary>
/// 한 번에 하나만 — 둘째 사본은 잠금을 얻지 못한다. 다시 실행이 띄운 사본은 앞 사본이 잠금을 놓을 때까지 기다렸다가 얻는다. 잠금은
/// 사본마다 그 스레드의 것이라, 다른 사본은 다른 스레드에서 연다.
/// </summary>
public class SingleInstanceTests
{
    private readonly string name = $"WaffleTests.{Guid.NewGuid():N}";

    [Fact]
    public void ACopyARelaunchStartedWaitsForTheOneItReplaces()
    {
        var first = new SingleInstance(name);
        Assert.True(first.Take(replacing: false));

        var secondTook = true;
        var second = new Thread(() =>
        {
            using var copy = new SingleInstance(name);
            secondTook = copy.Take(replacing: false);
        });
        second.Start();
        second.Join();
        Assert.False(secondTook);

        var replacingTook = false;
        var replacing = new Thread(() =>
        {
            using var copy = new SingleInstance(name);
            replacingTook = copy.Take(replacing: true);
        });
        replacing.Start();
        Thread.Sleep(200);
        first.Dispose();
        replacing.Join();
        Assert.True(replacingTook);
    }
}
