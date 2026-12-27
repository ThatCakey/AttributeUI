using SkiaSharp;
using AttributeUIRenderer;

namespace AttributeUI;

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

public enum LengthMode
{
    Fixed,
    Relative,
    SubtractFromParent
}

/// <summary>A fixed value, a fraction of a parent dimension, or a value subtracted from it.</summary>
public readonly record struct Length(double Value, LengthMode Mode)
{
    public Length(double value, bool isRelative)
        : this(value, isRelative ? LengthMode.Relative : LengthMode.Fixed)
    {
    }

    public bool IsRelative => Mode == LengthMode.Relative;

    public static Length Fixed(double value) => new(value, LengthMode.Fixed);

    public static Length Relative(double fraction) => new(fraction, LengthMode.Relative);

    public static Length SubtractFromParent(double amount) => new(amount, LengthMode.SubtractFromParent);

    public int Resolve(int parentSize)
    {
        double resolved = Mode switch
        {
            LengthMode.Fixed => Value,
            LengthMode.Relative => parentSize * Value,
            LengthMode.SubtractFromParent => parentSize - Value,
            _ => throw new ArgumentOutOfRangeException(nameof(Mode))
        };

        return (int)Math.Round(resolved, MidpointRounding.AwayFromZero);
    }
}

public class Positioner
{
    /// <summary>Which point on the element is placed at its calculated position.</summary>
    public AnchorPoint Anchor { get; set; } = AnchorPoint.TopLeft;

    public virtual ScreenArea GetPurview(ScreenArea ParentPurview, CanvasFrame frame)
    {
        return ParentPurview;
    }

    public virtual void setPosition(Vector2 position)
    {

    }

    protected ScreenArea CreateAnchoredPurview(int x, int y, int width, int height)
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

        int left = x - Scale(width, anchorX);
        int top = y - Scale(height, anchorY);
        return new ScreenArea(left, top, width, height);
    }

    private static int Scale(int value, double factor)
    {
        return (int)Math.Round(value * factor, MidpointRounding.AwayFromZero);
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

    public Absolute(int x = 0, int y = 0, int width = 0, int height = 0, AnchorPoint anchor = AnchorPoint.TopLeft)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Anchor = anchor;
    }

    public override ScreenArea GetPurview(ScreenArea ParentPurview, CanvasFrame frame)
    {
        return CreateAnchoredPurview(X, Y, Width, Height);
    }
    public override void setPosition(Vector2 position)
    {
        X = position.X;
        Y = position.Y;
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

    public Fixed(int x = 0, int y = 0, int width = 0, int height = 0, AnchorPoint anchor = AnchorPoint.TopLeft)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Anchor = anchor;
    }

    public override ScreenArea GetPurview(ScreenArea ParentPurview, CanvasFrame frame)
    {
        return CreateAnchoredPurview(
            ParentPurview.TopLeft.X + X,
            ParentPurview.TopLeft.Y + Y,
            Width,
            Height);
    }

    public override void setPosition(Vector2 position)
    {
        X = position.X;
        Y = position.Y;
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

    public Relative(double x = 0, double y = 0, double width = 0, double height = 0, AnchorPoint anchor = AnchorPoint.TopLeft)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Anchor = anchor;
    }

    public override ScreenArea GetPurview(ScreenArea ParentPurview, CanvasFrame frame)
    {
        int x = ParentPurview.TopLeft.X + Scale(ParentPurview.Width, X);
        int y = ParentPurview.TopLeft.Y + Scale(ParentPurview.Height, Y);
        int width = Scale(ParentPurview.Width, Width);
        int height = Scale(ParentPurview.Height, Height);

        return CreateAnchoredPurview(x, y, width, height);
    }

    private static int Scale(int size, double fraction)
    {
        return (int)Math.Round(size * fraction, MidpointRounding.AwayFromZero);
    }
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
        int x = parentPurview.TopLeft.X + Scale(parentPurview.Width, X);
        int y = parentPurview.TopLeft.Y + Scale(parentPurview.Height, Y);
        return CreateAnchoredPurview(x, y, Width, Height);
    }

    private static int Scale(int value, double fraction)
    {
        return (int)Math.Round(value * fraction, MidpointRounding.AwayFromZero);
    }
}

/// <summary>A positioner whose coordinates and dimensions can each be fixed or relative.</summary>
public class UniversalPositioner : Positioner
{
    /// <summary>Horizontal offset from the parent area's left edge.</summary>
    public Length X { get; set; }

    /// <summary>Vertical offset from the parent area's top edge.</summary>
    public Length Y { get; set; }

    /// <summary>Width, either fixed or relative to the parent width.</summary>
    public Length Width { get; set; }

    /// <summary>Height, either fixed or relative to the parent height.</summary>
    public Length Height { get; set; }

    public UniversalPositioner(
        Length x = default,
        Length y = default,
        Length width = default,
        Length height = default,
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
        int x = parentPurview.TopLeft.X + X.Resolve(parentPurview.Width);
        int y = parentPurview.TopLeft.Y + Y.Resolve(parentPurview.Height);
        int width = Width.Resolve(parentPurview.Width);
        int height = Height.Resolve(parentPurview.Height);

        return CreateAnchoredPurview(x, y, width, height);
    }

    public override void setPosition(Vector2 position)
    {
        // Dragging specifies concrete coordinates, so switch the position to fixed values.
        X = Length.Fixed(position.X);
        Y = Length.Fixed(position.Y);
    }
}