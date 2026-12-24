using AttributeUIRenderer;
using SkiaSharp;

namespace AttributeUI;

public class AttributeView
{
    public readonly string _ViewName;
    public ScreenArea Purview = new(new Vector2(0, 0), new Vector2(0, 0));
    public AttributeView(string ViewName)
    {
        _ViewName = ViewName;
    }

    public List<AttributeUIElement> _ViewElements = new();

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

        Purview = new ScreenArea(0, 0, frame.Width, frame.Height);

        foreach (AttributeUIElement element in _ViewElements)
        {
            element.UpdatePurview(Purview, frame);
            element.DrawElement(canvas, frame);
        }

    }
}

// How to impliment a lookup system for Elements
// 1: Element id's and direct searching
// 2: Search/By/Path
// impliment both on view? 
// possibly yes cuz central location but does all element have the view? 
// should build in parent on elements? if no parent assume managed by root? 