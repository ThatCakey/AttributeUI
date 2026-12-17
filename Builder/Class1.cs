using AttributeUIRenderer;
using Silk.NET.Windowing;

namespace AttributeUI;

public class Window
{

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