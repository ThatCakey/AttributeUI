namespace AttributeUIRenderer;

/// <summary>Dimensions and timing for one rendered frame.</summary>
/// <param name="Width">Canvas width in design-DPI UI units.</param>
/// <param name="Height">Canvas height in design-DPI UI units.</param>
/// <param name="ElapsedSeconds">Elapsed time since the renderer started.</param>
/// <param name="DeltaSeconds">Time since the previous frame.</param>
/// <param name="PixelWidth">Framebuffer width in physical pixels.</param>
/// <param name="PixelHeight">Framebuffer height in physical pixels.</param>
/// <param name="DpiScaleX">Horizontal design-unit-to-framebuffer scale.</param>
/// <param name="DpiScaleY">Vertical design-unit-to-framebuffer scale.</param>
public readonly record struct CanvasFrame(
	int Width,
	int Height,
	double ElapsedSeconds,
	double DeltaSeconds,
	int PixelWidth = 0,
	int PixelHeight = 0,
	float DpiScaleX = 1,
	float DpiScaleY = 1);