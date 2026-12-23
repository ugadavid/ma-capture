// Tracés des SVG de docs/graphisme/ma-capture-prototype.html (viewBox 24 ou 64).
namespace MaCapture;

enum Symbol { Logo, Full, Area, Window, Pictures, Close, Pencil, Gallery, Help, Exit, Select, Rect, Ellipse, Arrow, Line, Text, Undo, Redo, Minus, Plus, Fit, Copy, Info, Delete, Export, Save, Edit, Photos, Question, Cross, Grid, Star, Unfiled, Add, Folder, List, Search, Filter, Down, Sort, More, Open, Remove, Minimize, Maximize, Restore }

static partial class Ui
{
    internal static Viewbox Icon(Symbol symbol, double size = 18, string color = Ink, bool filled = false)
    {
        int side = symbol == Symbol.Logo ? 64 : 24;
        var canvas = new Canvas { Width = side, Height = side, UseLayoutRounding = false };
        double stroke = symbol switch { Symbol.Logo => 5, <= Symbol.Close => 1.7, _ => 1.85 };
        void Shape(Geometry geometry, string? fill = null)
        {
            var path = new System.Windows.Shapes.Path
            {
                Data = geometry,
                StrokeThickness = stroke,
                Stroke = fill == null ? BrushOf(color) : null,
                Fill = filled ? BrushOf("#efb531") : fill == null ? null : BrushOf(fill == "currentColor" ? color : fill),
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeDashCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round
            };
            if (symbol is Symbol.Area or Symbol.Rect)
                path.StrokeDashArray = [4 / stroke, (symbol == Symbol.Area ? 3 : 2) / stroke];
            canvas.Children.Add(path);
        }
        switch (symbol)
        {
            case Symbol.Logo:
                Shape(Geometry.Parse("M9 24V13Q9 9 13 9H24 M40 9H51Q55 9 55 13V24 M55 40V51Q55 55 51 55H40 M24 55H13Q9 55 9 51V40"));
                Shape(new RectangleGeometry(new Rect(29, 34, 28, 21), 5, 5), "#effaff");
                Shape(new EllipseGeometry(new Point(43, 45), 6, 6), "#2977d7");
                break;
            case Symbol.Full:
                Shape(new RectangleGeometry(new Rect(3, 5, 18, 13), 2, 2));
                Shape(Geometry.Parse("M8 21h8M12 18v3"));
                break;
            case Symbol.Area:
                Shape(new RectangleGeometry(new Rect(4, 4, 16, 16), 2, 2));
                break;
            case Symbol.Window:
                Shape(new RectangleGeometry(new Rect(3, 4, 18, 16), 2, 2));
                Shape(Geometry.Parse("M3 9h18"));
                Shape(new EllipseGeometry(new Point(6.7, 6.5), 0.7, 0.7), "currentColor");
                Shape(new EllipseGeometry(new Point(9.3, 6.5), 0.7, 0.7), "currentColor");
                break;
            case Symbol.Pictures:
                Shape(new RectangleGeometry(new Rect(3, 4, 18, 16), 2, 2));
                Shape(new EllipseGeometry(new Point(16, 9), 1.7, 1.7), "currentColor");
                Shape(Geometry.Parse("m5 17 5-5 3 3 2-2 4 4"));
                break;
            case Symbol.Close:
                Shape(Geometry.Parse("M5 5l14 14M19 5 5 19"));
                break;
            case Symbol.Pencil:
                Shape(Geometry.Parse("m4 20 4.8-1.1L19.5 8.2a2.2 2.2 0 0 0-3.1-3.1L5.8 15.7 4 20Z"));
                Shape(Geometry.Parse("m13.7 7.8 3.1 3.1"));
                break;
            case Symbol.Gallery:
                Shape(new RectangleGeometry(new Rect(3, 4, 18, 16), 2, 2));
                Shape(new EllipseGeometry(new Point(16, 9), 1.5, 1.5));
                Shape(Geometry.Parse("m5 17 5-5 3 3 2-2 4 4"));
                break;
            case Symbol.Help:
                Shape(new EllipseGeometry(new Point(12, 12), 9, 9));
                Shape(Geometry.Parse("M9.2 9a3 3 0 0 1 5.7 1.3c0 1.7-2.8 2.5-2.8 4M12 17h.01"));
                break;
            case Symbol.Exit:
                Shape(Geometry.Parse("m5 5 14 14M19 5 5 19"));
                break;
            case Symbol.Select:
                Shape(Geometry.Parse("m5 3 14 10-7 1-3 7L5 3Z"));
                break;
            case Symbol.Rect:
                Shape(new RectangleGeometry(new Rect(3, 5, 18, 14), 2, 2));
                break;
            case Symbol.Ellipse:
                Shape(new EllipseGeometry(new Point(12, 12), 9, 7));
                break;
            case Symbol.Arrow:
                Shape(Geometry.Parse("M5 19 19 5M9 5h10v10"));
                break;
            case Symbol.Line:
                Shape(Geometry.Parse("M5 19 19 5"));
                break;
            case Symbol.Text:
                Shape(Geometry.Parse("M4 6h16M12 6v13M9 19h6"));
                break;
            case Symbol.Undo:
                Shape(Geometry.Parse("m9 14-5-5 5-5M4 9h9a7 7 0 0 1 0 14h-2"));
                break;
            case Symbol.Redo:
                Shape(Geometry.Parse("m15 14 5-5-5-5m5 5h-9a7 7 0 0 0 0 14h2"));
                break;
            case Symbol.Maximize:
                Shape(Geometry.Parse("M5 5H19V19H5Z"));
                break;
            case Symbol.Restore:
                Shape(Geometry.Parse("M4 8H16V20H4Z M8 8V4H20V16H16"));
                break;
            case Symbol.Minimize:
                Shape(Geometry.Parse("M5 12h14"));
                break;
            case Symbol.Minus:
                Shape(new EllipseGeometry(new Point(10.6, 10.6), 6.4, 6.4));
                Shape(Geometry.Parse("M7 10.6h7.2M15.5 15.5 21 21"));
                break;
            case Symbol.Plus:
                Shape(new EllipseGeometry(new Point(10.6, 10.6), 6.4, 6.4));
                Shape(Geometry.Parse("M7 10.6h7.2M10.6 7v7.2M15.5 15.5 21 21"));
                break;
            case Symbol.Fit:
                Shape(Geometry.Parse("M8 3H3v5m13-5h5v5M3 16v5h5m13-5v5h-5"));
                break;
            case Symbol.Copy:
                Shape(new RectangleGeometry(new Rect(8, 8, 12, 12), 2, 2));
                Shape(Geometry.Parse("M16 8V5a2 2 0 0 0-2-2H5a2 2 0 0 0-2 2v9a2 2 0 0 0 2 2h3"));
                break;
            case Symbol.Info:
                Shape(new EllipseGeometry(new Point(12, 12), 9, 9));
                Shape(Geometry.Parse("M12 11v5M12 7h.01"));
                break;
            case Symbol.Delete:
                Shape(Geometry.Parse("M4 7h16M10 4h4M6 7l1 13h10l1-13M10 11v6m4-6v6"));
                break;
            case Symbol.Export:
                Shape(Geometry.Parse("M12 3v12m-5-5 5 5 5-5M4 15v5h16v-5"));
                break;
            case Symbol.Save:
                Shape(Geometry.Parse("M4 4h13l3 3v13H4V4Z"));
                Shape(Geometry.Parse("M7 4v7h10V4M7 20v-6h10v6"));
                break;
            case Symbol.Edit:
                Shape(Geometry.Parse("M12 20h9M16.5 3.5a2.1 2.1 0 0 1 3 3L9 17l-4 1 1-4L16.5 3.5Z"));
                break;
            case Symbol.Photos:
                Shape(new RectangleGeometry(new Rect(3, 4, 18, 16), 2, 2));
                Shape(new EllipseGeometry(new Point(16, 9), 1.5, 1.5));
                Shape(Geometry.Parse("m5 17 5-5 3 3 2-2 4 4"));
                break;
            case Symbol.Question:
                Shape(new EllipseGeometry(new Point(12, 12), 9, 9));
                Shape(Geometry.Parse("M9.1 9a3 3 0 0 1 5.8 1c0 1.7-2.9 2.4-2.9 4M12 17h.01"));
                break;
            case Symbol.Cross:
                Shape(Geometry.Parse("M5 5 19 19M19 5 5 19"));
                break;
            case Symbol.Grid:
                Shape(new RectangleGeometry(new Rect(3, 3, 7, 7), 1, 1));
                Shape(new RectangleGeometry(new Rect(14, 3, 7, 7), 1, 1));
                Shape(new RectangleGeometry(new Rect(3, 14, 7, 7), 1, 1));
                Shape(new RectangleGeometry(new Rect(14, 14, 7, 7), 1, 1));
                break;
            case Symbol.Star:
                Shape(Geometry.Parse("m12 2.5 3 6.4 7 1-5 4.9 1.2 7-6.2-3.3-6.2 3.3 1.2-7-5-4.9 7-1L12 2.5Z"));
                break;
            case Symbol.Unfiled:
                Shape(Geometry.Parse("M11 5H5a2 2 0 0 0-2 2v12a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2v-6"));
                Shape(Geometry.Parse("m14 4 6 6M12 12 20 4l-2-2-8 8-1 4 4-1"));
                break;
            case Symbol.Add:
                Shape(Geometry.Parse("M12 4v16M4 12h16"));
                break;
            case Symbol.Folder:
                Shape(Geometry.Parse("M3 7V5a2 2 0 0 1 2-2h5l2 3h7a2 2 0 0 1 2 2v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V7Z"));
                break;
            case Symbol.List:
                Shape(Geometry.Parse("M8 5h13M8 12h13M8 19h13"));
                Shape(Geometry.Parse("M3 5h.01M3 12h.01M3 19h.01"));
                break;
            case Symbol.Search:
                Shape(new EllipseGeometry(new Point(10.5, 10.5), 7.2, 7.2));
                Shape(Geometry.Parse("m16 16 5 5"));
                break;
            case Symbol.Filter:
                Shape(Geometry.Parse("M3 5h18l-7 8v6l-4-2v-4L3 5Z"));
                break;
            case Symbol.Down:
                Shape(Geometry.Parse("m7 10 5 5 5-5"));
                break;
            case Symbol.Sort:
                Shape(Geometry.Parse("M7 3v18m-4-4 4 4 4-4M17 21V3m-4 4 4-4 4 4"));
                break;
            case Symbol.More:
                Shape(new EllipseGeometry(new Point(5, 12), 1, 1));
                Shape(new EllipseGeometry(new Point(12, 12), 1, 1));
                Shape(new EllipseGeometry(new Point(19, 12), 1, 1));
                break;
            case Symbol.Open:
                Shape(new RectangleGeometry(new Rect(3, 3, 18, 18), 2, 2));
                Shape(Geometry.Parse("M8 16 16 8m-6 0h6v6"));
                break;
            case Symbol.Remove:
                Shape(Geometry.Parse("M4 7h16M10 4h4M6 7l1 13h10l1-13M10 11v6m4-6v6"));
                break;
        }
        return new Viewbox { Width = size, Height = size, Child = canvas, VerticalAlignment = VerticalAlignment.Center };
    }
}
