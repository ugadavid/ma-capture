namespace MaCapture;

sealed partial class Workshop
{
    readonly List<Sample> records = [];
    readonly HashSet<string> added = new(StringComparer.CurrentCultureIgnoreCase);
    string[] Categories => records.Select(x => x.Category).Where(x => x != "").Concat(added).Distinct().Order().ToArray();
    string filter = "", search = "", tag = "", sort = "Date (récent)";
    bool list;
    Border results = null!;
    TextBlock count = null!;
    TextBox searchField = null!;
    Button mosaicButton = null!, listButton = null!;
    int Columns => Breakpoint(Main.Width) + 2;

    Sample[] Matches()
    {
        IEnumerable<Sample> items = records.Where(x => filter switch
        {
            "" => true,
            "*" => x.Favorite,
            "-" => x.Category == "",
            _ => x.Category == filter[1..]
        }).Where(x => tag == "" || x.Keywords.Contains(tag))
          .Where(x => string.Join(" ", x.Title, x.Description, x.Comment, x.Category, x.Tags).Contains(search.Trim(), StringComparison.CurrentCultureIgnoreCase));
        return (sort switch
        {
            "Titre (A → Z)" => items.OrderBy(x => x.Title),
            "Titre (Z → A)" => items.OrderByDescending(x => x.Title),
            "Date (ancien)" => items.OrderBy(x => x.Date),
            _ => items.OrderByDescending(x => x.Date)
        }).ToArray();
    }

    Border LibraryFooter() => Footer(Label("Bibliothèque locale · Captures réalisées dans Ma Capture uniquement", 11, "#959aac"),
        Btn("Nouvelle capture", Row(Icon(Symbol.Add, 17, Violet), Label("Nouvelle capture", 12, "#6347bc", Bold).Pad(7)),
            NewCapture, 148, 37, "#efe9ff", "#d7c9f5", 10), 61);

