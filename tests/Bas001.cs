using System.Windows;
using MaCapture;
using static MaCapture.ScreenCapture;

static partial class Recette
{
    const string Gone = "La fenêtre a disparu, a bougé ou est masquée.";
    const string Changed = "La configuration des écrans a changé.";
    const string EmptyZone = "Zone vide ou hors écran.";

    // EX-01 : la fenêtre bouge, même si sa partie visible conserve les mêmes bornes.
    static int MovingWindow()
    {
        Display screen = new(1, new(0, 0, 1600, 900), 1);
        Display[] screens = [screen];
        Int32Rect before = new(-1, 50, 1601, 100), after = new(0, 50, 1601, 100);
        Int32Rect expected = new(0, 50, 1600, 100);
        var pick = new Selection(screens, new(500, 60), screen.Clip(before), 42);
        Check(pick.Validate(screens, 42, before) == expected, "fenêtre stable");
        try
        {
            var accepted = pick.Validate(screens, 42, after);
            Console.Error.WriteLine($"Déplacement de 1 px accepté avant lecture : {accepted}");
            return 1;
        }
        catch (CaptureFailure e) when (e.Message == Gone)
        {
            Console.WriteLine("OK déplacement refusé");
            return 0;
        }
    }

    static void TestBas001()
    {
        Display g = new(1, new(-1200, -100, 1200, 1600), 1.25);
        Display p = new(2, new(0, 0, 1600, 900), 1);
        Display h = new(3, new(0, -900, 1600, 900), 2);
        Display d = new(4, new(1600, 100, 900, 1600), 1.5);
        Display[] screens = [g, p, h, d];

        void PointOn(string id, Pixel point, Display? expected) =>
            Check(ScreenCapture.At(screens, point) == expected &&
                screens.All(s => s.Contains(point) == (s == expected)), id);

        PointOn("A01 trois écrans au raccord", new(0, 0), p);
        PointOn("A02 sous le moniteur haut", new(800, 0), p);
        PointOn("A04 vide au-dessus du portrait", new(1600, 0), null);

        static bool Validated(Selection pick, Display[] current, Int32Rect expected,
            Int32Rect bounds = default, string refusal = null)
        {
            try
            {
                var read = pick.Validate(current, pick.Window, bounds);
                return refusal == null && read == expected;
            }
            catch (CaptureFailure e) when (e.Message == refusal) { return true; }
        }

        void Drag(string id, Display screen, Pixel start, Pixel end, Int32Rect expected, Rect? frame = null, Display[] layout = null)
        {
            layout ??= screens;
            var zone = screen.Zone(1, start, end, default);
            var pick = new Selection(layout, start, zone);
            Check(ScreenCapture.At(layout, start) == screen && zone == expected &&
                screen.Region(start, end) == expected &&
                Validated(pick, layout, expected, refusal: expected.IsEmpty ? EmptyZone : null) &&
                (frame == null || SameFrame(screen.Frame(zone), frame.Value)),
                $"{id} attendu {expected}, obtenu {zone}");
        }

        // Les tiers de DIP ne sont pas représentables exactement en double.
        static bool SameFrame(Rect a, Rect b) =>
            Math.Abs(a.X - b.X) < 1e-9 && Math.Abs(a.Y - b.Y) < 1e-9 &&
            Math.Abs(a.Width - b.Width) < 1e-9 && Math.Abs(a.Height - b.Height) < 1e-9;

        Display small = new(5, new(0, 0, 100, 100), 1);
        // B02–05 : décaler aussi le second axe pour éviter quatre zones vides.
        Drag("B01 inverse", small, new(80, 80), new(20, 20), new(20, 20, 60, 60), layout: [small]);
        Drag("B02 gauche", small, new(50, 50), new(-20, 60), new(0, 50, 50, 10), layout: [small]);
        Drag("B03 droite", small, new(50, 50), new(120, 60), new(50, 50, 50, 10), layout: [small]);
        Drag("B04 haut", small, new(50, 50), new(60, -30), new(50, 0, 10, 50), layout: [small]);
        Drag("B05 bas", small, new(50, 50), new(60, 130), new(50, 50, 10, 50), layout: [small]);
        Drag("B06 gauche et bas", small, new(60, 40), new(-10, 120), new(0, 40, 60, 60), layout: [small]);

        // Témoin du brief hors concours, sur les écrans du banc initial.
        Display left = new(6, new(-1920, -180, 1920, 1080), 1.25);
        Drag("Calibration 125 % vers 100 %", left, new(-101, 21), new(15, 73),
            new(-101, 21, 101, 52), new(1455.2, 160.8, 80.8, 41.6), [left, new(7, new(0, 0, 1920, 1080), 1)]);

        // C02–04 : déplacements positifs déduits des dimensions proposées.
        Drag("C02 verticale", p, new(100, 100), new(100, 600), Int32Rect.Empty);
        Drag("C03 horizontale", p, new(100, 100), new(600, 100), Int32Rect.Empty);
        Drag("C04 un pixel", p, new(100, 100), new(101, 101), new(100, 100, 1, 1));
        // C05 décrit des bornes physiques, sans positions de souris exploitables.
        Int32Rect last = new(1599, 899, 1, 1);
        Pixel corner = new(1599, 899);
        Check(ScreenCapture.At(screens, corner) == p && p.Clip(last) == last &&
            Validated(new(screens, corner, last), screens, last), "C05 dernier pixel physique");

        // D01, D03, D05 : tailles de Basile, origine locale (1,1) px ajoutée.
        // On vérifie les bornes, sans inventer les gestes absents.
        void Physical(string id, Display screen, Int32Rect area, Rect expected)
        {
            Pixel point = new(area.X, area.Y);
            Check(ScreenCapture.At(screens, point) == screen && screen.Clip(area) == area &&
                SameFrame(screen.Frame(area), expected) &&
                Validated(new(screens, point, area), screens, area), id);
        }

        Physical("D01 portrait gauche", g, new(-1199, -99, 1199, 1599), new(.8, .8, 959.2, 1279.2));
        Physical("D03 tiers", d, new(1601, 101, 899, 1599), new(2d/3, 2d/3, 1798d/3, 1066));
        Drag("D04 cadre entier", d, new(1600, 100), new(2499, 1699),
            new(1600, 100, 900, 1600), new(0, 0, 600, 3200d/3));
        Physical("D05 demi-unités", h, new(1, -899, 1599, 899), new(.5, .5, 799.5, 449.5));

        void WindowOn(string id, Display screen, Pixel click, Int32Rect bounds, Int32Rect expected,
            Int32Rect? moved = null, Display[] current = null, string refusal = null)
        {
            var zone = screen.Zone(2, click, click, bounds);
            var pick = new Selection(screens, click, zone, 42);
            Check(ScreenCapture.At(screens, click) == screen && screen.Clip(bounds) == expected &&
                zone == expected && Validated(pick, screens, expected, bounds) &&
                (refusal == null || Validated(pick, current ?? screens, expected, moved ?? bounds, refusal)), id);
        }

        Int32Rect spanning = new(-100, 0, 1700, 500);
        WindowOn("E01 côté gauche", g, new(-50, 100), spanning, new(-100, 0, 100, 500));
        WindowOn("E02 côté principal", p, new(50, 100), spanning, new(0, 0, 1600, 500));

        Pixel click = new(800, -450);
        var full = h.Zone(0, click, click, default);
        Int32Rect upper = new(0, -900, 1600, 900);
        Check(ScreenCapture.At(screens, click) == h && full == upper &&
            Validated(new(screens, click, full), screens, upper), "E03 plein écran supérieur");

        Int32Rect initial = new(0, 0, 1600, 900);
        WindowOn("E04 décalage visible", p, new(800, 450), initial, initial,
            moved: new(1, 0, 1600, 900), refusal: Gone);
        WindowOn("E06 seule échelle modifiée", p, new(800, 450), initial, initial,
            current: [g, p with { Scale = 1.5 }, h, d], refusal: Changed);
    }
}