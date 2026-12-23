namespace MaCapture;

sealed partial class Workshop
{
    const double CardLift = 2;
    readonly List<Sample> records = [];
    readonly HashSet<string> demoCategories = [], demoTags = [];
    string filter = "", search = "", tag = "", sort = "Date (récent)";
    bool list;
    Border results = null!;
    TextBlock count = null!, favoritesCount = null!;
    Button reset = null!;
    TextBox searchField = null!;
    Button mosaicButton = null!, listButton = null!;
    int Columns => Breakpoint(LayoutWidth) + 2;

    ScrollViewer? viewport;
    int anchorId;
    double anchorY, scrollY, scrollX;

    IEnumerable<Border> Entries() => results.Child switch
    {
        Grid cards => cards.Children.OfType<Grid>().SelectMany(cell => cell.Children.OfType<Border>()),
        Border { Child: StackPanel rows } => rows.Children.OfType<Border>(),
        _ => []
    };

    double EntryTop(Border box) => box.TranslatePoint(new(), results).Y;

    // Ancrer la fiche visible par identité, même si sa position dans le catalogue change.
    void RememberPosition()
    {
        if (viewport is not { IsVisible: true }) return;
        scrollY = viewport.VerticalOffset;
        if (viewport.HorizontalScrollBarVisibility != ScrollBarVisibility.Disabled)
            scrollX = viewport.HorizontalOffset;
        anchorId = 0;
        foreach (var box in Entries())
        {
            var entry = (Entry)box.Tag;
            double y = EntryTop(box) - scrollY;
            if (y + box.ActualHeight <= 0 || y >= viewport.ViewportHeight - results.Margin.Top) continue;
            if (anchorId != 0 && entry.Id != draft?.Id) continue;
            anchorId = entry.Id;
            anchorY = y;
            if (anchorId == draft?.Id) break;
        }
    }

    void RestorePosition(object sender, RoutedEventArgs args)
    {
        if (sender != viewport || viewport == null) return;
        var box = Entries().FirstOrDefault(b => ((Entry)b.Tag).Id == anchorId);
        double offset = scrollY;
        if (box != null)
        {
            double top = EntryTop(box);
            double height = viewport.ViewportHeight - results.Margin.Top;
            if (scrollY > 0 || top + box.ActualHeight > height)
                offset = top - Math.Clamp(anchorY, 1 - box.ActualHeight, Math.Max(0, height - box.ActualHeight));
        }
        viewport.ScrollToVerticalOffset(offset);
        if (list) viewport.ScrollToHorizontalOffset(scrollX);
    }

    void Query(string action, bool rebuild = false)
    {
        long start = Stopwatch.GetTimestamp();
        int reads = archive.OriginalReads;
        if (rebuild) Render(); else Populate();
        anchorId = 0;
        scrollX = scrollY = 0;
        viewport?.ScrollToHome();
        VerifyQuery(action, start, reads);
    }

    void VerifyQuery(string action, long start, int reads)
    {
        var expected = Matches();
        bool ok = Displayed(list, expected) && archive.OriginalReads == reads;
        log.Check(action, $"{expected.Length} fiches ordonnées", ok ? "résultats et compteurs vérifiés" : "affichage incohérent",
            ok, "requête appliquée", start, component: "Bibliothèque");
        if (!ok) Notify("Impossible de vérifier les résultats. Réinitialise les filtres.");
        else toast.Visibility = Visibility.Collapsed;
    }

    Sample[] Matches()
    {
        string term = search.Trim();
        bool Found(string value) => value.Contains(term, StringComparison.CurrentCultureIgnoreCase);
        IEnumerable<Sample> items = records.Where(x => filter switch
        {
            "" => true,
            "*" => x.Favorite,
            "-" => x.Category == "",
            _ => x.Category == filter[1..]
        }).Where(x => tag == "" || x.Keywords.Contains(tag))
          .Where(x => Found(x.Title) || Found(x.Description) || Found(x.Comment));
        return (sort switch
        {
            "Titre (A → Z)" => items.OrderBy(x => x.Title).ThenBy(x => x.Id),
            "Titre (Z → A)" => items.OrderByDescending(x => x.Title).ThenByDescending(x => x.Id),
            "Date (ancien)" => items.OrderBy(x => x.Date).ThenBy(x => x.Id),
            _ => items.OrderByDescending(x => x.Date).ThenByDescending(x => x.Id)
        }).ToArray();
    }

    Border LibraryFooter() => Footer(Label("Bibliothèque locale · Captures réalisées dans Ma Capture uniquement", 11, "#959aac"),
        NewCaptureButton(), 61);