    UIElement Library()
    {
        int sidebarWidth = Main.Width <= 930 ? 165 : Main.Width <= 1120 ? 175 : 194;
        var side = Stack();
        void FilterButton(string key, Symbol icon, string label, int n, bool category = false)
        {
            bool active = filter == key;
            var badge = Box(Label(n.ToString(), 10, active ? "#653ccb" : "#7a8195", Heavy), active ? "#dcd2ff" : "#edf0f7", 8);
            badge.Padding = new(6, 2, 6, 2);
            badge.VerticalAlignment = VerticalAlignment.Center;
            var text = Label(label, category ? 11.5 : 12, active ? "#5638b9" : "#465471", category && !active ? FontWeights.Normal : Semi);
            var contents = Docked(Dock.Left, Icon(icon, category ? 17 : 18, active ? Violet : "#64718f").Pad(0, 0, category ? 7 : 9), Docked(Dock.Right, badge, text));
            var button = Btn(label, contents, () => { filter = key; Render(); }, 0, category ? 32 : 38, active ? "#ede7ff" : "Transparent");
            button.Padding = new(sidebarWidth < 190 ? 4 : 9, 0, 4, 0);
            button.HorizontalContentAlignment = HorizontalAlignment.Stretch;
            button.ToolTip = $"{label} · {n}";
            side.Children.Add(button.Pad(0, 0, 0, category ? 3 : 4));
        }
        FilterButton("", Symbol.Grid, "Toutes les captures", records.Count);
        FilterButton("*", Symbol.Star, "Favoris", records.Count(x => x.Favorite));
        FilterButton("-", Symbol.Unfiled, "À classer", records.Count(x => x.Category == ""));
        var add = Btn("Nouvelle catégorie", Icon(Symbol.Add, 17, Violet), AddCategory, 25, 25, White, Edge, 8);
        Available(add, demo);
        side.Children.Add(Size(Box(null, "#e7e9f2"), 0, 1).Pad(0, 9));
        side.Children.Add(Docked(Dock.Right, add, Label("CATÉGORIES", 11, Ink, Bold)).Pad(7, 14, 7, 11));
        foreach (var category in Categories) FilterButton(":" + category, Symbol.Folder, category, records.Count(x => x.Category == category), true);
        var note = Label("Les catégories ne sont pas hiérarchiques.", 10, "#9da3b1");
        note.TextWrapping = TextWrapping.Wrap;
        var foot = Stack(Size(Box(null, "#ebedf5"), 0, 1), Docked(Dock.Left, Icon(Symbol.Folder, 14, "#9da3b1").Pad(0, 0, 7), note).Pad(9, 12, 9, 12));
        var sidebar = Size(Box(Docked(Dock.Bottom, foot, Scroll(side)).Pad(9, 12, 9, 16), White, edge: "#e1e3ee"), sidebarWidth, 0);
        sidebar.BorderThickness = new(0, 0, 1, 0);
        sidebar.Background = Fade(White, "#fbfbff");

        mosaicButton = Btn("Mosaïque", "", () => Switch(false), 97, 34);
        listButton = Btn("Liste", "", () => Switch(true), 68, 34);
        var toggle = Box(Row(mosaicButton, listButton.Pad(2)), "#fafaff", 11, "#dce0ed", 3);
        searchField = Input("Recherche", search, "Rechercher (titre, tags, commentaire...)");
        searchField.TextChanged += (_, _) => { search = searchField.Text; Populate(); };
        var find = Field(Docked(Dock.Left, Icon(Symbol.Search, 18, "#78849b").Pad(0, 0, 6), searchField), 40, White);
        find.VerticalAlignment = VerticalAlignment.Center;
        var tags = records.SelectMany(x => x.Keywords).Distinct().Order().ToList();
        if (!tags.Contains(tag)) tag = "";
        const string all = "Tous les tags";
        var tagChoice = Choice("Tags", tag == "" ? all : tag, [all, .. tags], val => { tag = val == all ? "" : val; Populate(); }, 125, 40, Symbol.Filter);
        var order = Choice("Tri", sort, ["Date (récent)", "Date (ancien)", "Titre (A → Z)", "Titre (Z → A)"], val => { sort = val; Populate(); }, 125, 40, Symbol.Sort);
        var choices = Row(tagChoice, order.Pad(10));
        var controls = Docked(Dock.Left, toggle.Pad(1, 0, 10), find);
        Panel top = Main.Width <= 930 ? Stack(controls, choices.Pad(1, 6)) : Docked(Dock.Right, choices.Pad(10, 0, 1), controls);
        count = Label("", 11, "#9499ad");
        results = Box(null, "Transparent");
        Populate();
        var body = Docked(Dock.Top, top, count.Pad(2, 10, 0, 9), Scroll(results, list)).Pad(15, 13, 15, list ? 16 : 18);
        return Docked(Dock.Left, sidebar, body);
    }

    void Populate()
    {
        var items = Matches();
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
            var empty = Label(demo ? "Aucune capture ne correspond à cette recherche.\nEssaie un autre filtre ou mot-clé." : "Aucune capture dans la bibliothèque.", 12, "#8893a6");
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
            rows.MinWidth = 860;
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
        if (!count.Text.Contains(table ? "Vue liste" : "Vue mosaïque")) return false;
        if (expected.Length == 0) return results.Child is Border { Child: TextBlock { IsVisible: true } } &&
            count.Text.StartsWith("0 résultat");
        Panel? panel = table ? (results.Child as Border)?.Child as StackPanel : results.Child as Grid;
        if (panel == null) return false;
        var entries = panel.Children.OfType<Border>().ToArray();
        if (entries.Length != expected.Length || expected.Select(x => x.Id).Distinct().Count() != expected.Length) return false;
        for (int i = 0; i < entries.Length; i++)
        {
            var item = expected[i];
            if (entries[i].Tag is not Entry entry || entry.Id != item.Id || !entry.Title.IsVisible ||
                entry.Title.ActualWidth <= 0 || entry.Title.Text != item.Title || !entry.Star.IsVisible ||
                entry.Star.ToolTip as string != StarText(item)) return false;
        }
        return true;
    }

