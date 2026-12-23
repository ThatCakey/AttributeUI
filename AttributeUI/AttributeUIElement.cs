using AttributeUIRenderer;
using SkiaSharp;

namespace AttributeUI;

public class AttributeUIElement
{
    List<AttributeUIElement> Children = new();
    public ScreenArea Purview = new(new Vector2(0, 0), new Vector2(0, 0));
    public Positioner Position = new Positioner();
    
	public AttributeUIElement(Positioner? position = null, List<AttributeUIElement>? children = null)
    {
        if (children != null) Children = children;
        if (position != null) Position = position;
    }

    public void UpdatePurview(ScreenArea Parent, CanvasFrame frame)
    {
        Purview = Position.GetPurview(Parent, frame);

        foreach (var child in Children)
        {
            if (child == this) throw new InvalidOperationException($"You're your own grandpa :/ ({this} has itself as a child)");

            child.UpdatePurview(Purview, frame);
        }
    }

    public virtual void DrawElement(SKCanvas canvas, CanvasFrame frame)
    {
        using var paint = new SKPaint
        {
            Color = SKColors.Goldenrod,
			
            IsAntialias = true
        };

        var bounds = new SKRect(
            Purview.TopLeft.X,
            Purview.TopLeft.Y,
            Purview.BottomRight.X,
            Purview.BottomRight.Y);

        canvas.DrawOval(bounds, paint);
    }

}