    Button NewCaptureButton() => Btn("Nouvelle capture", Row(Icon(Symbol.Add, 17, Violet), Label("Nouvelle capture", 12, "#6347bc", Bold).Pad(7)),
            NewCapture, 148, 37, "#efe9ff", "#d7c9f5", 10);

    UIElement Library()
    {
        int sidebarWidth = LayoutWidth <= 930 ? 165 : LayoutWidth <= 1120 ? 175 : 194;
        var side = Stack();
        void FilterButton(string key, Symbol icon, string label, int n, bool category = false)
        {
            bool active = filter == key;
            var number = Label(n.ToString(), 10, active ? "#653ccb" : "#7a8195", Heavy);
            if (key == "*")
            {
                favoritesCount = number;
                System.Windows.Automation.AutomationProperties.SetAutomationId(number, "total-favoris");
            }
            var badge = Box(number, active ? "#dcd2ff" : "#edf0f7", 8);
            badge.Padding = new(6, 2, 6, 2);
            badge.VerticalAlignment = VerticalAlignment.Center;
            var text = Label(label, sidebarWidth < 190 ? 10 : category ? 11.5 : 12, active ? "#5638b9" : "#465471", category && !active ? FontWeights.Normal : Semi);
            var contents = Docked(Dock.Left, Icon(icon, category ? 17 : 18, active ? Violet : "#64718f").Pad(0, 0, category ? 7 : 9), Docked(Dock.Right, badge, text));
            var button = Btn(label, contents, () => { filter = key; Query("filtre latéral", true); }, 0, category ? 32 : 38, active ? "#ede7ff" : "Transparent");
            button.Padding = new(sidebarWidth < 190 ? 4 : 9, 0, 4, 0);
            button.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            button.ToolTip = $"{label} · {n}";
            side.Children.Add(button.Pad(0, 0, 0, category ? 3 : 4));
        }
        FilterButton("", Symbol.Grid, "Toutes les captures", records.Count);
        FilterButton("*", Symbol.Star, "Favoris", records.Count(x => x.Favorite));
        FilterButton("-", Symbol.Unfiled, "À classer", records.Count(x => x.Category == ""));
        var add = Btn("Nouvelle catégorie", Icon(Symbol.Add, 17, Violet), () => EditName(false), 25, 25, White, Edge, 8);
        add.ToolTip = "Nouvelle catégorie";
        var actions = Row();
        if (filter.StartsWith(':'))
            actions.Children.Add(IconButton(Symbol.Pencil, "Renommer la catégorie", () => EditName(false, filter[1..]), 25, Violet).Pad(0, 0, 3));
        actions.Children.Add(add);
        side.Children.Add(Size(Box(null, "#e7e9f2"), 0, 1).Pad(0, 9));
        side.Children.Add(Docked(Dock.Right, actions, Label("CATÉGORIES", 11, Ink, Bold)).Pad(7, 14, 7, 11));
        foreach (var category in SavedNames(false) ?? UsedNames(false))
            FilterButton(":" + category, Symbol.Folder, category, records.Count(x => x.Category == category), true);
        var note = Label("Les catégories ne sont pas hiérarchiques.", 10, "#9da3b1");
        note.TextWrapping = TextWrapping.Wrap;
        var foot = Stack(Size(Box(null, "#ebedf5"), 0, 1), Docked(Dock.Left, Icon(Symbol.Folder, 14, "#9da3b1").Pad(0, 0, 7), note).Pad(9, 12, 9, 12));
        var sidebar = Size(Box(Docked(Dock.Bottom, foot, Scroll(side)).Pad(9, 12, 9, 16), White, edge: "#e1e3ee"), sidebarWidth, 0);
        sidebar.BorderThickness = new(0, 0, 1, 0);
        sidebar.Background = Fade(White, "#fbfbff");

        mosaicButton = Btn("Mosaïque", "", () => Switch(false), 97, 34);
        listButton = Btn("Liste", "", () => Switch(true), 68, 34);
        var toggle = Box(Row(mosaicButton, listButton.Pad(2)), "#fafaff", 11, "#dce0ed", 3);
        searchField = Input("Recherche", search, "Rechercher (titre, description, commentaire…)");
        searchField.ToolTip = "Titre, description ou commentaire · accents pris en compte";
        // Résultats immédiats, un seul diagnostic à la fin de la saisie.
        long searchStart = 0;
        int reads = 0;
        searchField.TextChanged += (_, _) =>
        {
            if (searchStart == 0) { searchStart = Stopwatch.GetTimestamp(); reads = archive.OriginalReads; }
            search = searchField.Text;
            Populate();
            viewport?.ScrollToHome();
        };
        void CheckSearch()
        {
            if (searchStart == 0 || !searchField.IsVisible) return;
            VerifyQuery("recherche", searchStart, reads);
            searchStart = 0;
        }
        searchField.LostKeyboardFocus += (_, _) => CheckSearch();
        searchField.KeyDown += (_, e) => { if (e.Key == Key.Enter) CheckSearch(); };
        var find = Field(Docked(Dock.Left, Icon(Symbol.Search, 18, "#78849b").Pad(0, 0, 6), searchField), 40, White);
        find.VerticalAlignment = VerticalAlignment.Center;
        var tagChoice = TagFilter();
        var order = Choice("Tri", sort, ["Date (récent)", "Date (ancien)", "Titre (A → Z)", "Titre (Z → A)"], val => { sort = val; Query("tri"); }, 125, 40, Symbol.Sort);
        var choices = Row(tagChoice, order.Pad(10));
        var controls = Docked(Dock.Left, toggle.Pad(1, 0, 10), find);
        Panel top = LayoutWidth <= 930 ? Stack(controls, choices.Pad(1, 6)) : Docked(Dock.Right, choices.Pad(10, 0, 1), controls);
        count = Label("", 11, "#9499ad");
        reset = Btn("Réinitialiser", Label("Réinitialiser", 11, Violet, Bold), () =>
        {
            filter = tag = search = "";
            sort = "Date (récent)";
            Query("réinitialisation", true);
            searchField.Focus();
        }, 90, 22);
        reset.ToolTip = "Toutes les captures, sans filtre, les plus récentes d’abord";
        results = Box(null, "Transparent");
        Populate();
        viewport = Scroll(results, list);
        if (list)
        {
            // Le défilement horizontal donne une largeur infinie à la mesure des titres.
            results.MinWidth = 862;
            results.SetBinding(FrameworkElement.WidthProperty, new System.Windows.Data.Binding(nameof(ScrollViewer.ViewportWidth)) { Source = viewport });
        }
        else
        {
            // Laisser monter la première rangée au-dessus du bord de la zone
            // défilante, sans décaler la grille ni changer la course de défilement.
            viewport.Margin = new(0, -CardLift, 0, 0);
            results.Margin = new(0, CardLift, 0, 0);
        }
        viewport.Loaded += RestorePosition;
        var summary = Size(Docked(Dock.Right, reset, count.Pad(2)), 0, 33);
        var body = Docked(Dock.Top, top, summary, viewport).Pad(15, 13, 15, list ? 16 : 18);
        return Docked(Dock.Left, sidebar, body);
    }

