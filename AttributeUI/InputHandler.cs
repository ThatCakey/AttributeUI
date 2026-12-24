using AttributeUI;
using Silk.NET.Input;

namespace AttributeUI;

public class InputHandler
{
    public AttributeWindow Attwindow;

    private Vector2 _mousePosition = new Vector2(0,0);
    private readonly bool[] _mousebuttons = new bool[5];

    public Vector2 mouseposition => _mousePosition;

    public InputHandler(AttributeWindow Window)
    {
        Attwindow = Window;
        Attwindow.MouseMove += OnMouseMove;
        Attwindow.MouseDown += OnMouseDown;
        Attwindow.MouseUp += OnMouseUp;
    }

    public bool IsMouseButtonDown(MouseButton button)
    {
        int index = GetButtonIndex(button);
        return index >= 0 && _mousebuttons[index];
    }

    private void OnMouseMove(System.Numerics.Vector2 position)
    {
        _mousePosition = (AttributeUI.Vector2)position;
    }
    private void OnMouseDown(MouseButton mouseButton)
    {
        int index = GetButtonIndex(mouseButton);
        if (index >= 0)
            _mousebuttons[index] = true;
    }

    private void OnMouseUp(MouseButton mouseButton)
    {
        int index = GetButtonIndex(mouseButton);
        if (index >= 0)
            _mousebuttons[index] = false;
    }

    private static int GetButtonIndex(MouseButton button) => button switch
    {
        MouseButton.Left => 0,
        MouseButton.Right => 1,
        MouseButton.Middle => 2,
        MouseButton.Button4 => 3,
        MouseButton.Button5 => 4,
        _ => -1
    };
}