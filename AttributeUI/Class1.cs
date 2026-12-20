using AttributeUIRenderer;
using SkiaSharp;


namespace AttributeUI;

public class AttributeWindow
{
    private CanvasWindowOptions WindowOptions;
    public AttributeWindow(CanvasWindowOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        WindowOptions = options;

        using var app = new CanvasWindow(options, DrawCanvas);
        app.Run();
    }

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
        canvas.DrawText($"{frame.Width} × {frame.Height} px  |  {frame.ElapsedSeconds:F1}s", 48, 112, infoPaint);

        using var circlePaint = new SKPaint { Color = new SKColor(100, 181, 246), IsAntialias = true };
        canvas.DrawCircle(frame.Width * 0.5f, frame.Height * 0.55f, 70, circlePaint);

    }

}

public class View
{

}

public class UIElement
{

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