using System.Globalization;

namespace MaCapture;

// Les fiches sont remplacées, jamais modifiées en place. Seule la démo utilise Variant.
record Sample(int Id, string Title, DateTime Date, string Category, string Tags, string Description,
    string Comment, bool Favorite, int Variant, Mark[] Marks)
{
    internal long? ImageId { get; init; }
    internal byte[]? Thumbnail { get; init; }
    internal ImageSource? Preview { get; init; }
    internal string[] Keywords => Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}

record Mark(string Tool, Point A, Point B, string Color, double Width)
{
    internal Rect Bounds => Tool == "Texte" ? new(A.X, A.Y - 24, 143, 30) : new(A, B);
}

static class Samples
{
    internal static List<Sample> Seed() =>
    [
        new(1, "Mon Bureau — Commandes", DateTime.Parse("14/11/2026 21:10"), "Interface", "Mon Bureau, UI", "Commandes rapides", "", true, 0,
            [new("Rectangle", new(230, 169), new(560, 274), "#e34a65", 4)]),
        new(2, "TRAME — Éditeur", DateTime.Parse("14/11/2026 19:32"), "Développement", "TRAME", "Éditeur de texte", "", false, 1,
            [new("Flèche", new(537, 153), new(397, 283), "#7961d4", 4)]),
        new(3, "Ma Médiathèque", DateTime.Parse("13/11/2026 10:20"), "Interface", "Médiathèque", "Vue catalogue", "", true, 2,
            [new("Ellipse", new(260, 170), new(535, 270), "#20b6a7", 4)]),
        new(4, "Capture 2026-11-13 09-05", DateTime.Parse("13/11/2026 09:05"), "", "", "", "", false, 0,
            []),
        new(5, "Chrome Organizer — Onglets", DateTime.Parse("12/11/2026 22:43"), "Documentation", "Chrome", "", "", false, 1,
            []),
        new(6, "Voyage — Glencoe", DateTime.Parse("11/11/2026 16:42"), "Voyages", "Écosse, Montagne", "Vue de la vallée", "Exemple de capture pour le prototype.", true, 3,
            [new("Ellipse", new(335, 250), new(620, 345), "#e3ab33", 5)]),
        new(7, "Logo Trucabule", DateTime.Parse("11/11/2026 14:23"), "Projets", "Trucabule", "Maquette de marque", "", false, 4,
            []),
        new(8, "Copropriété — Façade", DateTime.Parse("08/11/2026 09:05"), "Documentation", "Travaux", "Zones à repérer sur la façade", "", false, 5,
            []),
        new(9, "Architecture REPLI4C", DateTime.Parse("30/06/2026 16:10"), "Projets", "REPLI4C", "Schéma documentaire", "", false, 6,
            [new("Rectangle", new(320, 210), new(486, 295), "#7961d4", 4)]),
        new(10, "Arabe A1.1 — Leçon 2", DateTime.Parse("05/11/2026 17:40"), "Apprentissage", "Langues", "Support de cours", "", false, 7,
            [])
    ];

    static readonly DrawingGroup?[] scenes = new DrawingGroup[8];