    void Populate()
    {
        var items = Matches();
        reset.Visibility = filter == "" && search == "" && tag == "" && sort == "Date (récent)" ? Visibility.Collapsed : Visibility.Visible;
        count.Text = $"{items.Length} résultat{(items.Length > 1 ? "s" : "")} · Vue {(list ? "liste" : "mosaïque")}" + (demo ? " · Démonstration interactive" : "");
        void Style(Button b, Symbol icon, string name, bool on)
        {
            string color = on ? "#5b37c0" : "#475672";
            b.Content = Row(Icon(icon, 18, color), Label(name, 12, color, Bold).Pad(6));
            b.Background = on ? Fade("#f0eaff", "#e7dcff", 65) : Brushes.Transparent;
        }
        Style(mosaicButton, Symbol.Grid, "Mosaïque", !list);
        Style(listButton, Symbol.List, "Liste", list);
        if (items.Length == 0)
        {
            var empty = Label(records.Count > 0 ? "Aucune capture ne correspond à cette recherche.\nEssaie un autre filtre ou mot-clé." : "Aucune capture dans la bibliothèque.", 12, "#8893a6");
            empty.TextAlignment = TextAlignment.Center;
            var emptyPanel = Size(Box(empty, White, 12, Edge), 0, 160);
            emptyPanel.VerticalAlignment = Top;
            results.Child = emptyPanel;
            return;
        }
        if (list)
        {
            var rows = Stack(TableRow(null));
            foreach (var item in items) rows.Children.Add(TableRow(item));
            var table = Box(rows, White, 12, "#e5e8f1");
            rows.SizeChanged += (_, _) => rows.Clip = new RectangleGeometry(new Rect(rows.RenderSize), 11, 11);
            table.VerticalAlignment = Top;
            results.Child = table;
        }
        else
        {
            var cards = new Grid { VerticalAlignment = Top };
            for (int i = 0; i < Columns; i++) cards.ColumnDefinitions.Add(new());
            for (int i = 0; i < items.Length; i++)
            {
                if (i % Columns == 0) cards.RowDefinitions.Add(new() { Height = GridLength.Auto });
                var card = Card(items[i]);
                Grid.SetColumn(card, i % Columns);
                Grid.SetRow(card, i / Columns);
                cards.Children.Add(card.Pad(6, 0, 6, 12));
            }
            results.Child = cards;
            cards.Margin = new(-6, 0, -6, 0);
        }
    }

