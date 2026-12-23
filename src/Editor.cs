namespace MaCapture;

sealed partial class Workshop
{
    Sample? draft;
    int nextId = 11;
    bool dirty, info;
    double? panelWidth;
    TextBox titleField = null!, tagsField = null!, descriptionField = null!, commentField = null!;
    TextBlock categoryLabel = null!;
    const string Unclassified = "Non classée";
    bool fillingFields;

    void ShowStoredFields()
    {
        fillingFields = true;
        try
        {
            if (titleField.Text != draft!.Title) titleField.Text = draft.Title;
            if (tagsField.Text != draft.Tags) tagsField.Text = draft.Tags;
            heading.Text = DraftTitle;
        }
        finally { fillingFields = false; }
    }

    bool FieldsMatch(Sample item) => titleField.Text == item.Title && tagsField.Text == item.Tags &&
        descriptionField.Text == item.Description && commentField.Text == item.Comment &&
        categoryLabel.Text == (item.Category == "" ? Unclassified : item.Category);

    TextBlock status = null!, zoomLabel = null!;
    Image picture = null!;
    string DraftTitle => draft == null ? "Aucune capture en cours" : draft.Title == "" ? "Capture sans titre" : draft.Title;
    string State => draft == null ? "Aucune capture en cours" : cleanupPending ? "Enregistrée · nettoyage à réessayer" : !dirty ? "Capture enregistrée" :
        draft.Id == 0 ? "Capture non enregistrée" : "Modifications non enregistrées";

    static void Available(Control control, bool active)
    {
        if (active) return;
        control.IsEnabled = false;
        control.ToolTip = "Indisponible dans cette vue · exemples avec -Demo";
        ToolTipService.SetShowOnDisabled(control, true);
    }

    void Load(Sample? item)
    {
        protectTimer.Stop();
        cleanupPending = false;
        draft = item;
        dirty = item?.Id == 0;
        selected = -1;
        tool = "Sélection";
        undo.Clear();
        redo.Clear();
        info = false;
        fitImage = true;
    }

    void NewSample(int mode)
    {
        var now = DateTime.Now;
        Load(new Sample(0, $"Capture {now:yyyy-MM-dd HH-mm-ss}", now, "", "", "", "", false, mode == 0 ? 2 : mode == 2 ? 1 : 0, []));
        Navigate(true);
        Notify("Capture simulée · prête à être annotée.");
    }

    void Modify(Sample changed)
    {
        draft = changed;
        var saved = records.Find(x => x.Id == changed.Id);
        dirty = saved == null || changed != (saved with { Marks = changed.Marks }) ||
            !saved.Marks.SequenceEqual(changed.Marks);
        cleanupPending = false;
        if (!demo)
        {
            protectTimer.Stop();
            if (dirty) protectTimer.Start();
            else
            {
                // Ne pas ressusciter une modification annulée au prochain lancement.
                long start = Stopwatch.GetTimestamp();
                try { work.Clear(original!); }
                catch (Exception ex)
                {
                    dirty = cleanupPending = true;
                    log.Check("retour à la sauvegarde", "sans provisoire", "nettoyage impossible",
                        false, "contenu identique", start, cause: ex);
                    Notify("Provisoire non retiré. Réessaie Enregistrer avant de quitter.");
                }
            }
        }
        status.Text = State;
        heading.Text = DraftTitle;
    }

    bool Save()
    {
        FinishText();
        if (draft == null) return false;
        if (!demo) return SaveArchive();
        long start = Stopwatch.GetTimestamp();
        var copy = draft.Id == 0 ? draft with { Id = nextId++ } : draft;
        int index = records.FindIndex(x => x.Id == copy.Id);
        if (index < 0) records.Add(copy); else records[index] = copy;
        bool ok = records.Count(x => x.Id == copy.Id) == 1 && records.Single(x => x.Id == copy.Id) == copy;
        if (ok) { draft = copy; dirty = false; status.Text = State; }
        log.Check("enregistrement fictif", "fiche en mémoire", ok ? "fiche relue" : "écart", ok, "mise à jour demandée", start);
        Notify(ok ? "Enregistré dans la bibliothèque de démonstration." : "Fiche non vérifiée. Le brouillon reste ouvert.");
        return ok;
    }

