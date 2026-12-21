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

using var mainWindow = new AttributeWindow(options);
mainWindow.Initialize();

while (mainWindow.PumpFrame())
{
    Console.WriteLine("tihihi");
    // Run application logic here; the window is pumped once per iteration.
}