    // Relire la présentation montée dans la fenêtre, indépendamment du bouton actif.
    bool Displayed(bool table, Sample[] expected)
    {
        Main.UpdateLayout();
        if (!Main.IsVisible || !results.IsVisible || results.ActualWidth <= 0 || results.ActualHeight <= 0) return false;
        if (!count.Text.Contains(table ? "Vue liste" : "Vue mosaïque") ||
            !count.Text.StartsWith($"{expected.Length} résultat") || !favoritesCount.IsVisible ||
            favoritesCount.Text != records.Count(x => x.Favorite).ToString()) return false;
        if (expected.Length == 0) return results.Child is Border { Child: TextBlock { IsVisible: true } } &&
            count.Text.StartsWith("0 résultat");
        Panel? panel = table ? (results.Child as Border)?.Child as StackPanel : results.Child as Grid;
        if (panel == null) return false;
        var entries = Entries().ToArray();
        if (entries.Length != expected.Length || expected.Select(x => x.Id).Distinct().Count() != expected.Length) return false;
        for (int i = 0; i < entries.Length; i++)
        {
            var item = expected[i];
            if (entries[i].Tag is not Entry entry || entry.Id != item.Id || !entry.Title.IsVisible ||
                entry.Title.ActualWidth <= 0 || entry.Title.Text != item.Title || !entry.Star.IsVisible ||
                !entry.Preview.IsVisible || entry.Preview.ActualWidth <= 0 ||
                (!demo && (entry.Preview as Image)?.Source != item.Preview) ||
                System.Windows.Automation.AutomationProperties.GetName(entry.Star) != StarText(item)) return false;
        }
        return true;
    }

    void Switch(bool target)
    {
        if (target == list) return;
        var start = Stopwatch.GetTimestamp();
        int reads = archive.OriginalReads;
        var expected = Matches();
        string wanted = (target ? "liste" : "mosaïque") + $" · {expected.Length} fiches ordonnées et distinctes";
        bool previous = list;
        if (!Displayed(previous, expected))
        {
            log.Check("changement de vue", wanted, "contenu initial incohérent", false, "demande reçue", start, component: "Bibliothèque");
            Notify("Contenu initial non vérifié. Changement interrompu.");
            return;
        }
        list = target;
        if (!BlockNextRender)
        {
            FitHeight(target && expected.Length == 10 ? 861 : 730);
            Render();
        }
        BlockNextRender = false;
        bool ok = Displayed(target, expected) && archive.OriginalReads == reads;
        if (ok) toast.Visibility = Visibility.Collapsed;
        string observed = $"{(target ? "liste" : "mosaïque")} visible · {expected.Length} fiches relues dans l’ordre";
        if (!ok)
        {
            list = previous;
            if (!Displayed(previous, expected))
            {
                FitHeight(previous && expected.Length == 10 ? 861 : 730);
                Render();
            }
            bool restored = Displayed(previous, expected);
            observed = restored ? "vue cible absente, vue précédente vérifiée" : "vue cible absente, restauration non confirmée";
            Notify(restored ? "Changement de vue impossible. La vue précédente est conservée." : "Affichage incomplet. Vérifie la vue précédente.");
        }
        log.Check("changement de vue", wanted, $"{observed} · lectures PNG {archive.OriginalReads - reads}", ok, ok ? "contenu relu" : "vue initiale vérifiée, demande acceptée", start, component: "Bibliothèque");
    }

    record Entry(int Id, TextBlock Title, Button Star, FrameworkElement Preview);
    static string StarText(Sample item) => item.Favorite ? "Retirer des favoris" : "Ajouter aux favoris";

