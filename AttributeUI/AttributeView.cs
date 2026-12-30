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
        if (_PathTable.TryGetValue(Path, out AttributeUIElement? element) && element is not null)
            return element;

        RebuildPathTable();
        if (_PathTable.TryGetValue(Path, out element) && element is not null)
            return element;

        Console.WriteLine($"No element exists at path '{Path}'.");
        return new AttributeUIElement(this);
    }
    public void RegisterPath(string path, AttributeUIElement element)
    {
        _PathTable[path] = element;
    }

    internal bool TryGetRegisteredPath(string path, out AttributeUIElement? element)
    {
        return _PathTable.TryGetValue(path, out element);
    }

    internal void RebuildPathTable()
    {
        _PathTable = new();

        for (int index = 0; index < _ViewElements.Count; index++)
        {
            _ViewElements[index].RegisterPath(null, index, null);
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

