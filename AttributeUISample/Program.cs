using AttributeUI;
using SkiaSharp;
using AttributeUIRenderer;

var options = new CanvasWindowOptions
{
    Title = "AttributeUI Sample",
    Width = 1100,
    Height = 720,
    DesignDpi = 96f,
    VSync = true
};

var view = new AttributeView("Window");
view._ViewElements = new()
{
    new AttributeUIElement(view)
    {
        Position = new Fixed(50, 50, 500, 500),
        ForegroundColor = SKColors.DarkGray,
        Children =
        {
            new AttributeUIElement(view)
            {
                Position = new Relative(0.05, 0.05, 0.9, 0.9),
                Children =
                {
                    new Panel(view)
                    {
                        Position = new Relative(0.05, 0.05, 0.9, 0.9),
                        ForegroundColor = SKColors.Chartreuse
                    }
                }
            }
        }
    }
};

using var mainWindow = new AttributeWindow(options, view);

mainWindow.Startup += () =>
{
    Console.WriteLine("Canvas window started.");
};

mainWindow.Update += deltaSeconds =>
{
    // Update application/UI state here. Keep this callback short.
};

mainWindow.Closing += () => Console.WriteLine("Canvas window closed.");

mainWindow.Run();