    void Leave(Action next, Action<bool>? interrupted = null)
    {
        if (cancelDialog != null || exiting) return;
        if (editing && draft != null && picture.IsMouseCaptured) CancelStroke();
        // Un clic peut déjà avoir validé le texte sur l’image par perte du focus.
        var input = textInput ?? priorFocus as TextBox;
        FinishText();
        if (!editing || !dirty || draft == null) { next(); return; }
        int index = selected < 0 ? draft.Marks.Length - 1 : selected;
        void ResumeInput()
        {
            if (input == null || System.Windows.Automation.AutomationProperties.GetName(input) != "Texte sur l’image" ||
                index < 0 || draft.Marks[index].Text != input.Text) return;
            beforeGesture = draft;
            wasDirty = dirty;
            gestureStart = Stopwatch.GetTimestamp();
            selected = index;
            BeginText(draft.Marks[index].A);
            textInput!.Select(input.SelectionStart, input.SelectionLength);
        }
        ConfirmDiscard(next, resumeInput: ResumeInput, interrupted: interrupted);
    }

    Button deleteButton = null!;

    Border EditorFooter()
    {
        status = Label(State, 12, "#5f6b82");
        Button Command(string name, Symbol symbol, Action click, int w, bool primary = false)
        {
            string color = primary ? "#6240c5" : "#3d4966";
            var row = Row(Icon(symbol, 18, color), Label(name, 12, color, Bold).Pad(8));
            if (primary) row.Children.Add(Label(" (Ctrl + S)", 10, color, Semi));
            if (symbol == Symbol.Export) row.Children.Add(Label("⌄", 17, color).Pad(8));
            var b = Btn(name, row, click, w, 40, primary ? "#f1eaff" : White, primary ? "#9c76f1" : "#d5dbeb", 11);
            Available(b, draft != null);
            if (symbol == Symbol.Delete && draft != null) b.ToolTip = "Supprimer ou abandonner la capture";
            return b;
        }
        Button export = null!;
        export = Command("Exporter", Symbol.Export, () => Menu(export,
            [("Exporter en PNG", () => Share(OutputFormat.Png)), ("Exporter en JPEG", () => Share(OutputFormat.Jpeg)),
             ("Copier l’image", () => Share(OutputFormat.Clipboard))], true), 122);
        Button remove = null!;
        deleteButton = remove = Command("Supprimer", Symbol.Delete, () =>
        {
            if (remove.IsVisible && editing && draft != null) Delete(draft);
        }, 111);
        var state = Docked(Dock.Left, Label("▧", 20, "#4a5e88").Pad(0, 0, 8), status);
        var actions = Row(deleteButton, export.Pad(8),
            Command("Enregistrer", Symbol.Save, () => Save(), 158, true).Pad(8), NewCaptureButton().Pad(8));
        actions.HorizontalAlignment = Right;
        status.TextWrapping = TextWrapping.Wrap;
        return Footer(state, actions, 69, LayoutWidth <= 760);
    }

