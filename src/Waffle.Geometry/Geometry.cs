namespace Waffle.Geometry;

/// <summary>
/// A point in the global space window positions come in: the primary display's top-left corner is the origin and
/// y grows downward.
/// </summary>
public readonly record struct Point(double X, double Y);

public readonly record struct Size(double Width, double Height);

/// <summary>
/// A rectangle in the same space. It holds its left and top edges but not its right and bottom ones, as pixels do —
/// a point on a display's far edge belongs to the display beyond it.
/// </summary>
public readonly record struct Rect(double X, double Y, double Width, double Height)
{
    public double MinX => X;
    public double MinY => Y;
    public double MaxX => X + Width;
    public double MaxY => Y + Height;
    public double MidX => X + (Width / 2);
    public double MidY => Y + (Height / 2);

    public bool Contains(Point point) =>
        point.X >= MinX && point.X < MaxX && point.Y >= MinY && point.Y < MaxY;

    /// <summary>Where the two overlap, or null where they don't — edges that only touch included.</summary>
    public Rect? Intersection(Rect other)
    {
        var left = Math.Max(MinX, other.MinX);
        var top = Math.Max(MinY, other.MinY);
        var right = Math.Min(MaxX, other.MaxX);
        var bottom = Math.Min(MaxY, other.MaxY);
        return right > left && bottom > top ? new Rect(left, top, right - left, bottom - top) : null;
    }

    /// <summary>
    /// Smaller by <paramref name="dx"/> on the left and right and by <paramref name="dy"/> at the top and bottom —
    /// larger, for negative values.
    /// </summary>
    public Rect Inset(double dx, double dy) => new(X + dx, Y + dy, Width - (2 * dx), Height - (2 * dy));

    public Rect Offset(double dx, double dy) => new(X + dx, Y + dy, Width, Height);

    /// <summary>The smallest rectangle holding both.</summary>
    public Rect Union(Rect other)
    {
        var left = Math.Min(MinX, other.MinX);
        var top = Math.Min(MinY, other.MinY);
        return new Rect(left, top, Math.Max(MaxX, other.MaxX) - left, Math.Max(MaxY, other.MaxY) - top);
    }
}
