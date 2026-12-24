using Silk.NET.Maths;
using Silk.NET.Input;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using SkiaSharp;

namespace AttributeUIRenderer;

///Resizable Silk.NET OpenGL window that presents a SkiaSharp-rendered canvas.
public sealed class CanvasWindow : IDisposable
{
    private const string VertexShaderSource = """
        #version 330 core
        out vec2 vUV;
        const vec2 positions[3] = vec2[](vec2(-1.0, -1.0), vec2(3.0, -1.0), vec2(-1.0, 3.0));
        void main()
        {
            vec2 position = positions[gl_VertexID];
            vUV = vec2((position.x + 1.0) * 0.5, (1.0 - position.y) * 0.5);
            gl_Position = vec4(position, 0.0, 1.0);
        }
        """;

    private const string FragmentShaderSource = """
        #version 330 core
        in vec2 vUV;
        out vec4 outputColor;
        uniform sampler2D uCanvas;
        void main() { outputColor = texture(uCanvas, vUV); }
        """;

    private readonly IWindow _window;
    private readonly Action<SKCanvas, CanvasFrame> _draw;
    private readonly float _designDpi;
    private GL? _gl;
    private IInputContext? _input;
    private SKBitmap? _bitmap;
    private uint _texture;
    private uint _vertexArray;
    private uint _program;
    private int _textureUniform;
    private int _width;
    private int _height;
    private int _logicalWidth;
    private int _logicalHeight;
    private double _elapsedSeconds;
    private bool _initialized;
    private bool _disposed;

    /// <summary>The underlying Silk.NET window for application-specific event handling.</summary>
    public IWindow NativeWindow => _window;

    /// <summary>The Silk.NET input context, available after the window's Load event.</summary>
    public IInputContext? InputContext => _input;

    /// <summary>Raised when a key is pressed on any connected keyboard.</summary>
    public event Action<Key>? KeyDown;

    /// <summary>Raised when a key is released on any connected keyboard.</summary>
    public event Action<Key>? KeyUp;

    /// <summary>Raised when text is entered through a keyboard.</summary>
    public event Action<char>? TextInput;

    /// <summary>Raised when a mouse button is pressed.</summary>
    public event Action<MouseButton>? MouseDown;

    /// <summary>Raised when a mouse button is released.</summary>
    public event Action<MouseButton>? MouseUp;

    /// <summary>Raised when a mouse moves; coordinates are in native window units.</summary>
    public event Action<System.Numerics.Vector2>? MouseMove;

    /// <summary>Raised when a mouse wheel moves.</summary>
    public event Action<System.Numerics.Vector2>? MouseScroll;

    /// <summary>Whether the native window is requesting to close.</summary>
    public bool IsClosing => _window.IsClosing;

    /// <param name="options">Window configuration; defaults to a 960×640 resizable OpenGL window.</param>
    /// <param name="draw">Application drawing callback. Defaults to <see cref="CanvasDrawing.DrawCanvas"/>.</param>
    public CanvasWindow(CanvasWindowOptions? options = null, Action<SKCanvas, CanvasFrame>? draw = null)
    {
        options ??= new CanvasWindowOptions();
        if (!float.IsFinite(options.DesignDpi) || options.DesignDpi <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "DesignDpi must be a finite value greater than zero.");
        }

        _designDpi = options.DesignDpi;
        _draw = draw ?? CanvasDrawing.DrawCanvas;
        WindowOptions windowOptions = options.CreateWindowOptions();
        _logicalWidth = Math.Max(1, windowOptions.Size.X);
        _logicalHeight = Math.Max(1, windowOptions.Size.Y);
        _width = _logicalWidth;
        _height = _logicalHeight;