    void Switch(bool target)
    {
        if (target == list) return;
        var start = Stopwatch.GetTimestamp();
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
        bool ok = Displayed(target, expected);
        if (ok) toast.Visibility = Visibility.Collapsed;
        string observed = $"{(target ? "liste" : "mosaïque")} visible · {expected.Length} fiches relues dans l’ordre";
        if (!ok)
        {
            list = previous;
            Render();
            bool restored = Displayed(previous, expected);
            observed = restored ? "vue cible absente, vue précédente vérifiée" : "vue cible absente, restauration non confirmée";
            Notify(restored ? "Changement de vue impossible. La vue précédente est conservée." : "Affichage incomplet. Vérifie la vue précédente.");
        }
        log.Check("changement de vue", wanted, observed, ok, ok ? "contenu relu" : "vue initiale vérifiée, demande acceptée", start, component: "Bibliothèque");
    }

    record Entry(int Id, TextBlock Title, Button Star);
    static string StarText(Sample item) => item.Favorite ? "Retirer des favoris" : "Ajouter aux favoris";

    Button Star(Sample item)
    {
        var button = Btn(StarText(item), Icon(Symbol.Star, 18, item.Favorite ? "#eda416" : "#96a1b9", item.Favorite), () =>
        {
            var start = Stopwatch.GetTimestamp();
            int index = records.IndexOf(item);
            records[index] = item with { Favorite = !item.Favorite };
            if (draft?.Id == item.Id) draft = records[index];
            Render();
            bool ok = records[index].Favorite != item.Favorite && Displayed(list, Matches());
            log.Check("favori fictif", item.Favorite ? "retrait" : "ajout", ok ? "état et vue relus" : "écart", ok, "fiche mise à jour", start);
            if (!ok) Notify("Favori modifié en mémoire. Affichage à vérifier.");
        }, 30, 28);
        button.ToolTip = StarText(item);
        if (!demo) button.IsEnabled = false;
        return button;
    }

    static Border Chip(string text, bool category = false)
    {
        var chip = Box(Label(text == "" ? "Non classée" : text, 10, text == "" ? "#7e889b" : category ? "#664bb0" : "#386fb7", Bold),
            text == "" ? "#f0f2f7" : category ? "#ede8ff" : "#e8f3ff", 6);
        chip.Padding = new(6, 4, 6, 4);
        chip.MinHeight = 22;
        chip.ToolTip = text;
        return chip;
    }

    void Open(Sample item) => Navigate(true, item);

    Image Preview(Sample item) => new()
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

