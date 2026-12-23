namespace MaCapture;

sealed partial class Workshop
{
    string tool = "Sélection", colorChoice = "#e34a65";
    int strokeWidth = 4, textWeight = 4, selected = -1;
    bool StylingText => selected >= 0 ? draft!.Marks[selected].Tool == "Texte" : tool == "Texte";
    int StyleWidth
    {
        get => StylingText ? textWeight : strokeWidth;
        set { if (StylingText) textWeight = value; else strokeWidth = value; }
    }
    bool altScroll;
    bool fitImage = true;
    double zoom = 1; // Unités WPF par pixel source.
    readonly List<Mark[]> undo = [], redo = [];

    UIElement CanvasArea()
    {
        zoomLabel = Label($"{zoom:P0}", 12, Ink, Bold);
        zoomLabel.TextAlignment = TextAlignment.Center;
        var viewport = Scroll(Box(null), true);
        picture = new Image { Stretch = System.Windows.Media.Stretch.Fill, Cursor = ToolCursor };
        var surface = new Grid
        {
            Width = ImageWidth, Height = ImageHeight, UseLayoutRounding = false,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        }.Pad(12, 12, 12, 12);
        double Dpi() => VisualTreeHelper.GetDpi(Main).DpiScaleX;
        void Resize()
        {
            if (!viewport.IsDescendantOf(root) || viewport.ActualWidth <= 24 || viewport.ActualHeight <= 24) return;
            if (fitImage)
                zoom = Math.Min((viewport.ActualWidth - 24) / ImageWidth, (viewport.ActualHeight - 24) / ImageHeight);
            zoomLabel.Text = $"{Math.Round(zoom * Dpi() * 100)} %";
            // En taille réelle, caler aussi l’origine sur un pixel physique.
            surface.UseLayoutRounding = Math.Abs(zoom * Dpi() - 1) < .00001;
            surface.LayoutTransform = new ScaleTransform(zoom, zoom);
            if (selected >= 0 && textInput == null && !picture.IsMouseCaptured) PaintMarks(draft!.Marks);
        }
        void Zoom(double? factor, Point? pointer = null)
        {
            if (picture.IsMouseCaptured || draft == null) return;
            long start = Stopwatch.GetTimestamp();
            var pixel = viewport.TranslatePoint(pointer ?? new(), picture);
            fitImage = factor == null;
            if (!fitImage) zoom = factor!.Value / Dpi();
            Resize();
            viewport.UpdateLayout();
            if (pointer is Point anchor)
            {
                var shift = picture.TranslatePoint(pixel, viewport) - anchor;
                viewport.ScrollToHorizontalOffset(viewport.HorizontalOffset + shift.X);
                viewport.ScrollToVerticalOffset(viewport.VerticalOffset + shift.Y);
                viewport.UpdateLayout();
            }
            else textInput?.Focus();
            var size = picture.TransformToAncestor(viewport).TransformBounds(new Rect(picture.RenderSize));
            bool ok = picture.IsVisible && Math.Abs(size.Width - ImageWidth * zoom) < 1 &&
                Math.Abs(size.Height - ImageHeight * zoom) < 1;
            if (pointer == null || !ok) log.Check("zoom", "taille de l’image", ok ? "dimensions vérifiées" : "écart", ok, "vue ajustée", start);
            if (!ok) Notify("Impossible de vérifier le zoom.");
        }
        void Step(int direction, Point? pointer = null)
        {
            double current = zoom * Dpi();
            double step = current <= .2 && direction < 0 ? current / 2 : .2;
            Zoom(Math.Clamp(Math.Round(current + direction * step, 3), .01, Math.Max(8, current)), pointer);
        }
        var actual = Btn("Taille réelle (100 %)", zoomLabel, () => Zoom(1), 60, 34, White, "#e2e5f0", 9);
        actual.ToolTip = "Taille réelle (100 %)";
        Available(actual, draft != null);
        var scale = Row(Mini(Symbol.Minus, "Zoom arrière", () => Step(-1)),
            Mini(Symbol.Plus, "Zoom avant", () => Step(1)).Pad(5),
            actual.Pad(5), Mini(Symbol.Fit, "Adapter", () => Zoom(null)).Pad(5));
        var edit = Row(Mini(Symbol.Copy, "Copier l’image annotée", () => Share(OutputFormat.Clipboard)),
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
            // La transformation WPF commune s’inverse aussi pour GetPosition(picture).
            surface.Children.Add(picture);
            surface.Children.Add(textLayer = new Canvas { UseLayoutRounding = false });
            viewport.Content = surface;
            viewport.HorizontalContentAlignment = HorizontalAlignment.Center;
            viewport.VerticalContentAlignment = VerticalAlignment.Center;
            viewport.SizeChanged += (_, _) => Resize();
            viewport.PreviewMouseWheel += (_, e) =>
            {
                e.Handled = true;
                if (picture.IsMouseCaptured || e.Delta == 0) return;
                double distance = 48d * e.Delta / 120;
                switch (Keyboard.Modifiers)
                {
                    case ModifierKeys.None:
                        viewport.ScrollToVerticalOffset(viewport.VerticalOffset - distance);
                        break;
                    case ModifierKeys.Alt:
                        altScroll = true;
                        viewport.ScrollToHorizontalOffset(viewport.HorizontalOffset - distance);
                        break;
                    case ModifierKeys.Control:
                        Step(Math.Sign(e.Delta), e.GetPosition(viewport));
                        break;
                }
                viewport.UpdateLayout();
            };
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
        int highlight = textInput == null ? selected : -1;
        if (textInput != null && selected >= 0) marks = marks.Where((_, i) => i != selected).ToArray();
        picture.Source = demo ? Samples.Picture(draft! with { Marks = marks }, highlight, zoom)
            : Annotations.Compose(original!.Image, marks, highlight, zoom);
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
            StyleWidth = mark.Width;
        }
        refreshStyle();
        PaintMarks(draft!.Marks);
    }

