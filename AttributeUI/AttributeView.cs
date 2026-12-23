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

    public List<AttributeUIElement> _ViewElements = new()
    {
        //wow such ui
        // A 500×500 dark-gray element, offset 50 pixels from the canvas origin.
        new AttributeUIElement(
            position: new Fixed(50, 50, 500, 500),
            foregroundColor: SKColors.DarkGray,
            children: new List<AttributeUIElement>
            {
                // Inset the child by 5% on each side, leaving 90% of the parent size.
                new AttributeUIElement(
                    position: new Relative(0.05, 0.05, 0.9, 0.9),
                    children: new List<AttributeUIElement>
                    {
                        // A chartreuse panel, likewise inset within its parent.
                        new Panel
                        {
                            Position = new Relative(0.05, 0.05, 0.9, 0.9),
                            ForegroundColor = SKColors.Chartreuse
                        }
                    })
            })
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

        Purview = new ScreenArea(new Vector2(0,0),new Vector2(frame.Width, frame.Height));

        foreach (AttributeUIElement element in _ViewElements)
        {
            element.UpdatePurview(Purview, frame);
            element.DrawElement(canvas, frame);
        }

    }
}