    UIElement Editor()
    {
        bool tiny = LayoutWidth <= 760;
        double left = tiny ? 76 : LayoutWidth <= 1050 ? 125 : 153;
        double right = tiny ? 228 : LayoutWidth <= 1050 ? 290 : 340;
        var grid = new Grid().Pad(9, 11, 9, 9);
        grid.ColumnDefinitions.Add(new() { Width = new(left) });
        grid.ColumnDefinitions.Add(new() { Width = new(8) });
        grid.ColumnDefinitions.Add(new() { Width = new(1, GridUnitType.Star), MinWidth = 215 });
        grid.ColumnDefinitions.Add(new() { Width = new(8) });
        var doc = new ColumnDefinition { Width = new(Math.Min(LayoutWidth - left - 260, panelWidth ?? right)), MinWidth = 220 };
        grid.ColumnDefinitions.Add(doc);
        void Panel(int column, UIElement child)
        {
            var frame = Box(child, White, 15, "#e1e3f0");
            Shadow(frame, 14, 3, .07);
            Grid.SetColumn(frame, column);
            grid.Children.Add(frame);
        }
        Panel(0, Tools(tiny));
        Panel(2, CanvasArea());
        Panel(4, Documentation());
        var split = new GridSplitter
        {
            Width = 8,
            Background = Brushes.Transparent,
            ResizeDirection = GridResizeDirection.Columns,
            ResizeBehavior = GridResizeBehavior.PreviousAndNext,
            Focusable = false
        };
        split.DragCompleted += (_, _) => panelWidth = doc.ActualWidth;
        Grid.SetColumn(split, 3);
        grid.Children.Add(split);
        grid.SizeChanged += (_, _) => doc.MaxWidth = Math.Max(220, grid.ActualWidth - left - 231);
        return grid;
    }

    UIElement Tools(bool tiny)
    {
        var options = Stack();
        var buttons = new List<Button>();
        string[] names = ["Sélection", "Rectangle", "Ellipse", "Flèche", "Ligne", "Texte"];
        void PaintTools()
        {
            for (int i = 0; i < names.Length; i++)
            {
                bool active = names[i] == tool;
                string color = active ? "#5632b2" : "#27364f";
                var icon = Icon((Symbol)((int)Symbol.Select + i), 19, color);
                var b = buttons[i];
                b.Background = BrushOf(active ? "#e7dcfe" : "Transparent");
                b.Content = tiny ? icon : Row(icon, Label(names[i], 13, color, active ? Bold : Semi).Pad(LayoutWidth <= 1050 ? 5 : 11)).Pad(LayoutWidth <= 1050 ? 0 : 11);
                b.HorizontalContentAlignment = tiny ? HorizontalAlignment.Center : Left;
            }
        }
        foreach (string name in names)
        {
            var b = Btn(name, "", () => { FinishText(); tool = name; PaintTools(); SelectMark(-1); picture.Cursor = ToolCursor; }, 0, 43, radius: 10);
            b.ToolTip = name;
            Available(b, draft != null);
            options.Children.Add(b.Pad(0, 0, 0, 3));
            buttons.Add(b);
        }
        PaintTools();
        var palette = new WrapPanel();
        var colors = Mark.Colors;
        var widthLabel = Label("", 12, "#4d5a78");
        void Highlight()
        {
            widthLabel.Text = tiny ? $"{StyleWidth}" : $"{StyleWidth} px";
            for (int i = 0; i < colors.Length; i++)
            {
                var b = (Button)palette.Children[i];
                b.BorderBrush = BrushOf(colorChoice == colors[i] ? "#8770d7" : "#d6d9e8");
                b.BorderThickness = new(colorChoice == colors[i] ? 2 : 1);
            }
        }
        foreach (string color in colors)
        {
            var b = Btn("Couleur " + color, Size(Box(null, color, 4), 14, 14), () =>
            {
                colorChoice = color;
                ApplyStyle();
            }, 21, 21, White, Edge, 7);
            Available(b, draft != null);
            palette.Children.Add(b.Pad(0, 0, 3, 3));
        }
        refreshStyle = Highlight;
        Highlight();
        var widths = ChoiceButton("Épaisseur", widthLabel, button =>
        {
            var values = StylingText ? Mark.TextWeights : Mark.StrokeWidths;
            Menu(button, values.Select(value => ($"{value} px", (Action)(() =>
            {
                StyleWidth = value;
                ApplyStyle();
            }))));
        }, h: 37);
        if (tiny) widths.Padding = new(2, 0, 2, 0);
        Available(widths, draft != null);
        options.Children.Add(Size(Box(null, "#edf0f7"), 0, 1).Pad(0, 8, 0, 13));
        if (!tiny) options.Children.Add(Label("Couleur", 11, "#43516a", Bold).Pad(7));
        options.Children.Add(palette.Pad(tiny ? 7 : 5, 7, 0, 12));
        if (!tiny) options.Children.Add(Label("Épaisseur", 11, "#43516a", Bold).Pad(7));
        options.Children.Add(widths.Pad(tiny ? 0 : 7, 7, tiny ? 0 : 7));
        var back = Mini(Symbol.Undo, "Annuler · Ctrl + Z", () => History(false), true);
        var forward = Mini(Symbol.Redo, "Rétablir · Ctrl + Y", () => History(true), true);
        var actions = tiny ? Stack(back, forward) : Row(back, forward.Pad(LayoutWidth <= 1050 ? 7 : 21));
        actions.HorizontalAlignment = HorizontalAlignment.Center;
        return Docked(Dock.Bottom, Stack(Size(Box(null, "#edf0f7"), 0, 1).Pad(0, 0, 0, 12), actions), Scroll(options)).Pad(LayoutWidth <= 1050 ? 6 : 10, 12, LayoutWidth <= 1050 ? 6 : 10, 11);
    }

