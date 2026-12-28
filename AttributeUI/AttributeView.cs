using AttributeUIRenderer;
using SkiaSharp;

namespace AttributeUI;

public class AttributeView
{

    //class structure plan

    //contructor variables
    public readonly string _ViewName;
    public AttributeView(string ViewName)
    {
        _ViewName = ViewName;
    }

    //other varibles

    public SKColor backgroundcolor = SKColors.Black;
    public ScreenArea Purview = new(new Vector2(0, 0), new Vector2(0, 0));
    public List<AttributeUIElement> _ViewElements = new();

    //smart variables + tooling

    #region ID
    private Dictionary<string, AttributeUIElement> _IDtable = new();
    public bool RegisterID(string ID, AttributeUIElement element, string oldID)
    {
        var attempt = _IDtable.TryAdd(ID, element);

        if (!string.IsNullOrEmpty(oldID) && oldID != ID && attempt)
            _IDtable.Remove(oldID);

        return attempt;
    }
    // <summary> Get an element in the view that has been registered with a unique identifier
    public AttributeUIElement? GetElementByID(string ID) => _IDtable.GetValueOrDefault(ID);

    #endregion
    #region PathLookup
    private Dictionary<string, AttributeUIElement> _PathTable = new();

    // <summary> Get an element in the view by its path from root
    public AttributeUIElement GetElementByPath(string Path)
    {
        AttributeUIElement? Element;

        try
        {
            if (!_PathTable.TryGetValue(Path, out Element))
            {
                RebuildTable();

                if (!_PathTable.TryGetValue(Path, out Element))
                    throw new ArgumentException($"No element exists at path '{Path}'.", nameof(Path));
            }

            return Element;
        }
        catch
        {
            Console.WriteLine("oopsie woopsie that doesnt exist...");
        }

        return new(this);
    }
    public void RegisterPath(string path, AttributeUIElement element)
    {
        var attempt = _PathTable.TryAdd(path, element);
    }
    private void RebuildTable()
    {
        _PathTable = new();

        int ChildNum = 0;
        foreach (var child in _ViewElements)
        {
            child.RegisterPath($"[{ChildNum}]/");
            ChildNum++;
        }

    }


    #endregion

    //private functions
    //public functions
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