    Button Star(Sample item)
    {
        var button = Btn(StarText(item), Icon(Symbol.Star, 18, item.Favorite ? "#eda416" : "#96a1b9", item.Favorite), () =>
        {
            var start = Stopwatch.GetTimestamp();
            ignoreRepeatClick = true;
            bool actual = item.Favorite;
            Exception? failure = null;
            string stage = "fiche ciblée";
            try
            {
                actual = demo ? !item.Favorite : archive.Favorite(item, toggle: true);
                stage = demo ? "état fictif" : "statut persistant relu";
            }
            catch (Exception ex)
            {
                failure = ex;
                try { actual = archive.Favorite(item); stage = "statut persistant relu"; }
                catch { /* Conserver le dernier état vérifié. */ }
            }
            if (actual != item.Favorite)
            {
                var updated = item with { Favorite = actual };
                Remember(updated);
                if (draft?.Id == item.Id) draft = updated;
                Render();
            }
            bool shown = Displayed(list, Matches());
            bool ok = failure == null && actual != item.Favorite && shown;
            log.Check(demo ? "favori fictif" : "favori", $"fiche {item.Id} · favori {(!item.Favorite ? 1 : 0)}",
                $"dernier état connu {(actual ? 1 : 0)} · vue et compteurs {(shown ? "vérifiés" : "incohérents")}",
                ok, stage, start, cause: failure, component: "Bibliothèque");
            if (!ok) Notify("Modification du favori non confirmée. Dernier état vérifié affiché.");
            else toast.Visibility = Visibility.Collapsed;
        }, 30, 28);
        button.ToolTip = StarText(item);
        System.Windows.Automation.AutomationProperties.SetAutomationId(button, $"favori-{item.Id}");
        return button;
    }

    static Border Chip(string text, bool category = false)
    {
        var chip = Box(Label(text == "" ? "Non classée" : text, 10, text == "" ? "#7e889b" : category ? "#664bb0" : "#386fb7", Bold),
            text == "" ? "#f0f2f7" : category ? "#ede8ff" : "#e8f3ff", 6);
        chip.Padding = new(6, 4, 6, 4);
        chip.MinHeight = 22;
        chip.MaxWidth = 105;
        chip.ToolTip = text;
        return chip;
    }

    void Open(Sample item)
    {
        ignoreRepeatClick = true;
        Navigate(true, item);
    }

    Button Actions(Sample item)
    {
        Button menu = null!;
        menu = IconButton(Symbol.More, "Actions", () =>
        {
            if (menu.IsVisible) Menu(menu, [("Ouvrir", () => Open(item)), ("Supprimer", () => Delete(item))]);
        }, 30, "#75809a");
        menu.ToolTip = "Actions pour " + item.Title;
        return menu;
    }

    void BindEntry(Border box, Sample item, TextBlock title, Button star, Button menu, FrameworkElement preview)
    {
        box.Tag = new Entry(item.Id, title, star, preview);
        System.Windows.Automation.AutomationProperties.SetAutomationId(box, $"capture-{item.Id}");
        box.MouseLeftButtonDown += (_, e) =>
        {
            bool Hits(Button b) => new Rect(b.RenderSize).Contains(e.GetPosition(b));
            if (e.ClickCount != 2 || Hits(star) || Hits(menu)) return;
            e.Handled = true;
            Open(item);
        };
    }

    FrameworkElement Preview(Sample item) => !demo && item.Preview == null
        ? new Border { Child = Icon(Symbol.Photos, 24, "#78849b"), Background = BrushOf("#edf0f7"), ToolTip = "Aperçu indisponible" }
        : new Image
        {
            Source = demo ? Samples.Picture(item) : item.Preview,
            Stretch = demo ? System.Windows.Media.Stretch.Fill : System.Windows.Media.Stretch.Uniform
        };

    Button OpenButton(Sample item, UIElement content)
    {
        var b = Btn("Ouvrir " + item.Title, content, () => Open(item));
        b.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        b.VerticalContentAlignment = VerticalAlignment.Stretch;
        b.ToolTip = item.Title;
        return b;
    }

