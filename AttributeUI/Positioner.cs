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

public enum AnchorPoint
{
    TopLeft,
    TopCenter,
    TopRight,
    CenterLeft,
    Center,
    CenterRight,
    BottomLeft,
    BottomCenter,
    BottomRight
}

public class Anchored : Positioner
{
    /// <summary>Horizontal position as a fraction of the parent width.</summary>
    public double X { get; set; }

    /// <summary>Vertical position as a fraction of the parent height.</summary>
    public double Y { get; set; }

    /// <summary>Fixed width in design-DPI units.</summary>
    public int Width { get; set; }

    /// <summary>Fixed height in design-DPI units.</summary>
    public int Height { get; set; }

    /// <summary>Which point on this element is aligned to the requested parent position.</summary>
    public AnchorPoint Anchor { get; set; }

    public Anchored(
        double x,
        double y,
        int width,
        int height,
        AnchorPoint anchor = AnchorPoint.TopLeft)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Anchor = anchor;
    }

    public override ScreenArea GetPurview(ScreenArea parentPurview, CanvasFrame frame)
    {
        (double anchorX, double anchorY) = Anchor switch
        {
            AnchorPoint.TopLeft => (0, 0),
            AnchorPoint.TopCenter => (0.5, 0),
            AnchorPoint.TopRight => (1, 0),
            AnchorPoint.CenterLeft => (0, 0.5),
            AnchorPoint.Center => (0.5, 0.5),
            AnchorPoint.CenterRight => (1, 0.5),
            AnchorPoint.BottomLeft => (0, 1),
            AnchorPoint.BottomCenter => (0.5, 1),
            AnchorPoint.BottomRight => (1, 1),
            _ => throw new ArgumentOutOfRangeException(nameof(Anchor))
        };

        int x = parentPurview.TopLeft.X + Scale(parentPurview.Width, X) - Scale(Width, anchorX);
        int y = parentPurview.TopLeft.Y + Scale(parentPurview.Height, Y) - Scale(Height, anchorY);

        return new ScreenArea(x, y, Width, Height);
    }

    private static int Scale(int value, double factor)
    {
        return (int)Math.Round(value * factor, MidpointRounding.AwayFromZero);
    }
}