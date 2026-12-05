namespace Waffle.Domain;

/// <summary>A window, as the gateway that found it names it — the value means something only to that gateway.</summary>
public readonly record struct WindowHandle(nint Value);

/// <summary>A window and where it was when it was read.</summary>
public readonly record struct TargetWindow(WindowHandle Handle, Rect Frame);

/// <summary>An app's icon as pixels: premultiplied BGRA, top row first.</summary>
public sealed record AppIcon(int Width, int Height, byte[] Pixels);

/// <summary>A window's app as a person knows it: its name, and its icon if one could be read.</summary>
public sealed record AppDescription(string Name, AppIcon? Icon);