    Grid Card(Sample item)
    {
        var preview = Preview(item);
        var open = OpenButton(item, preview);
        open.Height = 85;
        open.SizeChanged += (_, _) =>
        {
            open.Height = open.ActualWidth / 2.13;
            open.Clip = new RectangleGeometry(new Rect(0, 0, open.ActualWidth, open.Height + 12), 12, 12);
        };
        var title = Label(item.Title, 12, "#28334d", Heavy);
        var star = Star(item);
        var menu = Actions(item);
        var meta = Docked(Dock.Right, demo ? Row(menu, star) : Row(star, menu), Label(item.Date.ToString("d MMM yyyy"), 10.5, "#9298af"));
        var pills = new WrapPanel();
        pills.Children.Add(Chip(item.Category, true));
        foreach (string t in item.Keywords.Take(2)) pills.Children.Add(Chip(t).Pad(4));
        var face = Box(Stack(open, Stack(OpenButton(item, title), meta.Pad(0, 6, 0, 5), pills).Pad(10, 9, 10, 11)), White, 13, "#e2e5f0");
        double radius = face.CornerRadius.TopLeft + face.BorderThickness.Top / 2;
        var card = Box(face, "Transparent", radius);
        BindEntry(card, item, title, star, menu, preview);
        if (demo)
        {
            void Reveal() => menu.Opacity = card.IsMouseOver || card.IsKeyboardFocusWithin ? 1 : 0;
            Reveal();
            card.MouseEnter += (_, _) => Reveal();
            card.MouseLeave += (_, _) => Reveal();
            card.IsKeyboardFocusWithinChanged += (_, _) => Reveal();
        }
        var edge = draft?.Id == item.Id ? "#9578e7" : "#e2e5f0";
        face.BorderBrush = BrushOf(edge);
        face.Background = Fade(White, "#fcfbff");
        Shadow(face);
        card.MouseEnter += (_, _) => { face.RenderTransform = new TranslateTransform(0, -CardLift); face.BorderBrush = BrushOf("#bcb0ec"); Shadow(face, 18, 8, .14); };
        card.MouseLeave += (_, _) => { face.RenderTransform = null; face.BorderBrush = BrushOf(edge); Shadow(face); };

        // WPF teste aussi les enfants qui dépassent du parent. Ce contour extérieur
        // passif, frère de la carte, laisse voir le débordement sans le rendre cliquable.
        var cell = new Grid { VerticalAlignment = Top };
        cell.Children.Add(card);
        const double width = 4;
        cell.Children.Add(new System.Windows.Shapes.Rectangle
        {
            Margin = new(-width), StrokeThickness = width, Stroke = Brushes.Transparent,
            RadiusX = radius + width / 2, RadiusY = radius + width / 2
        });
        return cell;
    }

    FrameworkElement TableRow(Sample? item)
    {
        var grid = new Grid();
        int[] widths = demo ? [85, 209, 148, 154, 128, 94, 58, 48, 48] : [85, 190, 145, 148, 128, 100, 79, 48, 48];
        foreach (int width in widths) grid.ColumnDefinitions.Add(new() { Width = new GridLength(width, GridUnitType.Star) });
        void Cell(FrameworkElement child, int column)
        {
            Grid.SetColumn(child, column);
            grid.Children.Add(child.Pad(column >= 7 ? 0 : 9, 0, column >= 7 ? 0 : 3));
        }
        if (item == null)
        {
            string[] headings = ["Aperçu", "Titre", "Catégorie", "Tags", "Date", "Dimension", "Taille", "★"];
            headings[sort.StartsWith("Titre") ? 1 : 4] += sort is "Titre (A → Z)" or "Date (ancien)" ? " ↑" : " ↓";
            for (int i = 0; i < headings.Length; i++) Cell(Label(headings[i], 11, "#53617e", Heavy), i);
            grid.Height = 40;
            grid.Background = BrushOf("#f6f5fb");
            return grid;
        }
        var image = Preview(item);
        var preview = Size(Box(image, White, 5, Edge), 67, 43);
        var title = Label(item.Title, 11, "#2e3a54", Bold);
        Cell(OpenButton(item, preview), 0);
        Cell(OpenButton(item, title), 1);
        Cell(Docked(Dock.Left, Icon(Symbol.Folder, 17, "#7b65d5").Pad(0, 0, 7), Label(item.Category == "" ? "—" : item.Category, 11)), 2);
        var tags = Row();
        tags.ClipToBounds = true;
        tags.ToolTip = item.Tags;
        foreach (string t in item.Keywords.Take(3)) tags.Children.Add(Chip(t).Pad(0, 0, 4));
        Cell(tags, 3);
        Cell(Label(item.Date.ToString("dd/MM/yyyy HH:mm"), 11), 4);
        Cell(Label(demo ? "800 × 500" : $"{item.Size.Width} × {item.Size.Height}", 11), 5);
        var bytes = item.Size.Bytes;
        var size = Label(demo ? "Démo" : bytes < 1048576 ? $"{Math.Ceiling(bytes / 1024d)} Kio" : $"{bytes / 1048576d:0.#} Mio", 11, "#7d879b");
        if (!demo) size.ToolTip = $"{bytes:N0} octets";
        Cell(size, 6);
        var star = Star(item);
        Cell(star, 7);
        var menu = Actions(item);
        Cell(menu, 8);
        var row = Size(Box(grid, White, 0, "#eceef5"), 0, 58);
        BindEntry(row, item, title, star, menu, image);
        var background = draft?.Id == item.Id ? BrushOf("#eee8ff") : Brushes.White;
        row.Background = background;
        row.BorderThickness = new(0, 0, 0, 1);
        row.MouseEnter += (_, _) => row.Background = BrushOf("#f7f3ff");
        row.MouseLeave += (_, _) => row.Background = background;
        return row;
    }

