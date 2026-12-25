using AttributeUIRenderer;
using SkiaSharp;

namespace AttributeUI;

public class AttributeView
{
    public readonly string _ViewName;

    private Dictionary<string, AttributeUIElement> _IDtable = new();
    public bool RegisterID(string ID, AttributeUIElement element)
    {
        return _IDtable.TryAdd(ID, element);
    }

    // <summary> Get an element in the view that has been registered with a unique identifier
    public AttributeUIElement? GetElementByID(string ID) =>
        _IDtable.GetValueOrDefault(ID);

    public SKColor backgroundcolor = SKColors.Black;
    public ScreenArea Purview = new(new Vector2(0, 0), new Vector2(0, 0));
    public AttributeView(string ViewName)
    {
        _ViewName = ViewName;
    }

    public List<AttributeUIElement> _ViewElements = new();

    public void DrawView(SKCanvas canvas, CanvasFrame frame)
    {
        canvas.Clear(backgroundcolor);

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