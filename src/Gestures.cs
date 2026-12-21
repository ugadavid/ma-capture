namespace MaCapture;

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
        picture = new Image { Stretch = System.Windows.Media.Stretch.Fill, Cursor = ToolCursor };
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
            PaintMarks(draft.Marks);
            Shadow(picture, 14, 3, .15);
            // Superposer la saisie au rectangle exact de l’image, hors marges du défilement.
            var surface = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }.Pad(12, 12, 12, 12);
            surface.Children.Add(picture);
            surface.Children.Add(textLayer = new Canvas());
            viewport.Content = surface;
            viewport.HorizontalContentAlignment = HorizontalAlignment.Center;
            viewport.VerticalContentAlignment = VerticalAlignment.Center;
            if (demo) viewport.ScrollChanged += (_, e) => { if (e.ViewportWidthChange != 0) Resize(zoom); };
            else viewport.SizeChanged += (_, _) => Resize(zoom);
            Gestures();
        }
        return Docked(Dock.Top, bar, area);
    }

    Action refreshStyle = null!;
    Cursor ToolCursor => tool switch { "Sélection" => Cursors.Arrow, "Texte" => Cursors.IBeam, _ => Cursors.Cross };
    double ImageWidth => original?.Image.PixelWidth ?? 800;
    double ImageHeight => original?.Image.PixelHeight ?? 500;
    Mark[]? displayed;

    void PaintMarks(Mark[] marks)
    {
        picture.Source = demo ? Samples.Picture(draft! with { Marks = marks }, selected)
            : Annotations.Compose(original!.Image, marks, selected);
        displayed = marks;
    }

    bool ImageShown() => picture.IsVisible && displayed == draft!.Marks &&
        picture.Source is DrawingImage { Drawing: DrawingGroup group } &&
        group.Children.Count >= 1 + draft.Marks.Length &&
        group.Children[0] is ImageDrawing background && (demo || background.ImageSource == original!.Image);

    void SelectMark(int index)
    {
        selected = index;
        if (index >= 0)
        {
            var mark = draft!.Marks[index];
            colorChoice = mark.Color;
            thickness = mark.Width;
            refreshStyle();
        }
        PaintMarks(draft!.Marks);
    }

    void ApplyStyle()
    {
        refreshStyle();
        if (selected < 0) return;
        var marks = draft!.Marks.ToArray();
        marks[selected] = marks[selected] with { Color = colorChoice, Width = thickness };
        ChangeMarks(marks);
    }

    void ChangeMarks(Mark[] marks)
    {
        if (draft!.Marks.SequenceEqual(marks))
        {
            PaintMarks(draft.Marks);
            return;
        }
        long start = Stopwatch.GetTimestamp();
        if (demo)
        {
            undo.Add(draft.Marks);
            if (undo.Count > 30) undo.RemoveAt(0);
            redo.Clear();
        }
        Modify(draft with { Marks = marks });
        PaintMarks(marks);
        bool ok = dirty && draft.Marks.SequenceEqual(marks) && ImageShown();
        log.Check("annotation", "objets dans l’éditeur", ok ? "dessin en mémoire" : "écart", ok, "geste validé", start);
        if (!ok) Notify("Impossible de vérifier le dessin dans l’éditeur.");
    }

    void History(bool forward)
    {
        var from = forward ? redo : undo;
        if (from.Count == 0) return;
        (forward ? undo : redo).Add(draft!.Marks);
        selected = -1;
        Modify(draft with { Marks = from[^1] });
        from.RemoveAt(from.Count - 1);
        PaintMarks(draft.Marks);
    }

    void EditorKeys(KeyEventArgs e)
    {
        bool ctrl = Keyboard.Modifiers == ModifierKeys.Control;
        if (picture.IsMouseCaptured)
        {
            if (e.Key == Key.Escape) CancelStroke();
            else return;
        }
        else if (textInput != null && e.Key is Key.Enter or Key.Escape)
        {
            FinishText(e.Key == Key.Escape);
            picture.Focus();
        }
        else if (ctrl && e.Key == Key.S) Save();
        else if (!demo || Keyboard.FocusedElement is TextBox) return;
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

    Canvas textLayer = null!;
    TextBox? textInput;
    Mark? pendingText;

    void BeginText(Point anchor)
    {
        pendingText = new("Texte", anchor, anchor, colorChoice, thickness);
        var input = textInput = Input("Texte sur l’image");
        input.FontWeight = pendingText.Weight;
        input.Foreground = BrushOf(colorChoice);
        input.Background = Brushes.Transparent;
        var frame = Field(input, 0);
        void Place()
        {
            frame.MinWidth = Math.Min(96, picture.ActualWidth);
            frame.MaxWidth = picture.ActualWidth;
            input.FontSize = Math.Clamp(Mark.FontSize * picture.ActualWidth / ImageWidth, 14, 48);
            Canvas.SetLeft(frame, Math.Clamp(anchor.X * picture.ActualWidth / ImageWidth - 10, 0,
                Math.Max(0, picture.ActualWidth - frame.ActualWidth)));
            Canvas.SetTop(frame, Math.Clamp(anchor.Y * picture.ActualHeight / ImageHeight - 7, 0,
                Math.Max(0, picture.ActualHeight - frame.ActualHeight)));
        }
        Place();
        frame.SizeChanged += (_, _) => Place();
        var layer = textLayer;
        layer.SizeChanged += Reposition;
        void Reposition(object sender, SizeChangedEventArgs e) => Place();
        frame.Unloaded += (_, _) => layer.SizeChanged -= Reposition;
        textLayer.Children.Add(frame);
        input.Focus();
        input.LostKeyboardFocus += (_, e) =>
        {
            if (e.NewFocus is DependencyObject target && Window.GetWindow(target) == Main &&
                System.Windows.Automation.AutomationProperties.GetName(target) != "Aide") FinishText();
        };
    }

    void FinishText(bool cancel = false)
    {
        if (textInput == null) return;
        var mark = pendingText! with { Text = textInput.Text };
        textInput = null;
        pendingText = null;
        textLayer.Children.Clear();
        if (cancel || string.IsNullOrWhiteSpace(mark.Text)) { CheckCancellation(); return; }
        var bounds = mark.Bounds;
        var at = new Point(Math.Max(0, Math.Min(mark.A.X, ImageWidth - bounds.Width)),
            Math.Max(0, Math.Min(mark.A.Y, ImageHeight - bounds.Height)));
        ChangeMarks([.. draft!.Marks, mark with { A = at, B = at }]);
    }

    Sample? beforeGesture;
    bool wasDirty;
    long gestureStart;

    void CheckCancellation()
    {
        bool ok = draft == beforeGesture && dirty == wasDirty && ImageShown() &&
            !picture.IsMouseCaptured && textInput == null;
        log.Check("annotation", "abandon sans objet", ok ? "dessin intact" : "écart", ok,
            "aperçu fermé", gestureStart, cancelled: true);
        if (!ok) Notify("Impossible de vérifier l’abandon du dessin.");
    }

    void CancelStroke()
    {
        picture.ReleaseMouseCapture();
        CheckCancellation();
    }

    void Gestures()
    {
        Point anchor = default;
        Point Position(MouseEventArgs e)
        {
            Point p = e.GetPosition(picture);
            return new(Math.Clamp(p.X / picture.ActualWidth, 0, 1) * ImageWidth,
                Math.Clamp(p.Y / picture.ActualHeight, 0, 1) * ImageHeight);
        }
        Mark[] Preview(Point p)
        {
            if (selected < 0) return [.. draft!.Marks, new(tool, anchor, p, colorChoice, thickness)];
            // Le déplacement reste limité à la démonstration.
            var next = draft!.Marks.ToArray();
            var m = next[selected];
            next[selected] = m with { A = m.A + (p - anchor), B = m.B + (p - anchor) };
            return next;
        }
        picture.Focusable = true;
        // Le focus au clic ne doit pas recadrer le ScrollViewer en plein tracé.
        picture.RequestBringIntoView += (_, e) => e.Handled = true;
        picture.MouseLeftButtonDown += (_, e) =>
        {
            picture.Focus();
            FinishText();
            beforeGesture = draft;
            wasDirty = dirty;
            gestureStart = Stopwatch.GetTimestamp();
            anchor = Position(e);
            if (tool == "Sélection")
            {
                double tolerance = 6 * ImageWidth / picture.ActualWidth;
                int index = Array.FindLastIndex(draft!.Marks, m => m.Hit(anchor, tolerance));
                if (index < 0) index = Array.FindLastIndex(draft.Marks, m =>
                    m.Tool is "Rectangle" or "Ellipse" && m.Bounds.Contains(anchor));
                SelectMark(index);
                if (!demo || selected < 0) return;
            }
            if (tool == "Texte") { BeginText(anchor); return; }
            picture.CaptureMouse();
        };
        picture.MouseMove += (_, e) =>
        {
            if (picture.IsMouseCaptured) PaintMarks(Preview(Position(e)));
        };
        picture.LostMouseCapture += (_, _) => PaintMarks(draft!.Marks);
        picture.MouseRightButtonDown += (_, _) => { if (picture.IsMouseCaptured) CancelStroke(); };
        picture.MouseLeftButtonUp += (_, e) =>
        {
            if (!picture.IsMouseCaptured) return;
            Point end = Position(e);
            picture.ReleaseMouseCapture();
            var delta = end - anchor;
            if (selected < 0 && (delta.Length * picture.ActualWidth / ImageWidth < 3 ||
                (tool is "Rectangle" or "Ellipse" && (delta.X == 0 || delta.Y == 0)))) return;
            ChangeMarks(Preview(end));
        };
    }
}
