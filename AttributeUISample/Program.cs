using AttributeUI;
using SkiaSharp;
using AttributeUIRenderer;
using Silk.NET.Input;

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
    new Panel(view){
        ForegroundColor = SKColor.Parse("#242023"),
        Position =  new Relative(0,0,1,1),
        Children = {

            new Panel (view){

                ForegroundColor = SKColor.Parse("#2d282c"),
                Position = new Anchored (0.5, 0.05, 800, 700, AnchorPoint.TopCenter),
                Children = {

                    new Text(view){
                        ForegroundColor = SKColor.Parse("#e7e7e7"),
                        Position = new Anchored (0.5, 0.05, 500, 500, AnchorPoint.TopCenter),
                        textcontent = "Welcome to the sample :D its pretty damn cool actually and now the text can wrap around the bounds",
                        TextSize = 36,
                        TextAlign = SKTextAlign.Left
                    }


                }

            }

        }
    },

    new (view)
    {
        Position = new Absolute(100,100,10,10,AnchorPoint.Center),
        ForegroundColor = SKColor.Parse("#ff0000")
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
    view._ViewElements[1].Position.setPosition(mainWindow.inputHandler.mouseposition);
    
    if (mainWindow.inputHandler.IsMouseButtonDown(MouseButton.Left))
    {
        view._ViewElements[1].ForegroundColor = SKColor.Parse("#ff0000");
    }
    else if (mainWindow.inputHandler.IsMouseButtonDown(MouseButton.Right))
    {
        view._ViewElements[1].ForegroundColor = SKColor.Parse("#00ff1e");
    }
    else if (mainWindow.inputHandler.IsMouseButtonDown(MouseButton.Middle))
    {
        view._ViewElements[1].ForegroundColor = SKColor.Parse("#3c00ff");
    }
    else
    {
        view._ViewElements[1].ForegroundColor = SKColor.Parse("#cbbbc8");
    }
};

mainWindow.Closing += () => Console.WriteLine("Canvas window closed.");

mainWindow.Run();