using AttributeUIRenderer;
using SkiaSharp;

namespace AttributeUI;

public class AttributeUIElement
{
    List<AttributeUIElement> Children = new();
    SKColor color;
    public AttributeUIElement(SKColor Color)
    {
        color = Color;
    }

    public virtual void DrawElement(SKCanvas canvas, CanvasFrame frame)
    {
        using var paint = new SKPaint
        {
            Color = color,
            IsAntialias = true
        };

        canvas.DrawCircle(
            frame.Width / 2f,   // center X
            frame.Height / 2f,  // center Y
            100f,                // radius
            paint);
    }

}