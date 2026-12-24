using AttributeUIRenderer;
using Silk.NET.Input;
using SkiaSharp;


namespace AttributeUI;

public sealed class AttributeWindow : IDisposable
{
	private readonly CanvasWindow _window;

	public AttributeView? _WindowView;

	public InputHandler inputHandler;

	public AttributeWindow(CanvasWindowOptions options)
	{
		ArgumentNullException.ThrowIfNull(options);
		_window = new CanvasWindow(options, DrawCanvas);
		_window.NativeWindow.Load += () => Startup?.Invoke();
		_window.NativeWindow.Update += deltaSeconds => Update?.Invoke(deltaSeconds);
		_window.NativeWindow.Closing += () => Closing?.Invoke();
		ForwardInputEvents();

		inputHandler = new(this);
	}
	public AttributeWindow(CanvasWindowOptions options, AttributeView WindowView)
	{
		ArgumentNullException.ThrowIfNull(options);
		_window = new CanvasWindow(options, DrawCanvas);
		_window.NativeWindow.Load += () => Startup?.Invoke();
		_window.NativeWindow.Update += deltaSeconds => Update?.Invoke(deltaSeconds);
		_window.NativeWindow.Closing += () => Closing?.Invoke();
		ForwardInputEvents();

		_WindowView = WindowView;

		inputHandler = new(this);
	}

	#region Window lifecycle

	/// <summary>Raised after the native window and renderer are initialized.</summary>
	public event Action? Startup;

	/// <summary>Raised once per window update. The argument is elapsed seconds since the previous update.</summary>
	public event Action<double>? Update;

	/// <summary>Raised when the window is closing.</summary>
	public event Action? Closing;

	/// <summary>Raised when a key is pressed.</summary>
	public event Action<Key>? KeyDown;

	/// <summary>Raised when a key is released.</summary>
	public event Action<Key>? KeyUp;

	/// <summary>Raised when a character is entered.</summary>
	public event Action<char>? TextInput;

	/// <summary>Raised when a mouse button is pressed.</summary>
	public event Action<MouseButton>? MouseDown;

	/// <summary>Raised when a mouse button is released.</summary>
	public event Action<MouseButton>? MouseUp;

	/// <summary>Raised when a mouse moves; coordinates are in native window units.</summary>
	public event Action<System.Numerics.Vector2>? MouseMove;

	/// <summary>Raised when a mouse wheel moves.</summary>
	public event Action<System.Numerics.Vector2>? MouseScroll;

	/// <summary>Whether the window is requesting to close.</summary>
	public bool IsClosing => _window.IsClosing;

	/// <summary>Initialize the native window without blocking.</summary>
	public void Initialize() => _window.Initialize();

	/// <summary>Process one window frame and return false when the window is closing.</summary>
	public bool PumpFrame() => _window.PumpFrame();

	/// <summary>Run the window's event loop until it closes.</summary>
	public void Run() => _window.Run();

	/// <summary>Request that the window close.</summary>
	public void Close() => _window.Close();

	public void Dispose() => _window.Dispose();

	#endregion

	private void ForwardInputEvents()
	{
		_window.KeyDown += key => KeyDown?.Invoke(key);
		_window.KeyUp += key => KeyUp?.Invoke(key);
		_window.TextInput += character => TextInput?.Invoke(character);
		_window.MouseDown += button => MouseDown?.Invoke(button);
		_window.MouseUp += button => MouseUp?.Invoke(button);
		_window.MouseMove += position => MouseMove?.Invoke(position);
		_window.MouseScroll += delta => MouseScroll?.Invoke(delta);
	}

	private void DrawCanvas(SKCanvas canvas, CanvasFrame frame)
	{
		if (_WindowView == null) NoViewDraw(canvas, frame);

		else _WindowView.DrawView(canvas, frame);

	}

	static void NoViewDraw(SKCanvas canvas, CanvasFrame frame)
	{
		canvas.Clear(new SKColor(24, 28, 38));

		using var titlePaint = new SKPaint
		{
			Color = SKColors.White,
			TextSize = 36,
			IsAntialias = true
		};
		canvas.DrawText("No View was provided to render :c", 48, 76, titlePaint);

		using var infoPaint = new SKPaint
		{
			Color = new SKColor(170, 190, 215),
			TextSize = 18,
			IsAntialias = true
		};
		canvas.DrawText(
			$"{frame.Width} × {frame.Height} UI units ({frame.PixelWidth} × {frame.PixelHeight} px)  |  {frame.ElapsedSeconds:F1}s",
			48,
			112,
			infoPaint);
	}

}



//how would it even work? well like this...
//user creates a window object
//users provides a view .atml
//Window owns a renderer object

//window generates a view object out of the file (should do this part before building parser)
//basic oob stuff, UIElement > Panel > Text etc
//Elements have list of children and view object has methods to search through the tree, like godot node system
//Window object uses view to render

//in case of .atml file at first use it gets converted into a view object and everyone is happy

//uielements hold all their respective attribures :D

//how to handle custom element code? i dont know :C its not javascript i cant just call a function from them
//THANK YOU CHAT GIPPITY FOR TEACHING ME THE WAYS OF EVENTS! 