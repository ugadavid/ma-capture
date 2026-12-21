namespace MaCapture;

// Interactions de présentation limitées au jeu fictif 800 × 500.
sealed partial class Workshop
{
    string tool = "Sélection", colorChoice = "#e34a65";
    int thickness = 4, selected = -1;
    double zoom = 1;
    readonly List<Mark[]> undo = [], redo = [];

    UIElement CanvasArea()
    {
        zoomLabel = Label($"{zoom:P0}", 12, Ink, Bold);
        zoomLabel.TextAlignment = TextAlignment.Center;
        var viewport = Scroll(Box(null), true);
        picture = new Image { Stretch = System.Windows.Media.Stretch.Fill, Cursor = tool == "Sélection" ? Cursors.Arrow : Cursors.Cross };
        void Resize(double value)
        {
            zoom = Math.Clamp(value, .5, 1.8);
            zoomLabel.Text = $"{Math.Round(zoom * 100)} %";
            picture.Width = Math.Max(100, viewport.ViewportWidth - 24) * zoom;
            picture.Height = picture.Width * 5 / 8;
            if (original != null)
            {
                var image = original.Image;
                double fit = Math.Min(Math.Max(1, viewport.ActualWidth - 24) / image.PixelWidth,
                    Math.Max(1, viewport.ActualHeight - 24) / image.PixelHeight);
                picture.Width = image.PixelWidth * fit * zoom;
                picture.Height = image.PixelHeight * fit * zoom;
            }
        }
        var scale = Row(Mini(Symbol.Minus, "Zoom arrière", () => Resize(zoom - .2)),
            Mini(Symbol.Plus, "Zoom avant", () => Resize(zoom + .2)).Pad(5),
            Size(Box(zoomLabel, White, 9, "#e2e5f0"), 60, 34).Pad(5), Mini(Symbol.Fit, "Adapter", () => Resize(1)).Pad(5));
        var edit = Row(Mini(Symbol.Copy, "Copier l’image", () => Notify("Démonstration · aucune image copiée.")),
            Mini(Symbol.Undo, "Annuler", () => History(false)).Pad(5), Mini(Symbol.Redo, "Rétablir", () => History(true)).Pad(5));
        edit.HorizontalAlignment = Right;
        var controls = Docked(Dock.Left, scale, edit).Pad(11, 0, 11);
        var bar = Size(Box(controls, White, edge: "#e5e8f1"), 0, 62);
        bar.Background = Fade(White, "#fbfbff");
        bar.CornerRadius = new(15, 15, 0, 0);
        bar.BorderThickness = new(0, 0, 0, 1);
        bar.SizeChanged += (_, _) =>
        {
            bool compact = bar.ActualWidth < 341;
            bar.Height = compact ? 99 : 62;
            DockPanel.SetDock(scale, compact ? Dock.Top : Dock.Left);
            scale.Margin = new(0, compact ? 7 : 0, 0, 0);
        };
        var area = Box(viewport, "#f0f2f9");
        area.CornerRadius = new(0, 0, 15, 15);
        if (draft == null)
        {
            var empty = Label("Aucune capture en cours", 15, "#718099", Semi);
            empty.TextAlignment = TextAlignment.Center;
            area.Child = empty;
        }
        else
        {
            picture.Source = demo ? Samples.Picture(draft, selected) : original!.Image;
            Shadow(picture, 14, 3, .15);
            viewport.Content = picture.Pad(12, 12, 12, 12);
            viewport.HorizontalContentAlignment = HorizontalAlignment.Center;
            viewport.VerticalContentAlignment = VerticalAlignment.Center;
            if (demo)
            {
                viewport.ScrollChanged += (_, e) => { if (e.ViewportWidthChange != 0) Resize(zoom); };
                Gestures();
            }
            else viewport.SizeChanged += (_, _) => Resize(zoom);
        }
        return Docked(Dock.Top, bar, area);
    }

    void ChangeMarks(Mark[] marks)
    {
        if (draft!.Marks.SequenceEqual(marks))
        {
            picture.Source = Samples.Picture(draft, selected);
            return;
        }
        undo.Add(draft.Marks);
        if (undo.Count > 30) undo.RemoveAt(0);
        redo.Clear();
        Modify(draft with { Marks = marks });
        picture.Source = Samples.Picture(draft, selected);
    }

    void History(bool forward)
    {
        var from = forward ? redo : undo;
        if (from.Count == 0) return;
        (forward ? undo : redo).Add(draft!.Marks);
        selected = -1;
        Modify(draft with { Marks = from[^1] });
        from.RemoveAt(from.Count - 1);
        picture.Source = Samples.Picture(draft);
    }

    void EditorKeys(KeyEventArgs e)
    {
        if (!demo) return;
        bool ctrl = Keyboard.Modifiers == ModifierKeys.Control;
        if (ctrl && e.Key == Key.S) Save();
        else if (Keyboard.FocusedElement is TextBox) return;
        else if (ctrl && e.Key is Key.Z or Key.Y) History(e.Key == Key.Y);
        else if (e.Key == Key.Delete && selected >= 0)
        {
            var marks = draft!.Marks.Where((_, i) => i != selected).ToArray();
            selected = -1;
            ChangeMarks(marks);
        }
        else return;
        e.Handled = true;
    }

    void Gestures()
    {
        Point anchor = default;
        Point Position(MouseEventArgs e)
        {
            Point p = e.GetPosition(picture);
            return new(p.X * 800 / picture.ActualWidth, p.Y * 500 / picture.ActualHeight);
        }
        Mark[] Preview(Point p)
        {
            if (selected < 0) return [.. draft!.Marks, new(tool, anchor, p, colorChoice, thickness)];
            var next = draft!.Marks.ToArray();
            var m = next[selected];
            next[selected] = m with { A = m.A + (p - anchor), B = m.B + (p - anchor) };
            return next;
        }
        picture.Focusable = true;
        picture.MouseLeftButtonDown += (_, e) =>
        {
            picture.Focus();
            anchor = Position(e);
            selected = -1;
            if (tool == "Sélection")
            {
                selected = Array.FindLastIndex(draft!.Marks, m => Rect.Inflate(m.Bounds, 15, 15).Contains(anchor));
                picture.Source = Samples.Picture(draft, selected);
                if (selected < 0) return;
            }
            if (tool == "Texte") { ChangeMarks(Preview(anchor)); return; }
            picture.CaptureMouse();
        };
        picture.MouseMove += (_, e) =>
        {
            if (picture.IsMouseCaptured) picture.Source = Samples.Picture(draft! with { Marks = Preview(Position(e)) }, selected);
        };
        picture.MouseLeftButtonUp += (_, e) =>
        {
            if (!picture.IsMouseCaptured) return;
            picture.ReleaseMouseCapture();
            Point end = Position(e);
            if (selected >= 0 || Math.Abs(end.X - anchor.X) + Math.Abs(end.Y - anchor.Y) > 8) ChangeMarks(Preview(end));
            else picture.Source = Samples.Picture(draft!);
        };
    }
}
