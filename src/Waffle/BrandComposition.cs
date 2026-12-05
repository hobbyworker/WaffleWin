using Waffle.Views;

namespace Waffle;

/// <summary>
/// What this build adds from outside the repository: nothing — no Settings panes, no feature, nothing to do at the start.
/// A brand with some names a file of its own (Brand.props ▸ BrandComposition), which the build compiles in place of this
/// one; the composition root hands what it gives to the windows. Decided when the app is built — nothing is looked up by
/// name.
/// </summary>
internal static class BrandComposition
{
    public static IExtraPaneProvider? ExtraPanes() => null;

    /// <summary>Before anything else of the app, with its command line — what a build's own installer asks of it.</summary>
    /// <param name="beforeRemoval">What the app does before it is removed.</param>
    public static void Enter(string[] arguments, Action beforeRemoval)
    {
    }

    public static ExtraFeatureMaker? ExtraFeature() => null;
}
