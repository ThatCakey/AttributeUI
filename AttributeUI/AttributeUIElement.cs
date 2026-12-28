using AttributeUIRenderer;
using SkiaSharp;

namespace AttributeUI;

public class AttributeUIElement
{
	// Class structure plan

	// Constructor variables
	public AttributeView View;
	public AttributeUIElement(AttributeView view)
	{
		View = view;
	}

	// Other variables
	public AttributeUIElement? Parent;
	public List<AttributeUIElement> Children = new();
	public ScreenArea Purview = new(new Vector2(0, 0), new Vector2(0, 0));
	public Positioner Position = new Positioner();
	public SKColor ForegroundColor = SKColors.Black;

	// Smart variables and tooling

	// <summary> ID of the object, will return null if none has been set.
	public string ID
	{
		get { return _id; }
		set
		{
			if (View.RegisterID(value, this, _id))
			{
				_id = value;
			}
		}
	}
	private string? _id;

	// Private functions

	// Public functions
	public void UpdatePurview(ScreenArea Parent, CanvasFrame frame)
	{
		Purview = Position.GetPurview(Parent, frame);

		foreach (var child in Children)
		{
			if (child == this) throw new InvalidOperationException($"You're your own grandpa :/ ({this} has itself as a child)");

			child.UpdatePurview(Purview, frame);
		}
	}

	public void RegisterPath(string ParentPath)
	{
		string path = $"{ParentPath.TrimEnd('/')}";

		View.RegisterPath(path, this);

		path += $"/{this.ToString().ToLowerInvariant()}";

		View.RegisterPath(path, this);

		int ChildNum = 0;
		foreach (var child in Children)
		{
			child.RegisterPath(path + $"[{ChildNum}]");
			ChildNum++;
		}
	}

	public virtual void DrawElement(SKCanvas canvas, CanvasFrame frame)
	{

		using var paint = new SKPaint
		{
			Color = ForegroundColor,

			IsAntialias = true
		};

		var bounds = new SKRect(
			Purview.TopLeft.X,
			Purview.TopLeft.Y,
			Purview.BottomRight.X,
			Purview.BottomRight.Y);

		canvas.DrawOval(bounds, paint);

		foreach (var child in Children)
		{
			child.DrawElement(canvas, frame);
		}
	}
	public override string ToString()
	{
		return "UIElement";
	}

}

public class Panel : AttributeUIElement
{
	public Panel(AttributeView view)
	: base(view)
	{
	}
	public override void DrawElement(SKCanvas canvas, CanvasFrame frame)
	{

		using var paint = new SKPaint
		{
			Color = ForegroundColor,

			IsAntialias = true
		};

		var bounds = new SKRect(
			Purview.TopLeft.X,
			Purview.TopLeft.Y,
			Purview.BottomRight.X,
			Purview.BottomRight.Y);

		canvas.DrawRect(bounds, paint);

		foreach (var child in Children)
		{
			child.DrawElement(canvas, frame);
		}

		//base.DrawElement(canvas, frame);
	}
	public override string ToString()
	{
		return "Panel";
	}
}

public class Text : AttributeUIElement
{
	public string textcontent = "";
	public int TextSize = 24;
	public SKTextAlign TextAlign = SKTextAlign.Left;
	public Text(AttributeView view)
	: base(view)
	{
	}
	public override string ToString()
	{
		return "Text";
	}
	public override void DrawElement(SKCanvas canvas, CanvasFrame frame)
	{

		using var titlePaint = new SKPaint
		{
			Color = ForegroundColor,
			TextSize = TextSize,
			TextAlign = TextAlign,
			IsAntialias = true
		};

		var bounds = new SKRect(
			Purview.TopLeft.X,
			Purview.TopLeft.Y,
			Purview.BottomRight.X,
			Purview.BottomRight.Y);

		float availableWidth = bounds.Width;
		float lineHeight = TextSize * 1.25f;
		float x = bounds.Left;
		float y = bounds.Top - titlePaint.FontMetrics.Ascent;

		foreach (string line in WrapText(titlePaint, textcontent, availableWidth))
		{
			if (y - titlePaint.FontMetrics.Ascent > bounds.Bottom)
				break;

			canvas.DrawText(line, x, y, titlePaint);
			y += lineHeight;
		}

		foreach (var child in Children)
		{
			child.DrawElement(canvas, frame);
		}

		//base.DrawElement(canvas, frame);
	}

	private static List<string> WrapText(SKPaint paint, string text, float maxWidth)
	{
		var lines = new List<string>();
		var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		var currentLine = "";

		foreach (var word in words)
		{
			string candidate = string.IsNullOrEmpty(currentLine)
				? word
				: $"{currentLine} {word}";

			if (paint.MeasureText(candidate) <= maxWidth)
			{
				currentLine = candidate;
			}
			else
			{
				if (!string.IsNullOrEmpty(currentLine))
					lines.Add(currentLine);

				currentLine = word;
			}
		}

		if (!string.IsNullOrEmpty(currentLine))
			lines.Add(currentLine);

		return lines;
	}
}
