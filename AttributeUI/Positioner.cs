using SkiaSharp;
using AttributeUIRenderer;

namespace AttributeUI;

public class Positioner
{
    public virtual ScreenArea GetPurview(ScreenArea ParentPurview, CanvasFrame frame)
    {
        return ParentPurview;
    }

}

public class Absolute : Positioner
{
    /// <summary>Left edge in design-DPI units, measured from the canvas origin.</summary>
    public int X { get; set; }

    /// <summary>Top edge in design-DPI units, measured from the canvas origin.</summary>
    public int Y { get; set; }

    /// <summary>Width in design-DPI units.</summary>
    public int Width { get; set; }

    /// <summary>Height in design-DPI units.</summary>
    public int Height { get; set; }

    public Absolute(int x = 0, int y = 0, int width = 0, int height = 0)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public override ScreenArea GetPurview(ScreenArea ParentPurview, CanvasFrame frame)
    {
        return new ScreenArea(X, Y, Width, Height);
    }
}

public class Fixed : Positioner
{
    /// <summary>Left offset from the parent area's left edge, in design-DPI units.</summary>
    public int X { get; set; }

    /// <summary>Top offset from the parent area's top edge, in design-DPI units.</summary>
    public int Y { get; set; }

    /// <summary>Width in design-DPI units.</summary>
    public int Width { get; set; }

    /// <summary>Height in design-DPI units.</summary>
    public int Height { get; set; }

    public Fixed(int x = 0, int y = 0, int width = 0, int height = 0)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public override ScreenArea GetPurview(ScreenArea ParentPurview, CanvasFrame frame)
    {
        return new ScreenArea(
            ParentPurview.TopLeft.X + X,
            ParentPurview.TopLeft.Y + Y,
            Width,
            Height);
    }
}

public class Relative : Positioner
{
    /// <summary>Horizontal offset as a fraction of the parent width (0 to 1 is typical).</summary>
    public double X { get; set; }

    /// <summary>Vertical offset as a fraction of the parent height (0 to 1 is typical).</summary>
    public double Y { get; set; }

    /// <summary>Width as a fraction of the parent width (0 to 1 is typical).</summary>
    public double Width { get; set; }

    /// <summary>Height as a fraction of the parent height (0 to 1 is typical).</summary>
    public double Height { get; set; }

    public Relative(double x = 0, double y = 0, double width = 0, double height = 0)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public override ScreenArea GetPurview(ScreenArea ParentPurview, CanvasFrame frame)
    {
        int x = ParentPurview.TopLeft.X + Scale(ParentPurview.Width, X);
        int y = ParentPurview.TopLeft.Y + Scale(ParentPurview.Height, Y);
        int width = Scale(ParentPurview.Width, Width);
        int height = Scale(ParentPurview.Height, Height);

        return new ScreenArea(x, y, width, height);
    }

    private static int Scale(int size, double fraction)
    {
        return (int)Math.Round(size * fraction, MidpointRounding.AwayFromZero);
    }
}

