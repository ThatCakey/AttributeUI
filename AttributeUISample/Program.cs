using AttributeUI;
using AttributeUIRenderer;

var options = new CanvasWindowOptions
{
    Title = "AttributeUI Sample",
    Width = 1100,
    Height = 720,
    VSync = true,
    ConfigureWindow = window => window.Closing += () => Console.WriteLine("Canvas window closed.")
};

AttributeWindow mainwindow = new AttributeWindow(options);