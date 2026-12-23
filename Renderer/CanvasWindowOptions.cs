using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace AttributeUIRenderer;

/// <summary>Window defaults and optional Silk.NET window initialization customization.</summary>
public sealed class CanvasWindowOptions
{
    public string Title { get; set; } = "AttributeUI — SkiaSharp Canvas";
    public int Width { get; init; } = 960;
    public int Height { get; init; } = 640;
    public bool VSync { get; init; } = true;

    /// <summary>Design-space DPI used by UI coordinates. 96 is the standard logical-DPI baseline.</summary>
    public float DesignDpi { get; init; } = 96f;

    /// <summary>Customize any Silk.NET window option after the defaults are applied.</summary>
    public Func<WindowOptions, WindowOptions>? ConfigureWindowOptions { get; init; }

    /// <summary>Configure the created window and attach Silk.NET events before it starts.</summary>
    public Action<IWindow>? ConfigureWindow { get; init; }

    internal WindowOptions CreateWindowOptions()
    {
        WindowOptions options = WindowOptions.Default;
        options.Title = Title;
        options.Size = new Vector2D<int>(Width, Height);
        options.VSync = VSync;
        options.API = new GraphicsAPI(ContextAPI.OpenGL, ContextProfile.Core, ContextFlags.Default, new APIVersion(3, 3));
        return ConfigureWindowOptions?.Invoke(options) ?? options;
    }
}