    Button Mini(Symbol symbol, string name, Action action, bool history = false)
    {
        var b = Btn(name, Icon(symbol, 19, history ? "#6b5cb0" : "#364d71"), action, history ? 42 : 36, history ? 34 : 36, history ? "#f7f6fd" : "#f9f9fe", history ? null : "#e2e5f0", 10);
        b.ToolTip = name;
        Available(b, draft != null);
        return b;
    }

    string[]? SavedNames(bool tags)
    {
        if (demo) return UsedNames(tags);
        long start = Stopwatch.GetTimestamp();
        try { return archive.Names(tags); }
        catch (Exception ex)
        {
            log.Check("classement", "liste disponible", "lecture impossible", false, "liste demandée", start, cause: ex);
            Notify("Liste indisponible. Vérifie l’accès au catalogue.");
            return null;
        }
    }

    Button CategoryChoice()
    {
        categoryLabel = Label(string.IsNullOrEmpty(draft?.Category) ? Unclassified : draft.Category, 12, "#4d5a78");
        void Select(string name)
        {
            categoryLabel.Text = name == "" ? Unclassified : name;
            Modify(draft! with { Category = name });
        }
        const string create = "Nouvelle catégorie…";
        void Add(string[] names)
        {
            var input = Input("Nom de la catégorie", "", "Ex. Tutoriels");
            Dialog("Nouvelle catégorie", "La catégorie sera créée avec la fiche. Un nom identique réutilise la catégorie existante. Les majuscules comptent.", input,
                ("Annuler", () => { }, false), ("Ajouter", () =>
                {
                    string name = input.Text.Trim();
                    if (name is "" or Unclassified or create) { Notify("Choisis un nom non vide différent des commandes du menu."); return; }
                    Select(name);
                    if (names.Contains(name)) Notify("Catégorie existante sélectionnée.");
                }, true));
        }
        void OpenMenu(Button button)
        {
            if (SavedNames(false) is not { } names) return;
            var options = new List<(string, Action)> { (Unclassified, () => Select("")) };
            if (!demo) options.Add((create, () => Add(names)));
            foreach (var name in names) options.Add((name, () => Select(name)));
            Menu(button, options);
        }
        var button = ChoiceButton("Catégorie", categoryLabel, OpenMenu);
        Available(button, draft != null);
        return button;
    }