    void ApplyStyle()
    {
        FinishText();
        refreshStyle();
        if (selected < 0) return;
        var marks = draft!.Marks.ToArray();
        marks[selected] = marks[selected] with { Color = colorChoice, Width = StyleWidth };
        if (marks[selected].Tool == "Texte") marks[selected] = marks[selected].Inside(ImageWidth, ImageHeight);
        ChangeMarks(marks);
    }

    void ChangeMarks(Mark[] marks)
    {
        if (draft!.Marks.SequenceEqual(marks))
        {
            PaintMarks(draft.Marks);
            return;
        }
        undo.Add(draft.Marks);
        if (undo.Count > 30) undo.RemoveAt(0);
        redo.Clear();
        SetMarks(marks, "annotation");
    }

    void SetMarks(Mark[] marks, string action)
    {
        long start = Stopwatch.GetTimestamp();
        Modify(draft! with { Marks = marks });
        PaintMarks(marks);
        bool ok = draft!.Marks.SequenceEqual(marks) && ImageShown() && status.Text == State;
        log.Check(action, "objets dans l’éditeur", ok ? "dessin en mémoire" : "écart", ok, "geste validé", start);
        if (!ok) Notify("Impossible de vérifier le dessin dans l’éditeur.");
    }

    void History(bool forward)
    {
        FinishText();
        var from = forward ? redo : undo;
        if (from.Count == 0) return;
        (forward ? undo : redo).Add(draft!.Marks);
        selected = -1;
        refreshStyle();
        var marks = from[^1];
        from.RemoveAt(from.Count - 1);
        SetMarks(marks, forward ? "rétablir" : "annuler");
    }

    void EditorKeys(KeyEventArgs e)
    {
        bool ctrl = Keyboard.Modifiers == ModifierKeys.Control;
        if (picture.IsMouseCaptured)
        {
            if (e.Key == Key.Escape) CancelStroke();
            else return;
        }
        else if (e.Key == Key.Enter && Keyboard.FocusedElement is Button button &&
            System.Windows.Automation.AutomationProperties.GetName(button) is "Réduire" or "Agrandir" or "Restaurer") return;
        else if (textInput != null && e.Key is Key.Enter or Key.Escape)
        {
            FinishText(e.Key == Key.Escape);
            picture.Focus();
        }
        else if (ctrl && e.Key == Key.S) Save();
        else if (textInput != null || Keyboard.FocusedElement is TextBox) return;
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
        var mark = selected >= 0 ? draft!.Marks[selected] : new Mark("Texte", anchor, anchor, colorChoice, StyleWidth);
        var input = textInput = Input("Texte sur l’image", mark.Text ?? "");
        if (selected >= 0) PaintMarks(draft!.Marks);
        input.FontWeight = mark.Weight;
        input.FontSize = mark.FontSize;
        TextOptions.SetTextFormattingMode(input, TextFormattingMode.Ideal);
        input.Foreground = BrushOf(mark.Color);
        input.Background = Brushes.Transparent;
        input.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
        var frame = Field(input, 0);
        void Place()
        {
            pendingText = (mark with { Text = input.Text }).Inside(ImageWidth, ImageHeight);
            // Les marges du champ entourent le texte, sans participer au calcul de son origine.
            input.Width = Math.Min(Math.Max(12, ImageWidth - pendingText.A.X + 6), Math.Max(72, pendingText.Bounds.Width + 6));
            Canvas.SetLeft(frame, pendingText.A.X - 12);
            Canvas.SetTop(frame, pendingText.A.Y - 7);
        }
        Place();
        input.TextChanged += (_, _) => Place();
        textLayer.Children.Add(frame);
        input.Focus();
        input.SelectAll();
        input.LostKeyboardFocus += (_, e) =>
        {
            if (e.NewFocus is DependencyObject target && Window.GetWindow(target) == Main &&
                System.Windows.Automation.AutomationProperties.GetName(target) is not
                    ("Aide" or "Réduire" or "Agrandir" or "Restaurer" or "Zoom avant" or "Zoom arrière" or "Adapter" or "Taille réelle (100 %)")) FinishText();
        };
    }