    string[] UsedNames(bool tags) => (tags
        ? records.SelectMany(x => x.Keywords).Concat(demoTags)
        : records.Select(x => x.Category).Where(x => x != "").Concat(demoCategories))
        .Distinct().Order().ToArray();

    Button TagFilter()
    {
        const string all = "Tous les tags", add = "Nouveau tag…", rename = "Renommer le tag…";
        string Caption(string name) => name switch
        {
            "" => all, all or add or rename => $"« {name} »", _ => name
        };
        var caption = Label(Caption(tag), 11, "#4d5a78", Bold);
        void Select(string name)
        {
            tag = name;
            caption.ToolTip = caption.Text = Caption(name);
            Query("filtre tag");
        }
        void OpenMenu(Button owner)
        {
            if (SavedNames(true) is not { } names) return;
            var options = new List<(string, Action)> { (all, () => Select("")) };
            foreach (var name in names) options.Add((Caption(name), () => Select(name)));
            options.Add((add, () => EditName(true)));
            if (tag != "") options.Add((rename, () => EditName(true, tag)));
            Menu(owner, options);
        }
        caption.ToolTip = caption.Text;
        return ChoiceButton("Tags", caption, OpenMenu, 125, 40, Symbol.Filter);
    }

    void EditName(bool tags, string? previous = null)
    {
        if (SavedNames(tags) is not { } before) return;
        string kind = tags ? "tag" : "catégorie";
        string title = previous == null ? tags ? "Nouveau tag" : "Nouvelle catégorie"
            : tags ? "Renommer le tag" : "Renommer la catégorie";
        var input = Input(tags ? "Nom du tag" : "Nom de la catégorie", previous ?? "", tags ? "Ex. Projet" : "Ex. Tutoriels");
        long start = Stopwatch.GetTimestamp();
        string action = (previous == null ? "création " : "renommage ") + kind;
        void Cancel()
        {
            bool ok = SavedNames(tags) is { } names && before.SequenceEqual(names) && Displayed(list, Matches());
            log.Check(action, "noms et vue inchangés", ok ? "état conservé" : "état non confirmé",
                ok, "dialogue fermé", start, cancelled: true, component: "Bibliothèque");
            if (!ok) Notify("Annulation demandée. Classement non vérifié.");
        }
        void Apply()
        {
            string name = input.Text.Trim();
            string? refusal = name == "" ? "Indique un nom non vide."
                : tags && name.Contains(',') ? "La virgule sépare les tags. Saisis un seul nom."
                : !tags && name is Unclassified or "Nouvelle catégorie…" ? "Ce nom est réservé au menu des catégories."
                : name == previous ? "Le nom est inchangé."
                : before.Contains(name) ? "Ce nom existe déjà. Choisis un autre nom. Aucune fusion effectuée."
                : null;
            if (refusal != null)
            {
                log.Check(action, "nouveau nom disponible", refusal, false, "validation du nom", start, component: "Bibliothèque");
                Notify(refusal);
                return;
            }
            try
            {
                if (!demo) archive.SaveName(tags, previous, name);
                else
                {
                    var values = tags ? demoTags : demoCategories;
                    if (previous != null) values.Remove(previous);
                    values.Add(name);
                }
            }
            catch (Exception ex)
            {
                log.Check(action, "nom enregistré", "écriture non confirmée", false, "nom validé", start, cause: ex, component: "Bibliothèque");
                Notify("Classement non confirmé. Vérifie le catalogue et réessaie.");
                return;
            }
            if (previous != null)
            {
                // L'identifiant SQL reste le même. Actualiser aussi la fiche que retrouve l'onglet Édition.
                for (int i = 0; i < records.Count; i++)
                {
                    var item = records[i];
                    if (tags && item.Keywords.Contains(previous))
                        records[i] = item with { Tags = string.Join(", ", item.Keywords.Select(t => t == previous ? name : t)) };
                    if (!tags && item.Category == previous) records[i] = item with { Category = name };
                    if (draft?.Id == item.Id) draft = records[i];
                }
                if (tags) tag = name; else filter = ":" + name;
            }
            Render();
            bool ok = SavedNames(tags) is { } names && names.Contains(name) &&
                (previous == null || !names.Contains(previous)) && Displayed(list, Matches());
            log.Check(action, "nom et résultats à jour", ok ? "nom et vue vérifiés" : "relecture incomplète",
                ok, demo ? "mise à jour fictive" : "transaction validée", start, component: "Bibliothèque");
            Notify(ok ? "Nom enregistré." : "Nom enregistré. Affichage à vérifier.");
        }
        Dialog(title, (previous == null ? "Le nom sera disponible dans les fiches." : "Toutes les fiches associées garderont ce classement.") +
            " Les majuscules et les accents comptent.", input,
            ("Annuler", Cancel, false), (previous == null ? "Ajouter" : "Renommer", Apply, true));
        input.SelectAll();
    }

