namespace AttributeUI;

public class ScreenArea
{
    public event Action? ValueChanged;
    private void OnPointChanged() => ValueChanged?.Invoke();
    public Vector2 TopLeft{
        get => _TopLeft;

        set{
            if (ReferenceEquals(_TopLeft, value)) return;

            _TopLeft.ValueChanged -= OnPointChanged;
            _TopLeft = value;
            _TopLeft.ValueChanged += OnPointChanged;
            ValueChanged?.Invoke();
        }
    }
    Vector2 _TopLeft;
    
    public Vector2 BottomRight{
        get => _BottomRight;

        set{
            if (ReferenceEquals(_BottomRight, value)) return;

            _BottomRight.ValueChanged -= OnPointChanged;
            _BottomRight = value;
            _BottomRight.ValueChanged += OnPointChanged;
            ValueChanged?.Invoke();
        }
    }
    Vector2 _BottomRight;
    public int Width {get => BottomRight.X - TopLeft.X;}
    public int Height {get => BottomRight.Y - TopLeft.Y;}
    public ScreenArea(Vector2 topLeft, Vector2 BottomRight)
    {
        _TopLeft = topLeft;
        _BottomRight = BottomRight;

         _TopLeft.ValueChanged += OnPointChanged;
        _BottomRight.ValueChanged += OnPointChanged;
    }
    public ScreenArea(int x, int y, int width, int height)
        : this(
            new Vector2(x, y),
            new Vector2(x + width, y + height))
    {
    }
}

public class Vector2
{
    public event Action? ValueChanged;
    public int X{
        get => _X;

        set{
            _X = value;
            ValueChanged?.Invoke();
        }
    }
    public int Y{
        get => _Y;

        set{
            _Y = value;
            ValueChanged?.Invoke();
        }
    }
    int _X;
    int _Y;
    public Vector2(int X, int Y)
    {
        _X = X;
        _Y = Y;
    }
}