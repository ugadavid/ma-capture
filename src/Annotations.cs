using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Media.Imaging;

namespace MaCapture;

// A et B conservent le sens du geste, y compris pour les flèches inversées.
sealed record Mark(string Tool, Point A, Point B, string Color, int Width, string? Text = null)
{
    internal static readonly int[] StrokeWidths = [2, 4, 7, 10, 15, 20, 30];
    internal static readonly int[] TextWeights = [2, 4, 7];
    internal static readonly string[] Colors = ["#e34a65", "#7961d4", "#2a85d6", "#20b6a7", "#e3ab33"];
    internal static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        RespectRequiredConstructorParameters = true
    };

    internal static Mark[] Validate(Mark[]? marks)
    {
        if (marks == null || marks.Any(m => m == null || !Colors.Contains(m.Color) ||
            !(m.Tool == "Texte" ? TextWeights : StrokeWidths).Contains(m.Width) || m.Tool is not ("Rectangle" or "Ellipse" or "Ligne" or "Flèche" or "Texte") ||
            (m.Tool == "Texte" ? string.IsNullOrWhiteSpace(m.Text) || m.TextSize is < 8 or > 200 : m.Text != null || m.TextSize != null)))
            throw new InvalidDataException();
        return marks;
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? TextSize { get; init; }
    internal double FontSize => TextSize ?? 23;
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

    internal Point[] Handles => Tool switch
    {
        "Texte" => [Bounds.BottomRight],
        "Rectangle" or "Ellipse" => [A, new(B.X, A.Y), B, new(A.X, B.Y)],
        _ => [A, B]
    };

    // Rentrer les poignées dans le cadre, y compris pour un texte plus large que la prise.
    internal Point[] VisibleHandles(double width, double height, double scale)
    {
        double x = Math.Min(4 / scale, width / 2), y = Math.Min(4 / scale, height / 2);
        return Handles.Select(p => new Point(Math.Clamp(p.X, x, width - x),
            Math.Clamp(p.Y, y, height - y))).ToArray();
    }

    internal Mark Inside(double width, double height)
    {
        var b = Bounds;
        var shift = new Vector(Math.Clamp(b.X, 0, Math.Max(0, width - b.Width)) - b.X,
            Math.Clamp(b.Y, 0, Math.Max(0, height - b.Height)) - b.Y);
        return this with { A = A + shift, B = B + shift };
    }

    internal Mark Drag(int handle, Vector delta, double width, double height)
    {
        if (delta.LengthSquared == 0) return this;
        if (handle < 0) return (this with { A = A + delta, B = B + delta }).Inside(width, height);
        if (Tool == "Texte")
        {
            var diagonal = Bounds.BottomRight - A;
            var size = Math.Clamp(Math.Round(FontSize * (1 + delta * diagonal / diagonal.LengthSquared)), 8, 200);
            return size == FontSize ? this : (this with { TextSize = size == 23 ? null : size }).Inside(width, height);
        }
        var point = Handles[handle] + delta;
        point = new(Math.Clamp(point.X, 0, width), Math.Clamp(point.Y, 0, height));
        if (Tool is "Ligne" or "Flèche")
            return handle == 0 ? this with { A = point } : this with { B = point };
        return handle switch
        {
            0 => this with { A = point },
            1 => this with { A = new(A.X, point.Y), B = new(point.X, B.Y) },
            2 => this with { B = point },
            _ => this with { A = new(point.X, A.Y), B = new(B.X, point.Y) }
        };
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
    internal static DrawingImage Compose(ImageSource image, Mark[] marks, int selected = -1, double scale = 1)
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
                        if (m.Tool == "Ligne" || m.Width <= 7) d.DrawLine(pen, m.A, m.B);
                        if (m.Tool == "Flèche")
                        {
                            var direction = m.B - m.A;
                            double angle = Math.Atan2(direction.Y, direction.X);
                            double length = Math.Min(m.Width <= 7 ? 19 : 3 * m.Width, direction.Length);
                            if (m.Width > 7 && direction.Length > length * .8)
                            {
                                pen.EndLineCap = PenLineCap.Flat;
                                d.DrawLine(pen, m.A, m.B - direction * (length * .8 / direction.Length));
                            }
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
            {
                var mark = marks[selected];
                var violet = BrushOf("#7653d6");
                d.DrawRectangle(null, new Pen(violet, 1.5 / scale) { DashStyle = DashStyles.Dash },
                    Rect.Inflate(mark.Bounds, 5 / scale, 5 / scale));
                foreach (var point in mark.VisibleHandles(extent.Width, extent.Height, scale))
                    d.DrawEllipse(Brushes.White, new Pen(violet, 2 / scale), point, 4 / scale, 4 / scale);
            }
        }
        group.Freeze();
        return new DrawingImage(group);
    }
}
