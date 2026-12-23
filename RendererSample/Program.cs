using AttributeUIRenderer;
using SkiaSharp;

var options = new CanvasWindowOptions
{
    Title = "AttributeUI Sample",
    Width = 1100,
    Height = 720,
    VSync = true,
    ConfigureWindow = window => window.Closing += () => Console.WriteLine("Canvas window closed.")
};

using var app = new CanvasWindow(options, DrawCanvas);
app.Run();


static void DrawCanvas(SKCanvas canvas, CanvasFrame frame)


{
    canvas.Clear(new SKColor(24, 28, 38));

    using var titlePaint = new SKPaint
    {
        Color = SKColors.White,
        TextSize = 36,
        IsAntialias = true
    };
    canvas.DrawText("Hello from the render sample app", 48, 76, titlePaint);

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

    using var circlePaint = new SKPaint { Color = new SKColor(100, 181, 246), IsAntialias = true };
    canvas.DrawCircle(frame.Width * 0.5f, frame.Height * 0.55f, 70, circlePaint);

}