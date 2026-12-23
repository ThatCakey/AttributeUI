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
        //wow such ui
        // A 500×500 dark-gray element, offset 50 pixels from the canvas origin.
        new AttributeUIElement(
            position: new Fixed(50, 50, 500, 500),
            foregroundColor: SKColors.DarkGray,
            children: new List<AttributeUIElement>
            {
                // Inset the child by 5% on each side, leaving 90% of the parent size.
                new AttributeUIElement(
                    position: new Relative(0.05, 0.05, 0.9, 0.9),
                    children: new List<AttributeUIElement>
                    {
                        // A chartreuse panel, likewise inset within its parent.
                        new Panel
                        {
                            Position = new Relative(0.05, 0.05, 0.9, 0.9),
                            ForegroundColor = SKColors.Chartreuse
                        }
                    })
            })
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