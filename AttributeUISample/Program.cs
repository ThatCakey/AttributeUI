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
    new Panel(view){
        ForegroundColor = SKColor.Parse("#242023"),
        Position =  new Relative(0,0,1,1),
        Children = {

            new Panel (view){

                ForegroundColor = SKColor.Parse("#2d282c"),
                Position = new Anchored (0.5, 0.05, 800, 700, AnchorPoint.TopCenter),
                Children = {

                    new Text(view){
                        ForegroundColor = SKColor.Parse("#cbbbc8"),
                        Position = new Anchored (0.5, 0.05, 0, 200, AnchorPoint.TopCenter),
                        textcontent = "Welcome to the sample :D",
                        TextSize = 36,
                        TextAlign = SKTextAlign.Center
                    }


                }

            }

        }
    },

    new (view)
    {
        Position = new Absolute(100,100,50,50,AnchorPoint.Center),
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
    view._ViewElements[1].ForegroundColor = mainWindow.inputHandler.IsMouseButtonDown(0) 
        ? SKColor.Parse("#ff0000") // pressed
        : SKColor.Parse("#cbbbc8"); // not pressed
};

mainWindow.Closing += () => Console.WriteLine("Canvas window closed.");

mainWindow.Run();