    internal static DrawingImage Picture(Sample item, int selected = -1)
    {
        var group = new DrawingGroup { ClipGeometry = new RectangleGeometry(new Rect(0, 0, 800, 500)) };
        using (var d = group.Open())
        {
            d.DrawDrawing(scenes[item.Variant] ??= Scene(item.Variant));
            foreach (var m in item.Marks)
            {
                var ink = BrushOf(m.Color);
                var pen = new Pen(ink, m.Width) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
                var b = m.Bounds;
                switch (m.Tool)
                {
                    case "Rectangle": d.DrawRectangle(null, pen, b); break;
                    case "Ellipse": d.DrawEllipse(null, pen, b.TopLeft + new Vector(b.Width / 2, b.Height / 2), b.Width / 2, b.Height / 2); break;
                    case "Texte": Write(d, "Commentaire", m.A.X, m.A.Y, 23, m.Color); break;
                    default:
                        d.DrawLine(pen, m.A, m.B);
                        if (m.Tool == "Flèche")
                        {
                            double angle = Math.Atan2(m.B.Y - m.A.Y, m.B.X - m.A.X);
                            Point Wing(double a) => m.B - new Vector(19 * Math.Cos(a), 19 * Math.Sin(a));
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
            if (selected >= 0 && selected < item.Marks.Length)
                d.DrawRectangle(null, new Pen(BrushOf("#8670df"), 2) { DashStyle = DashStyles.Dash },
                    Rect.Inflate(item.Marks[selected].Bounds, 6, 6));
        }
        group.Freeze();
        return new DrawingImage(group);
    }

    static void Write(DrawingContext d, string text, double x, double y, double size, string color, bool centered = false,
        FontWeight? weight = null, string family = "Segoe UI")
    {
        var t = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            new Typeface(new FontFamily(family), FontStyles.Normal, weight ?? Bold, FontStretches.Normal), size, BrushOf(color), 1);
        d.DrawText(t, new(x - (centered ? t.Width / 2 : 0), y - t.Baseline));
    }

    static DrawingGroup Scene(int v)
    {
        var group = new DrawingGroup();
        using var d = group.Open();
        void Fill(string c, int x = 0, int y = 0, int w = 800, int h = 500) => d.DrawRectangle(BrushOf(c), null, new(x, y, w, h));
        void Oval(string c, int x, int y, int rx, int ry) => d.DrawEllipse(BrushOf(c), null, new(x, y), rx, ry);
        void Shape(string c, string path, int width = 0) => d.DrawGeometry(width == 0 ? BrushOf(c) : null,
            width == 0 ? null : new Pen(BrushOf(c), width), Geometry.Parse(path));
        switch (v)
        {
            case 3:
                var sky = Fade("#76c5fc", "#7fb46f");
                sky.GradientStops.Add(new GradientStop(BrushOf("#d5e7f7").Color, .6));
                d.DrawRectangle(sky, null, new(0, 0, 800, 500));
                for (int i = 0; i < 7; i++) Oval("#fff9ef", 80 + i * 130, 80 + i % 2 * 20, 80, 18);
                Shape("#4d6480", "M0 260L160 75 320 265 420 180 640 325 800 240 800 500 0 500Z");
                Shape("#66837b", "M0 312L167 120 320 320 420 225 800 340 800 500 0 500Z");
                Shape("#7e985e", "M0 350L230 250 450 350 590 260 800 365 800 500 0 500Z");
                Shape("#b39d55", "M0 420L300 325 540 390 800 360 800 500 0 500Z");
                Shape("#cde5d9", "M470 500C430 438 490 408 514 369C542 342 550 326 544 309L556 309C570 361 500 390 493 434L510 500");
                for (int i = 0; i < 47; i++) Oval(i % 2 == 1 ? "#957ba9" : "#87975a", i * 131 % 800, 438 + i * 23 % 63, 16 + i % 5 * 3, 7);
                break;
            case 4:
                Fill("#fffdf8");
                Write(d, "Trucabule", 400, 335, 65, "#14181f", true, FontWeights.Black);
                Shape("#17191e", "M190 250Q410 260 600 245", 6);
                Oval("#17191e", 407, 122, 31, 31);
                Shape("#17191e", "M404 165L402 232M400 190L315 215M403 189L475 216M402 232L360 265M402 232L452 264", 12);
                Shape("#f08035", "M389 170Q465 148 522 168", 15);
                break;
            case 5:
                Fill("#cfe5f6"); Fill("#cab89d", 70, 55, 655, 440); Fill("#e5d8c3", 83, 71, 630, 424);
                Fill("#b09a7d", 70, 52, 655, 24); Fill("#eee5d5", 108, 80, 570, 397);
                for (int row = 0; row < 4; row++)
                    for (int col = 0; col < 7; col++)
                    {
                        int x = 121 + col * 79, y = 103 + row * 87;
                        Fill("#b8cadd", x, y, 54, 65); Fill("#556274", x + 3, y + 4, 48, 54);
                        Fill("#b2c4d4", x + 7, y + 7, 40, 46); Fill("#d3bda2", x - 3, y + 59, 60, 7);
                    }
                for (int i = 0; i < 5; i++) Fill("#8a8378", 70, 72 + i * 87, 654, 2);
                break;
            case 6:
                Fill("#f4f7ff");
                Shape("#b8a2e8", "M255 225L320 120M255 225L320 325M492 120L557 225M492 325L557 225", 8);
                foreach (var (x, y, text) in new[] { (70, 180, "Corpus"), (295, 80, "Analyse"), (295, 292, "Annotations"), (534, 180, "REPLI4C") })
                {
                    d.DrawRoundedRectangle(BrushOf(x == 534 ? "#d1eeff" : "#e8dcff"), new Pen(BrushOf(x == 534 ? "#71b7e9" : "#b39bea"), 4), new(x, y, 193, 96), 17, 17);
                    Write(d, text, x + 96, y + 54, 26, "#49547c", true);
                }
                break;
            case 7:
                d.DrawRectangle(Fade("#ecf5fc", "#c3e3f6", 32), null, new(0, 0, 800, 500));
                Write(d, "العَرَبِيَّة", 400, 255, 95, "#244268", true, Bold, "Tahoma");
                Write(d, "Arabe A1.1 · Leçon 2", 400, 328, 33, "#244268", true);
                Write(d, "Exemple de capture de cours", 400, 374, 22, "#7b9cb4", true, FontWeights.Normal);
                break;
            default:
                Fill("#e7ecf4"); Fill(White, 17, 16, 766, 470);
                Fill(new[] { "#33475c", "#333c5b", "#3f596e" }[v], 17, 16, 766, 48);
                Oval("#f5797a", 40, 40, 6, 6); Oval("#f0cb73", 61, 40, 6, 6); Oval("#77c997", 82, 40, 6, 6);
                Write(d, new[] { "Mon Bureau — Atelier PowerShell", "TRAME — Éditeur", "Ma Médiathèque — Catalogue" }[v], 115, 46, 21, White);
                Fill("#dce5f1", 17, 64, 174, 422);
                for (int i = 0; i < 7; i++) Fill(i == 2 ? "#a49cdd" : "#b6c4d4", 32, 90 + i * 47, 123 - i % 3 * 16, 12);
                Fill("#fafbfd", 191, 64, 592, 422); Fill(White, 220, 84, 529, 57);
                Write(d, new[] { "Commandes rapides", "Document de travail", "Bibliothèque" }[v], 240, 120, 23, "#708099");
                for (int i = 0; i < 3; i++)
                {
                    int x = 222 + i * 175;
                    Fill(new[] { "#eeeeff", "#e5f8f3", "#fff1e6" }[i], x, 165, 159, 117);
                    Fill(new[] { "#a39bde", "#5bc6af", "#e1b171" }[i], x + 16, 185, 110, 14);
                    for (int j = 0; j < 3; j++) Fill("#c9d3df", x + 16, 222 + j * 17, 120 - j * 19, 7);
                }
                Fill(White, 222, 308, 527, 149);
                for (int i = 0; i < 6; i++) Fill(i % 2 == 1 ? "#d7deea" : "#bcc7d6", 244, 325 + i * 21, 453 - i % 3 * 47, 8);
                break;
        }
        return group;
    }
}
