namespace Waffle;

/// <summary>The app's entry point — the same in every build: it hands the start to the composition root, once.</summary>
internal static class Program
{
    [STAThread]
    private static void Main(string[] args) => CompositionRoot.Run(args);
}
