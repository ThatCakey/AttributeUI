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
                Position = new UniversalPositioner (Length.Fixed(50), Length.Fixed(50), 
                                                    Length.SubtractFromParent(100), Length.SubtractFromParent(100), 
                                                    AnchorPoint.TopLeft),
                Children = {

                    new Text(view){
                        ForegroundColor = SKColor.Parse("#e7e7e7"),
                        Position = new Relative (0, 0, 1, 1, AnchorPoint.TopLeft),
                        textcontent = "Welcome to the sample :D Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.",
                        TextSize = 24,
                        TextAlign = SKTextAlign.Left
                    }


                }

            }

        }
    },

    new (view)
    {
        Position = new Absolute(100,100,10,10,AnchorPoint.Center),
        ForegroundColor = SKColor.Parse("#ff0000"),
        ID = "Pointer"
    }

};

using var mainWindow = new AttributeWindow(options, view);

mainWindow.Startup += () =>
{
    Console.WriteLine("Canvas window started.");
    view.GetElementByPath("[0]/panel[0]/panel[0]/text").ForegroundColor = SKColor.Parse("#ff00ff");
};

mainWindow.Update += deltaSeconds =>
{
    // Update application/UI state here. Keep this callback short.
    view._ViewElements[1].Position.setPosition(mainWindow.inputHandler.mouseposition);
    
    var pointer = view.GetElementByID("Pointer");

    if(pointer == null) return;

    if (mainWindow.inputHandler.IsMouseButtonDown(MouseButton.Left))
    {
        pointer.ForegroundColor = SKColor.Parse("#ff0000");
    }
    else if (mainWindow.inputHandler.IsMouseButtonDown(MouseButton.Right))
    {
        pointer.ForegroundColor = SKColor.Parse("#00ff1e");
    }
    else if (mainWindow.inputHandler.IsMouseButtonDown(MouseButton.Middle))
    {
        pointer.ForegroundColor = SKColor.Parse("#3c00ff");
    }
    else
    {
        pointer.ForegroundColor = SKColor.Parse("#cbbbc8");
    }
    
};

mainWindow.Closing += () => Console.WriteLine("Canvas window closed.");

mainWindow.Run();