    void Delete(Sample item)
    {
        if (item.Id == 0) { NewCapture(); return; }
        Leave(() =>
        {
            // Après abandon, remettre à l'écran la fiche archivée avant de la proposer.
            if (editing && draft != item)
            {
                Render();
                Main.UpdateLayout();
                deleteButton.Focus();
            }
            var target = records.Single(x => x.Id == item.Id);
            var start = Stopwatch.GetTimestamp();
            byte[]? bytes = null;
            try
            {
                if (!demo)
                {
                    bytes = editing ? original!.Bytes : archive.OpenRecord(target);
                    if (editing) archive.Verify(target, bytes);
                }
            }
            catch (Exception ex)
            {
                log.Check("suppression", "paire vérifiée", "lecture impossible", false, "fiche choisie", start, cause: ex);
                Notify("Fiche ou image non vérifiée. Suppression interrompue.");
                return;
            }

            var title = target.Title.Length <= 80 ? target.Title : target.Title[..79] + "…";
            Dialog("Supprimer cette capture ?", demo ? "Retirer cette fiche de la bibliothèque de démonstration ?" :
                $"« {title} » · {target.Date:dd/MM/yyyy HH:mm:ss} · n° {target.Id}\nLa fiche, son image et ses annotations seront supprimées définitivement.", null,
                ("Annuler", () =>
                {
                    bool ok = records.Contains(target) && (editing
                        ? draft?.Id == target.Id && FieldsMatch(target) && ImageShown()
                        : Displayed(list, Matches()));
                    Exception? error = null;
                    try { if (!demo) archive.Verify(target, bytes!); }
                    catch (Exception ex) { ok = false; error = ex; }
                    log.Check("suppression", $"conserver la capture {target.Id}", ok ? "fiche, liens et image conservés" : "état non vérifié",
                        ok, "confirmation annulée", start, cancelled: true, cause: error);
                    if (!ok) Notify("Annulation demandée. Impossible de vérifier la capture.");
                }, false),
                ("Supprimer", () => RemoveConfirmed(target, bytes), true));
        });
    }

    void RemoveConfirmed(Sample target, byte[]? bytes)
    {
        long start = Stopwatch.GetTimestamp();
        bool imageRemoved = false;
        try
        {
            if (!demo)
            {
                archive.CheckImage(target.ImageId!.Value, bytes!);
                archive.DeleteImage(target);
                imageRemoved = true;
                archive.DeleteRecord(target);
            }
        }
        catch (Exception ex)
        {
            string message = imageRemoved ? "Image supprimée. Suppression de la fiche non confirmée." :
                "Suppression de l’image non confirmée. La fiche reste dans le catalogue.";
            log.Check("suppression", $"retrait de la paire {target.Id} et des liens", message, false,
                imageRemoved ? "image supprimée" : "confirmation reçue", start, cause: ex);
            if (imageRemoved)
            {
                ForgetCurrent();
                if (editing) Navigate(false);
            }
            Notify(message);
            return;
        }
        records.Remove(target);
        ForgetCurrent();
        if (editing) Navigate(false); else Render();
        bool ok = records.All(x => x.Id != target.Id) && Displayed(list, Matches());
        log.Check("suppression", $"retrait de la paire {target.Id} et des liens", ok ? "retrait et bibliothèque vérifiés" : "vue incohérente",
            ok, demo ? "retrait en mémoire" : "image, fiche et liens supprimés", start);
        Notify(ok ? "Capture supprimée." : "Capture supprimée. Affichage à vérifier.");

        void ForgetCurrent()
        {
            if (draft?.Id != target.Id) return;
            Load(null);
            original = null;
            source = "";
        }
    }
}