    void FinishText(bool cancel = false)
    {
        if (textInput == null) return;
        var mark = pendingText!;
        textInput = null;
        pendingText = null;
        textLayer.Children.Clear();
        // Après reprise de la saisie, l'outil Texte doit à nouveau créer au prochain clic.
        int index = selected;
        if (tool == "Texte") selected = -1;
        if (cancel || string.IsNullOrWhiteSpace(mark.Text))
        {
            PaintMarks(draft!.Marks);
            if (cancel) CheckCancellation();
            return;
        }
        if (index < 0) ChangeMarks([.. draft!.Marks, mark]);
        else
        {
            var marks = draft!.Marks.ToArray();
            marks[index] = mark;
            ChangeMarks(marks);
        }
    }

    Sample? beforeGesture;
    bool wasDirty;
    long gestureStart;

    void CheckCancellation()
    {
        bool ok = draft == beforeGesture && dirty == wasDirty && ImageShown() &&
            !picture.IsMouseCaptured && textInput == null;
        log.Check("annotation", "abandon du geste", ok ? "dessin intact" : "écart", ok,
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
        int handle = -1;
        Point Position(MouseEventArgs e)
        {
            Point p = e.GetPosition(picture);
            return new(Math.Clamp(p.X, 0, ImageWidth), Math.Clamp(p.Y, 0, ImageHeight));
        }
        int HandleAt(Point p)
        {
            if (selected < 0) return -1;
            var handles = draft!.Marks[selected].VisibleHandles(ImageWidth, ImageHeight, zoom);
            int closest = -1;
            double radius = 7 / zoom;
            for (int i = 0; i < handles.Length; i++)
            {
                double distance = (handles[i] - p).Length;
                if (distance > radius) continue;
                radius = distance;
                closest = i;
            }
            return closest;
        }
        Mark[] Preview(Point p)
        {
            if (selected < 0) return [.. draft!.Marks, new(tool, anchor, p, colorChoice, StyleWidth)];
            var next = draft!.Marks.ToArray();
            next[selected] = next[selected].Drag(handle, p - anchor, ImageWidth, ImageHeight);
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
                handle = HandleAt(anchor);
                if (handle < 0)
                {
                    // L’encre prime sur les intérieurs transparents, du premier plan au fond.
                    int index = Array.FindLastIndex(draft!.Marks, m => m.Hit(anchor, 6 / zoom));
                    if (index < 0) index = Array.FindLastIndex(draft.Marks, m =>
                        m.Tool == "Rectangle" && m.Bounds.Contains(anchor) ||
                        m.Tool == "Ellipse" && new EllipseGeometry(m.Bounds).FillContains(anchor));
                    SelectMark(index);
                }
                if (selected < 0) return;
                if (e.ClickCount == 2 && draft!.Marks[selected].Tool == "Texte")
                {
                    BeginText(anchor);
                    e.Handled = true;
                    return;
                }
            }
            if (tool == "Texte") { BeginText(anchor); return; }
            picture.CaptureMouse();
        };
        picture.MouseMove += (_, e) =>
        {
            if (picture.IsMouseCaptured) PaintMarks(Preview(Position(e)));
            else picture.Cursor = HandleAt(Position(e)) >= 0 ? Cursors.SizeAll : ToolCursor;
        };
        picture.LostMouseCapture += (_, _) => PaintMarks(draft!.Marks);
        picture.MouseRightButtonDown += (_, _) => { if (picture.IsMouseCaptured) CancelStroke(); };
        picture.MouseLeftButtonUp += (_, e) =>
        {
            if (!picture.IsMouseCaptured) return;
            Point end = Position(e);
            picture.ReleaseMouseCapture();
            if ((end - anchor).Length * zoom < 3) return;
            var next = Preview(end);
            var mark = next[selected < 0 ? next.Length - 1 : selected];
            if (mark.Tool is "Rectangle" or "Ellipse" && (mark.A.X == mark.B.X || mark.A.Y == mark.B.Y)) return;
            if (mark.Tool is "Ligne" or "Flèche" && mark.A == mark.B) return;
            ChangeMarks(next);
        };
    }
}
