using AttributeUI;
using AttributeUIRenderer;

var options = new CanvasWindowOptions
{
    Title = "AttributeUI Sample",
    Width = 1100,
    Height = 720,
    VSync = true
};

var view = new AttributeView("Window");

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