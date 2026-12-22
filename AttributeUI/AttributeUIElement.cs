using AttributeUIRenderer;
using SkiaSharp;

namespace AttributeUI;

public class AttributeUIElement
{
    List<AttributeUIElement> Children = new();

    public ScreenArea Purview = new(new Vector2(0, 0), new Vector2(0, 0));

    public AttributeUIElement()
    {

    }

    public void UpdatePurview(ScreenArea Parent)
    {
        Purview = (Parent / 2) + new Vector2(Parent.Width/4, Parent.Height/4);


        foreach (var child in Children)
        {
            if (child == this) throw new InvalidOperationException($"You're your own grandpa :/ ({this} has itself as a child)");

            child.UpdatePurview(Purview);
        }
    }

    public virtual void DrawElement(SKCanvas canvas, CanvasFrame frame)
    {
        using var paint = new SKPaint
        {
            Color = SKColors.BlueViolet,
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