    UIElement Documentation()
    {
        var body = Stack();
        var fields = Stack();
        TextBox Entry(string name, string? value, string hint, Action<string> update, bool multi = false)
        {
            var input = Input(name, value ?? "", hint, multi);
            Available(input, draft != null);
            input.TextChanged += (_, _) => { if (!fillingFields) update(input.Text); };
            input.LostKeyboardFocus += (_, _) => { if (protectTimer.IsEnabled) ProtectDraft(); };
            return input;
        }
        void Add(string name, UIElement control)
        {
            fields.Children.Add(Label(name, 12, "#36435a", Bold).Pad(0, fields.Children.Count == 0 ? 0 : 14, 0, 7));
            fields.Children.Add(control);
        }
        titleField = Entry("Titre", draft?.Title, "Titre de la capture", s => Modify(draft! with { Title = s }));
        Add("Titre", Field(titleField));
        Add("Catégorie", CategoryChoice());
        var chips = new WrapPanel();
        void Tags()
        {
            chips.Children.Clear();
            if (draft != null) foreach (string t in draft.Keywords)
                chips.Children.Add(Box(Label(t, 11, "#6549b9", Semi), "#eee7ff", 6, padding: 5).Pad(0, 0, 5, 2));
        }
        Tags();
        tagsField = Entry("Tags", draft?.Tags, "Ajouter des tags, séparés par des virgules", s => { Modify(draft! with { Tags = s }); Tags(); });
        tagsField.ToolTip = "Sépare les tags par des virgules. Flèche bas pour réutiliser un tag.";
        tagsField.PreviewKeyDown += (_, e) =>
        {
            if (e.Key != Key.Down) return;
            e.Handled = true;
            if (SavedNames(true) is not { } names) return;
            var choices = names.Except(draft!.Keywords).ToArray();
            if (choices.Length == 0) { Notify("Aucun autre tag enregistré. Saisis un nouveau nom."); return; }
            Menu(tagsField, choices.Select(name => (name, (Action)(() =>
            {
                tagsField.Text = string.Join(", ", draft.Keywords.Append(name));
                tagsField.CaretIndex = tagsField.Text.Length;
            }))));
        };
        Add("Tags", Field(Stack(chips, Size(tagsField, 0, 30)), 0));
        descriptionField = Entry("Description", draft?.Description, "Description facultative...", s => Modify(draft! with { Description = s }), true);
        commentField = Entry("Commentaire", draft?.Comment, "Remarques sur cette capture...", s => Modify(draft! with { Comment = s }), true);
        Add("Description", Field(descriptionField, 69));
        Add("Commentaire", Field(commentField, 69));
        var details = Stack(Label("Informations sur la capture", 13, "#3c4663", Bold));
        void Detail(string key, string? value) => details.Children.Add(Docked(Dock.Right, Label(draft == null ? "—" : value!, 12, Ink, Bold), Label(key, 12, "#718099")).Pad(0, 15));
        Detail("Date et heure", draft?.Date.ToString("dd/MM/yyyy HH:mm"));
        Detail("Dimensions", Dimensions);
        Detail("Source", demo ? "Capture simulée" : source);
        Detail("Calques", "Image + annotations");
        var note = Label(draft == null ? "Aucune capture en cours" :
            "L’image originale reste intacte. La bibliothèque conserve uniquement les captures enregistrées.", 12, "#718099");
        note.TextWrapping = TextWrapping.Wrap;
        details.Children.Add(note.Pad(0, 20));
        var tabs = new UniformGrid { Rows = 1 };
        void SelectTab(bool showInfo)
        {
            info = showInfo;
            fields.Visibility = info ? Visibility.Collapsed : Visibility.Visible;
            details.Visibility = info ? Visibility.Visible : Visibility.Collapsed;
            for (int i = 0; i < 2; i++)
            {
                var b = (Button)tabs.Children[i];
                bool active = (i == 1) == info;
                string c = active ? Violet : "#3e4d67";
                b.Content = i == 0 ? Label("☷ Documentation", 12, c, Bold) : Row(Icon(Symbol.Info, 17, c), Label("Infos", 12, c, Bold).Pad(6));
                b.Background = BrushOf(active ? "#ece5ff" : "Transparent");
                b.BorderThickness = new(active ? 1 : 0);
            }
        }
        foreach (bool value in new[] { false, true })
            tabs.Children.Add(Btn(value ? "Infos" : "Documentation", "", () => SelectTab(value), 0, 38, edge: "#a586f5").Pad(value ? 2 : 0, 0, value ? 0 : 2));
        SelectTab(info);
        body.Children.Add(Box(tabs, "#f6f6fb", 11, "#dfe2ef", 3).Pad(0, 0, 0, 19));
        body.Children.Add(fields);
        body.Children.Add(details);
        return Scroll(body).Pad(12, 12, 12, 12);
    }
}