    Border Card(Sample item)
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
        var meta = Docked(Dock.Right, star, Label(item.Date.ToString("d MMM yyyy"), 10.5, "#9298af"));
        var pills = new WrapPanel();
        pills.Children.Add(Chip(item.Category, true));
        foreach (string t in item.Keywords.Take(2)) pills.Children.Add(Chip(t).Pad(4));
        var card = Box(Stack(open, Stack(OpenButton(item, title), meta.Pad(0, 6, 0, 5), pills).Pad(10, 9, 10, 11)), White, 13, "#e2e5f0");
        card.VerticalAlignment = Top;
        card.Tag = new Entry(item.Id, title, star);
        card.Background = Fade(White, "#fcfbff");
        Shadow(card);
        card.MouseEnter += (_, _) => { card.RenderTransform = new TranslateTransform(0, -2); card.BorderBrush = BrushOf("#bcb0ec"); Shadow(card, 18, 8, .14); };
        card.MouseLeave += (_, _) => { card.RenderTransform = null; card.BorderBrush = BrushOf("#e2e5f0"); Shadow(card); };
        return card;
    }

    FrameworkElement TableRow(Sample? item)
    {
        var grid = new Grid();
        int[] widths = [85, 209, 148, 154, 128, 94, 58, 48, 48];
        foreach (int width in widths) grid.ColumnDefinitions.Add(new() { Width = new GridLength(width, GridUnitType.Star) });
        void Cell(FrameworkElement child, int column)
        {
            Grid.SetColumn(child, column);
            grid.Children.Add(child.Pad(column >= 7 ? 0 : 9, 0, column >= 7 ? 0 : 3));
        }
        if (item == null)
        {
            string[] headings = ["Aperçu", "Titre", "Catégorie", "Tags", "Date", "Dimension", "Taille", "★"];
            for (int i = 0; i < headings.Length; i++) Cell(Label(headings[i], 11, "#53617e", Heavy), i);
            grid.Height = 40;
            grid.Background = BrushOf("#f6f5fb");
            return grid;
        }
        var preview = Size(Box(Preview(item), White, 5, Edge), 67, 43);
        var title = Label(item.Title, 11, "#2e3a54", Bold);
        Cell(OpenButton(item, preview), 0);
        Cell(OpenButton(item, title), 1);
        Cell(Docked(Dock.Left, Icon(Symbol.Folder, 17, "#7b65d5").Pad(0, 0, 7), Label(item.Category == "" ? "—" : item.Category, 11)), 2);
        var tags = Row();
        tags.ClipToBounds = true;
        foreach (string t in item.Keywords.Take(3)) tags.Children.Add(Chip(t).Pad(0, 0, 4));
        Cell(tags, 3);
        Cell(Label(item.Date.ToString("dd/MM/yyyy HH:mm"), 11), 4);
        Cell(Label(demo ? "800 × 500" : "—", 11), 5);
        Cell(Label(demo ? "Démo" : "—", 11, "#7d879b"), 6);
        var star = Star(item);
        Cell(star, 7);
        Button menu = null!;
        menu = IconButton(Symbol.More, "Actions", () =>
        {
            if (menu.IsVisible) Menu(menu, [("Ouvrir", () => Open(item)), ("Supprimer", () => Delete(item))]);
        }, 30, "#75809a");
        menu.ToolTip = "Actions pour " + item.Title;
        Cell(menu, 8);
        var row = Size(Box(grid, White, 0, "#eceef5"), 0, 58);
        row.Tag = new Entry(item.Id, title, star);
        row.BorderThickness = new(0, 0, 0, 1);
        row.MouseEnter += (_, _) => row.Background = BrushOf("#f7f3ff");
        row.MouseLeave += (_, _) => row.Background = Brushes.White;
        return row;
    }

    void AddCategory()
    {
        var input = Input("Nom de la catégorie", "", "Ex. Tutoriels");
        input.MaxLength = 48;
        Dialog("Nouvelle catégorie", "Ajoute une catégorie simple, sans hiérarchie.", input,
            ("Annuler", () => { }, false), ("Ajouter", () =>
            {
                string name = input.Text.Trim();
                if (name == "") Notify("Indique un nom de catégorie.");
                else if (Categories.Contains(name, StringComparer.CurrentCultureIgnoreCase)) Notify("Cette catégorie existe déjà.");
                else { added.Add(name); Render(); Notify("Catégorie ajoutée pour la démonstration."); }
            }, true));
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
                    bytes = editing ? original!.Bytes : archive.Original(target.ImageId!.Value);
                    archive.Verify(target, bytes);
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
                $"« {title} » · {target.Date:dd/MM/yyyy HH:mm:ss}\nLa fiche, son image et ses annotations seront supprimées définitivement.", null,
                ("Annuler", () =>
                {
                    bool ok = records.Contains(target) && (editing
                        ? draft?.Id == target.Id && FieldsMatch(target) && ImageShown()
                        : Displayed(list, Matches()));
                    Exception? error = null;
                    try { if (!demo) archive.Verify(target, bytes!); }
                    catch (Exception ex) { ok = false; error = ex; }
                    log.Check("suppression", "conserver la capture", ok ? "fiche, liens et image conservés" : "état non vérifié",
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
            log.Check("suppression", "retrait de la paire et des liens", message, false,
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
        log.Check("suppression", "retrait de la paire et des liens", ok ? "retrait et bibliothèque vérifiés" : "vue incohérente",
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
