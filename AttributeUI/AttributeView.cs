using AttributeUIRenderer;
using SkiaSharp;

namespace AttributeUI;

public class AttributeView
{
    public readonly string _ViewName;
    public AttributeView(string ViewName)
    {
        _ViewName = ViewName;
    }

    public List<AttributeUIElement> _ViewElements = new()
    {
        new(SKColors.DarkRed)
    };

    public void DrawView(SKCanvas canvas, CanvasFrame frame)
    {
        canvas.Clear(new SKColor(24, 28, 38));

        using var titlePaint = new SKPaint
        {
            Color = SKColors.White,
            TextSize = 24,
            IsAntialias = true
        };
        canvas.DrawText($"Its the \"{_ViewName}\" view! ", 48, 76, titlePaint);


        foreach (AttributeUIElement element in _ViewElements)
        {
            element.DrawElement(canvas, frame);
        }

    }
}