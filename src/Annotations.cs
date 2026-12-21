using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows.Media.Imaging;

namespace MaCapture;

// A et B conservent le sens du geste, y compris pour les flèches inversées.
sealed record Mark(string Tool, Point A, Point B, string Color, int Width, string? Text = null)
{
    internal static readonly string[] Colors = ["#e34a65", "#7961d4", "#2a85d6", "#20b6a7", "#e3ab33"];
    internal static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        RespectRequiredConstructorParameters = true
    };

    internal static Mark[] Validate(Mark[]? marks)
    {
        if (marks == null || marks.Any(m => m == null || !Colors.Contains(m.Color) ||
            m.Width is not (2 or 4 or 7) || m.Tool is not ("Rectangle" or "Ellipse" or "Ligne" or "Flèche" or "Texte") ||
            (m.Tool == "Texte" ? string.IsNullOrWhiteSpace(m.Text) : m.Text != null)))
            throw new InvalidDataException();
        return marks;
    }

    internal const double FontSize = 23;
    internal FontWeight Weight => Width switch { 2 => FontWeights.Normal, 4 => Semi, _ => Bold };
    internal FormattedText Label() => new(Text!, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, Weight, FontStretches.Normal), FontSize, BrushOf(Color), 1);

    internal Rect Bounds
    {
        get
        {
            if (Tool != "Texte") return new(A, B);
            var label = Label();
            return new(A.X, A.Y, label.WidthIncludingTrailingWhitespace, label.Height);
        }
    }

    internal bool Hit(Point p, double tolerance)
    {
        var b = Bounds;
        if (Tool == "Texte") return b.Contains(p);
        Geometry path = Tool switch
        {
            "Rectangle" => new RectangleGeometry(b),
            "Ellipse" => new EllipseGeometry(b),
            _ => new LineGeometry(A, B)
        };
        return path.StrokeContains(new Pen(Brushes.Black, Width + 2 * tolerance)
            { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, p);
    }
}

static class Annotations
{
    internal static DrawingImage Compose(ImageSource image, Mark[] marks, int selected = -1)
    {
        var extent = image is BitmapSource png ? new Rect(0, 0, png.PixelWidth, png.PixelHeight)
            : new Rect(0, 0, image.Width, image.Height);
        var group = new DrawingGroup { ClipGeometry = new RectangleGeometry(extent) };
        using (var d = group.Open())
        {
            d.DrawImage(image, extent);
            foreach (var m in marks)
            {
                var ink = BrushOf(m.Color);
                var pen = new Pen(ink, m.Width) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
                var b = new Rect(m.A, m.B);
                switch (m.Tool)
                {
                    case "Rectangle": d.DrawRectangle(null, pen, b); break;
                    case "Ellipse": d.DrawEllipse(null, pen, b.TopLeft + new Vector(b.Width / 2, b.Height / 2), b.Width / 2, b.Height / 2); break;
                    case "Texte": d.DrawText(m.Label(), m.A); break;
                    default:
                        d.DrawLine(pen, m.A, m.B);
                        if (m.Tool == "Flèche")
                        {
                            double angle = Math.Atan2(m.B.Y - m.A.Y, m.B.X - m.A.X);
                            double length = Math.Min(19, (m.B - m.A).Length);
                            Point Wing(double a) => m.B - new Vector(length * Math.Cos(a), length * Math.Sin(a));
                            var tip = new StreamGeometry();
                            using (var c = tip.Open())
                            {
                                c.BeginFigure(m.B, true, true);
                                c.LineTo(Wing(angle - .5), true, false);
                                c.LineTo(Wing(angle + .5), true, false);
                            }
                            d.DrawGeometry(ink, null, tip);
                        }
                        break;
                }
            }
            if (selected >= 0 && selected < marks.Length)
                d.DrawRectangle(null, new Pen(BrushOf("#8670df"), 2) { DashStyle = DashStyles.Dash },
                    Rect.Inflate(marks[selected].Bounds, 6, 6));
        }
        group.Freeze();
        return new DrawingImage(group);
    }
}