        _window = Window.Create(windowOptions);
        options.ConfigureWindow?.Invoke(_window);
        _window.Load += OnLoad;
        _window.FramebufferResize += OnFramebufferResize;
        _window.Render += OnRender;
        _window.Closing += OnClosing;
    }

    /// <summary>Initialize the native window without starting a blocking event loop.</summary>
    public void Initialize()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_initialized)
        {
            throw new InvalidOperationException("The window has already been initialized.");
        }

        _window.Initialize();
        _initialized = true;
    }

    /// <summary>Process one event/update/render frame. Returns false once the window is closing.</summary>
    public bool PumpFrame()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (!_initialized)
        {
            throw new InvalidOperationException("Initialize the window before pumping frames.");
        }

        _window.DoEvents();
        if (_window.IsClosing)
        {
            return false;
        }

        _window.DoUpdate();
        if (_window.IsClosing)
        {
            return false;
        }

        _window.DoRender();
        return !_window.IsClosing;
    }

    /// <summary>Request that the native window close.</summary>
    public void Close()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _window.Close();
    }

    /// <summary>Run the native window's blocking event loop.</summary>
    public void Run() => _window.Run();

    private void OnLoad()
    {
        InitializeInput();

        _gl = GL.GetApi(_window);
        _gl.GenVertexArrays(1, out _vertexArray);
        _gl.BindVertexArray(_vertexArray);

        _program = CreateProgram();
        _textureUniform = _gl.GetUniformLocation(_program, "uCanvas");
        _texture = _gl.GenTexture();
        _gl.BindTexture(TextureTarget.Texture2D, _texture);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Linear);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Linear);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapS, (int)TextureWrapMode.ClampToEdge);
        _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureWrapT, (int)TextureWrapMode.ClampToEdge);
        _gl.PixelStore(PixelStoreParameter.UnpackAlignment, 1);

        Vector2D<int> framebuffer = _window.FramebufferSize;
        UpdateLogicalSize();
        ResizeCanvas(framebuffer.X, framebuffer.Y);
    }

    private void InitializeInput()
    {
        _input = _window.CreateInput();

        foreach (IKeyboard keyboard in _input.Keyboards)
        {
            keyboard.KeyDown += (_, key, _) => KeyDown?.Invoke(key);
            keyboard.KeyUp += (_, key, _) => KeyUp?.Invoke(key);
            keyboard.KeyChar += (_, character) => TextInput?.Invoke(character);
        }

        foreach (IMouse mouse in _input.Mice)
        {
            mouse.MouseDown += (_, button) => MouseDown?.Invoke(button);
            mouse.MouseUp += (_, button) => MouseUp?.Invoke(button);
            mouse.MouseMove += (_, position) => MouseMove?.Invoke(position);
            mouse.Scroll += (_, wheel) => MouseScroll?.Invoke(new System.Numerics.Vector2(wheel.X, wheel.Y));
        }
    }

    private void OnFramebufferResize(Vector2D<int> size) => ResizeCanvas(size.X, size.Y);

    private void UpdateLogicalSize()
    {
        Vector2D<int> size = _window.Size;
        _logicalWidth = Math.Max(1, size.X);
        _logicalHeight = Math.Max(1, size.Y);
    }

    private unsafe void ResizeCanvas(int width, int height)
    {
        _width = Math.Max(1, width);
        _height = Math.Max(1, height);
        if (_gl is null)
        {
            return;
        }

        _bitmap?.Dispose();
        _bitmap = new SKBitmap(new SKImageInfo(_width, _height, SKColorType.Rgba8888, SKAlphaType.Premul));
        _gl.Viewport(0, 0, (uint)_width, (uint)_height);
        _gl.BindTexture(TextureTarget.Texture2D, _texture);
        _gl.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba8, (uint)_width, (uint)_height, 0,
            PixelFormat.Rgba, PixelType.UnsignedByte, (void*)0);
    }

    private unsafe void OnRender(double deltaSeconds)
    {
        if (_gl is null || _bitmap is null)
        {
            return;
        }

        _elapsedSeconds += deltaSeconds;
        UpdateLogicalSize();
        float dpiScaleX = _width / (float)_logicalWidth;
        float dpiScaleY = _height / (float)_logicalHeight;
        float designScaleX = dpiScaleX * 96f / _designDpi;
        float designScaleY = dpiScaleY * 96f / _designDpi;
        int uiWidth = Math.Max(1, (int)Math.Round(_width / designScaleX));
        int uiHeight = Math.Max(1, (int)Math.Round(_height / designScaleY));
        using (var canvas = new SKCanvas(_bitmap))
        {
            canvas.Scale(designScaleX, designScaleY);
            _draw(canvas, new CanvasFrame(
                uiWidth,
                uiHeight,
                _elapsedSeconds,
                deltaSeconds,
                _width,
                _height,
                designScaleX,
                designScaleY));
            canvas.Flush();
        }

        _gl.Clear(ClearBufferMask.ColorBufferBit);
        _gl.UseProgram(_program);
        _gl.ActiveTexture(TextureUnit.Texture0);
        _gl.BindTexture(TextureTarget.Texture2D, _texture);
        _gl.Uniform1(_textureUniform, 0);
        _gl.TexSubImage2D(TextureTarget.Texture2D, 0, 0, 0, (uint)_width, (uint)_height,
            PixelFormat.Rgba, PixelType.UnsignedByte, (void*)_bitmap.GetPixels());
        _gl.BindVertexArray(_vertexArray);
        _gl.DrawArrays(PrimitiveType.Triangles, 0, 3);
    }

    private uint CreateProgram()
    {
        uint vertexShader = CompileShader(ShaderType.VertexShader, VertexShaderSource);
        uint fragmentShader = CompileShader(ShaderType.FragmentShader, FragmentShaderSource);
        uint program = _gl!.CreateProgram();
        _gl.AttachShader(program, vertexShader);
        _gl.AttachShader(program, fragmentShader);
        _gl.LinkProgram(program);
        _gl.GetProgram(program, ProgramPropertyARB.LinkStatus, out int linked);
        string log = _gl.GetProgramInfoLog(program);
        _gl.DeleteShader(vertexShader);
        _gl.DeleteShader(fragmentShader);

        if (linked == 0)
        {
            _gl.DeleteProgram(program);
            throw new InvalidOperationException($"OpenGL shader program linking failed: {log}");
        }

        return program;
    }

    private uint CompileShader(ShaderType type, string source)
    {
        uint shader = _gl!.CreateShader(type);
        _gl.ShaderSource(shader, source);
        _gl.CompileShader(shader);
        _gl.GetShader(shader, ShaderParameterName.CompileStatus, out int compiled);
        if (compiled == 0)
        {
            string log = _gl.GetShaderInfoLog(shader);
            _gl.DeleteShader(shader);
            throw new InvalidOperationException($"OpenGL {type} compilation failed: {log}");
        }

        return shader;
    }

    private void OnClosing() => DisposeGraphicsResources();

    private void DisposeGraphicsResources()
    {
        _input?.Dispose();
        _input = null;

        _bitmap?.Dispose();
        _bitmap = null;
        if (_gl is null)
        {
            return;
        }

        if (_program != 0) _gl.DeleteProgram(_program);
        if (_texture != 0) _gl.DeleteTexture(_texture);
        if (_vertexArray != 0) _gl.DeleteVertexArray(_vertexArray);
        _program = 0;
        _texture = 0;
        _vertexArray = 0;
        _gl.Dispose();
        _gl = null;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        DisposeGraphicsResources();
        _window.Dispose();
        _disposed = true;
    }
}